// =============================================================================
// WebRTC MODÜLÜ
// =============================================================================

const ICE_SERVERS = [{ urls: "stun:stun.l.google.com:19302" }];

// Telefon/tablet mi? (dokunmatik ekran = "kaba" işaretçi)
const IS_MOBILE = window.matchMedia("(pointer: coarse)").matches;

// Kameradan istediğimiz görüntü
//   Bilgisayar: 720p yatay, 30 fps
//   Telefon:    ön kamera, çözünürlük/yön DAYATMA YOK
//               (dayatırsak telefon dikey görüntüyü kırpıp yakınlaştırıyor)
const MEDIA_CONSTRAINTS = {
    video: IS_MOBILE
        ? { facingMode: "user", frameRate: { ideal: 30 } }
        : { width: { ideal: 1280 }, height: { ideal: 720 }, frameRate: { ideal: 30 } },
    audio: {
        echoCancellation: true,     // yankı engelleme
        noiseSuppression: true,     // gürültü azaltma
        autoGainControl: true       // ses seviyesini dengele
    }
};

// Görüntü için izin verilen en yüksek bit hızı (2.5 Mbps). İnternet yavaşsa WebRTC kendisi düşürür.
const MAX_VIDEO_BITRATE = 2_500_000;

let peerConnection = null;
let localStream = null;
let remoteStream = null;
let dotNetRef = null;
let localVideo = null;
let remoteVideo = null;
let pendingCandidates = [];

// =============================================================================
// 1) KAMERA / MİKROFON
// =============================================================================

export async function startLocalMedia() {
    if (localStream) return null;

    if (!navigator.mediaDevices?.getUserMedia) {
        return "Kamera sadece güvenli (HTTPS) bağlantıda kullanılabilir.";
    }

    try {
        localStream = await navigator.mediaDevices.getUserMedia(MEDIA_CONSTRAINTS);
        localStream.getVideoTracks().forEach(track => track.contentHint = "motion");
        attachStreams();
        return null;
    } catch (error) {
        switch (error.name) {
            case "NotAllowedError": return "Kamera/mikrofon izni verilmedi. Tarayıcı ayarlarından izin verin.";
            case "NotFoundError": return "Kamera ya da mikrofon bulunamadı.";
            case "NotReadableError": return "Kamera başka bir uygulama tarafından kullanılıyor.";
            default: return `Kamera açılamadı: ${error.message}`;
        }
    }
}

// Ekrandaki <video> elementlerini kaydet ve görüntüleri bağla
export function attachVideos(localElement, remoteElement) {
    // Önceki element varsa dinleyicisini kaldır (aynı dinleyici iki kez eklenmesin)
    remoteVideo?.removeEventListener("loadedmetadata", reportRemoteSize);
    remoteVideo?.removeEventListener("resize", reportRemoteSize);

    localVideo = localElement;
    remoteVideo = remoteElement;

    // Karşı tarafın görüntü boyutu belli olunca (ve telefon döndürülünce) C#'a bildir
    //   loadedmetadata: görüntü ilk geldiğinde
    //   resize:         görüntünün boyutu değiştiğinde (ör. telefon yan çevrildi)
    remoteVideo?.addEventListener("loadedmetadata", reportRemoteSize);
    remoteVideo?.addEventListener("resize", reportRemoteSize);

    attachStreams();
}

function attachStreams() {
    if (localVideo && localStream && localVideo.srcObject !== localStream) {
        localVideo.srcObject = localStream;
    }
    if (remoteVideo && remoteStream && remoteVideo.srcObject !== remoteStream) {
        remoteVideo.srcObject = remoteStream;
    }
}

// Karşı tarafın görüntü boyutunu C#'a bildir (dikey mi yatay mı → pencere ona göre şekillenecek)
function reportRemoteSize() {
    if (!remoteVideo || !dotNetRef) return;

    const width = remoteVideo.videoWidth;
    const height = remoteVideo.videoHeight;
    if (width > 0 && height > 0) {
        dotNetRef.invokeMethodAsync("OnRemoteVideoResized", width, height);
    }
}

export function setAudioEnabled(enabled) {
    localStream?.getAudioTracks().forEach(track => track.enabled = enabled);
}

export function setVideoEnabled(enabled) {
    localStream?.getVideoTracks().forEach(track => track.enabled = enabled);
}

// =============================================================================
// 2) BAĞLANTI
// =============================================================================

export function createPeerConnection(dotNetReference) {
    dotNetRef = dotNetReference;
    pendingCandidates = [];

    peerConnection = new RTCPeerConnection({ iceServers: ICE_SERVERS });

    localStream?.getTracks().forEach(track => peerConnection.addTrack(track, localStream));

    peerConnection.onicecandidate = (event) => {
        if (event.candidate) {
            dotNetRef.invokeMethodAsync("OnIceCandidate", JSON.stringify(event.candidate));
        }
    };

    peerConnection.ontrack = (event) => {
        remoteStream = event.streams[0];
        attachStreams();
        dotNetRef.invokeMethodAsync("OnRemoteStreamStarted");
    };

    peerConnection.onconnectionstatechange = () => {
        if (peerConnection.connectionState === "connected") {
            applyVideoQuality();
        }
        dotNetRef.invokeMethodAsync("OnConnectionStateChanged", peerConnection.connectionState);
    };
}

// Gönderdiğimiz görüntünün bit hızı sınırını yükselt (bağlantı kurulduktan sonra)
async function applyVideoQuality() {
    const sender = peerConnection?.getSenders().find(s => s.track?.kind === "video");
    if (!sender) return;

    try {
        const parameters = sender.getParameters();
        if (!parameters.encodings || parameters.encodings.length === 0) {
            parameters.encodings = [{}];
        }

        parameters.encodings[0].maxBitrate = MAX_VIDEO_BITRATE;
        parameters.degradationPreference = "balanced";

        await sender.setParameters(parameters);
    } catch (error) {
        console.warn("Görüntü kalitesi ayarlanamadı:", error);
    }
}

// =============================================================================
// 3) OFFER / ANSWER
// =============================================================================

export async function createOffer() {
    const offer = await peerConnection.createOffer();
    await peerConnection.setLocalDescription(offer);
    return JSON.stringify(offer);
}

export async function handleOffer(offerJson) {
    await peerConnection.setRemoteDescription(JSON.parse(offerJson));
    await flushPendingCandidates();

    const answer = await peerConnection.createAnswer();
    await peerConnection.setLocalDescription(answer);
    return JSON.stringify(answer);
}

export async function handleAnswer(answerJson) {
    await peerConnection.setRemoteDescription(JSON.parse(answerJson));
    await flushPendingCandidates();
}

// =============================================================================
// 4) ICE ADRESLERİ
// =============================================================================

export async function addIceCandidate(candidateJson) {
    const candidate = JSON.parse(candidateJson);

    if (!peerConnection || !peerConnection.remoteDescription) {
        pendingCandidates.push(candidate);
        return;
    }

    try {
        await peerConnection.addIceCandidate(candidate);
    } catch (error) {
        console.warn("ICE adresi eklenemedi:", error);
    }
}

async function flushPendingCandidates() {
    for (const candidate of pendingCandidates) {
        try { await peerConnection.addIceCandidate(candidate); }
        catch (error) { console.warn("Bekleyen ICE adresi eklenemedi:", error); }
    }
    pendingCandidates = [];
}

// =============================================================================
// 5) KAPATMA
// =============================================================================

export function hangUp() {
    if (peerConnection) {
        peerConnection.ontrack = null;
        peerConnection.onicecandidate = null;
        peerConnection.onconnectionstatechange = null;
        peerConnection.close();
    }

    localStream?.getTracks().forEach(track => track.stop());

    remoteVideo?.removeEventListener("loadedmetadata", reportRemoteSize);
    remoteVideo?.removeEventListener("resize", reportRemoteSize);

    if (localVideo) localVideo.srcObject = null;
    if (remoteVideo) remoteVideo.srcObject = null;

    peerConnection = null;
    localStream = null;
    remoteStream = null;
    pendingCandidates = [];
    localVideo = null;
    remoteVideo = null;
}