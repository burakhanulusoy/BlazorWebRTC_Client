<div align="center">

# 💬📹 BlazorWebRTC

### Arkadaş ekle · Anlık mesajlaş · Görüntülü konuş

**Blazor WebAssembly**, **ASP.NET Core**, **SignalR** ve **WebRTC** ile geliştirilmiş,<br/>
tarayıcıda çalışan gerçek zamanlı bir sosyal iletişim uygulaması.

<br/>

![.NET](https://img.shields.io/badge/.NET_8-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![Blazor](https://img.shields.io/badge/Blazor_WebAssembly-512BD4?style=for-the-badge&logo=blazor&logoColor=white)
![SignalR](https://img.shields.io/badge/SignalR-0078D4?style=for-the-badge&logo=dotnet&logoColor=white)
![WebRTC](https://img.shields.io/badge/WebRTC-333333?style=for-the-badge&logo=webrtc&logoColor=white)
![PostgreSQL](https://img.shields.io/badge/PostgreSQL-4169E1?style=for-the-badge&logo=postgresql&logoColor=white)

![EF Core](https://img.shields.io/badge/EF_Core_8-68217A?style=for-the-badge&logo=dotnet&logoColor=white)
![JWT](https://img.shields.io/badge/JWT-000000?style=for-the-badge&logo=jsonwebtokens&logoColor=white)
![Bootstrap](https://img.shields.io/badge/Bootstrap_5-7952B3?style=for-the-badge&logo=bootstrap&logoColor=white)
![Clean Architecture](https://img.shields.io/badge/Clean_Architecture-2E7D32?style=for-the-badge)
![CQRS](https://img.shields.io/badge/CQRS_+_MediatR-E65100?style=for-the-badge)

</div>

---

## 🚀 Proje Nedir?

**BlazorWebRTC**, kullanıcıların birbirini **arkadaş olarak eklediği**, **anlık mesajlaştığı** ve tek tıkla **görüntülü görüştüğü** bir web uygulamasıdır. WhatsApp ve Messenger'daki temel deneyimin tarayıcıda, tamamen **C# ve .NET** ile yazılmış halidir.

- 👥 **Arkadaşlık:** Kullanıcıları keşfet, istek gönder, kabul et.
- 💬 **Mesajlaşma:** Mesajlar sayfa yenilenmeden **anında** karşı tarafa düşer. Karşı tarafın *yazıyor...* olduğunu görür, mesajının **okunduğunu** (✓✓) anlarsın.
- 📹 **Görüntülü arama:** Arkadaşını ara; zil çalsın, kabul etsin, yüz yüze konuşun. Görüntü ve ses **sunucudan geçmeden**, doğrudan iki tarayıcı arasında akar.
- 🟢 **Çevrimiçi durumu:** Hangi arkadaşının çevrimiçi olduğunu anlık görürsün. Bu bilgiyi **sadece arkadaşların** görebilir.
- 🔔 **Bildirimler:** Yeni mesajda ses, bildirim kutusu ve okunmamış sayısı. Cevapsız aramalar da kaybolmaz.

> [!NOTE]
> Bu proje öğrenme ve portföy amacıyla geliştirilmiştir; canlı ortam (production) için yapılandırılmamıştır.

---

## 📑 İçindekiler

- [✨ Özellikler](#-özellikler)
- [🧰 Kullanılan Teknolojiler](#-kullanılan-teknolojiler)
- [🏛️ Mimari](#️-mimari)
- [⚡ Nasıl Çalışıyor?](#-nasıl-çalışıyor)
- [📂 Klasör Yapısı](#-klasör-yapısı)
- [🛠️ Kurulum](#️-kurulum)
- [▶️ Çalıştırma](#️-çalıştırma)
- [🎥 Görüntülü Aramayı Test Etme](#-görüntülü-aramayı-test-etme)
- [🔌 API Uç Noktaları](#-api-uç-noktaları)
- [📡 SignalR Hub](#-signalr-hub)
- [⚠️ Bilinen Sınırlamalar](#️-bilinen-sınırlamalar)
- [🗺️ Yol Haritası](#️-yol-haritası)

---

## ✨ Özellikler

<table>
<tr>
<td width="50%" valign="top">

### 🔐 Kimlik Doğrulama
- ASP.NET Core **Identity** ile kayıt ve giriş
- **JWT** tabanlı kimlik doğrulama
- 🖼️ Önizlemeli **profil resmi** yükleme
- 🔒 Hatalı girişlerde **hesap kilitleme**
- 🇹🇷 Türkçe doğrulama ve hata mesajları
- ⏱️ Token süresi dolunca **otomatik çıkış**

</td>
<td width="50%" valign="top">

### 👥 Arkadaşlık Sistemi
- 🔍 Kullanıcıları **arkadaşlık durumuyla** keşfet
- ➕ İstek **gönder** / ↩️ **geri çek**
- ✅ **Kabul et** / ❌ **reddet**
- 📥 Gelen ve 📤 gönderilen istek sekmeleri
- 🗑️ Arkadaşlıktan çıkarma (onaylı)

</td>
</tr>
<tr>
<td width="50%" valign="top">

### 💬 Anlık Mesajlaşma
- ⚡ **SignalR** ile gerçek zamanlı mesajlar
- ✍️ *"yazıyor..."* göstergesi
- ✓ gönderildi / ✓✓ **okundu** bilgisi
- 📜 Sayfalı mesaj geçmişi
- 🗂️ **Sohbet listesi:** son mesaj, zaman, okunmamış sayısı

</td>
<td width="50%" valign="top">

### 🔔 Bildirimler & Çevrimiçi Durumu
- 🟢 Arkadaşların **çevrimiçi / çevrimdışı** durumu
- 🔊 Yeni mesaj sesi *(Web Audio API, ses dosyası yok)*
- 💭 Tıklanabilir **bildirim kutusu**
- 🔴 Menüde **okunmamış rozeti**
- 🏷️ Sekme başlığında sayaç: `(3) Friendship App`

</td>
</tr>
</table>

### 📹 Görüntülü Arama (WebRTC)

| | Özellik |
|:-:|---|
| 📞 | Arkadaşlar arası birebir **görüntülü ve sesli** arama |
| 🎵 | Gelen arama **zil sesi**, giden arama **bekleme sesi** |
| ✅ | Kabul et · ❌ Reddet · ✖️ İptal · 📴 Kapat |
| 🚦 | **Meşgul** ve **çevrimdışı** kontrolü, 30 sn cevapsız kalınca otomatik kapanma |
| 📵 | **Cevapsız aramalar** sohbete kaydedilir ve bildirim olarak gelir |
| 🎤 | Mikrofon ve 📷 kamera aç/kapat, ⏱️ görüşme süresi sayacı |
| 🪟 | Üç görünüm: **pencere**, **tam ekran**, görüşme sürerken gezinmeyi sağlayan **küçük pencere** |
| 📱 | **Telefon ve bilgisayar için ayrı tasarım**; pencere karşı tarafın görüntü yönüne (dikey/yatay) göre şekillenir |
| 🎞️ | **720p** görüntü, yankı engelleme ve gürültü azaltma |

---

## 🧰 Kullanılan Teknolojiler

| Katman | Teknoloji | Ne için? |
|---|---|---|
| 🖥️ **Frontend** | Blazor WebAssembly (.NET 8), Bootstrap 5 | C# ile tarayıcıda çalışan arayüz |
| ⚙️ **Backend** | ASP.NET Core 8 Web API | REST API |
| 📡 **Gerçek zamanlı** | ASP.NET Core **SignalR** | Anlık mesaj, çevrimiçi durumu, arama sinyalleri |
| 🎥 **Görüntülü arama** | **WebRTC** (tarayıcı yerleşik API) + Google STUN | Tarayıcıdan tarayıcıya görüntü ve ses |
| 🗄️ **Veritabanı** | PostgreSQL + Entity Framework Core 8 (Npgsql) | Kullanıcılar, arkadaşlıklar, mesajlar |
| 🔐 **Güvenlik** | ASP.NET Core Identity + JWT Bearer | Kayıt, giriş, yetkilendirme |
| 🧩 **Mimari** | MediatR (CQRS), FluentValidation, AutoMapper | Düzenli, test edilebilir iş mantığı |

---

## 🏛️ Mimari

Backend, bağımlılıkların her zaman içe (Domain'e) doğru aktığı **Clean Architecture** ile katmanlara ayrılmıştır.

```mermaid
flowchart TB
    Client["🖥️ Blazor WebAssembly<br/>Client"]

    subgraph Backend["⚙️ Backend (ASP.NET Core 8)"]
        API["🌐 API<br/>Controller · SignalR Hub · Middleware"]
        App["🧠 Application<br/>CQRS · Validation · Interface'ler"]
        Pers["💾 Persistence<br/>EF Core · Repository"]
        Infra["🔧 Infrastructure<br/>Kullanıcı · Çevrimiçi · Arama takibi"]
        Dom["📦 Domain<br/>Entity'ler"]
    end

    DB[("🐘 PostgreSQL")]

    Client -- "HTTP / REST" --> API
    Client <-. "SignalR (WebSocket)" .-> API
    Client <-. "🎥 WebRTC (P2P)" .-> Client

    API --> App
    API --> Pers
    API --> Infra
    Pers --> App
    Infra --> App
    App --> Dom
    Pers --> DB

    classDef client fill:#7c3aed,stroke:#5b21b6,color:#fff
    classDef api fill:#2563eb,stroke:#1e40af,color:#fff
    classDef app fill:#ea580c,stroke:#c2410c,color:#fff
    classDef pers fill:#0891b2,stroke:#0e7490,color:#fff
    classDef infra fill:#16a34a,stroke:#15803d,color:#fff
    classDef dom fill:#db2777,stroke:#be185d,color:#fff
    classDef db fill:#1e3a8a,stroke:#172554,color:#fff

    class Client client
    class API api
    class App app
    class Pers pers
    class Infra infra
    class Dom dom
    class DB db
```

| Proje | Sorumluluk | Referanslar |
|---|---|---|
| 📦 **Domain** | Entity'ler: `AppUser`, `Request`, `UserFriend`, `MessageRoom`, `Message` | — |
| 🧠 **Application** | Command/Query'ler, handler'lar, validator'lar, interface'ler, `BaseResult<T>` | Domain |
| 💾 **Persistence** | `AppDbContext`, migration'lar, repository'ler | Application |
| 🔧 **Infrastructure** | Token'dan kullanıcı okuma, çevrimiçi ve arama durumu takibi | Application |
| 🌐 **API** | Controller'lar, SignalR hub, hata yönetimi, bildirim gönderici | Application, Persistence, Infrastructure |
| 🖥️ **Client** | Blazor WebAssembly arayüzü | API ile HTTP + SignalR üzerinden |

### 🎯 Temel Tasarım Kararları

- 🧩 **CQRS + MediatR:** Her işlem ayrı bir command/query ve handler. Controller'lar sadece isteği iletir.
- ✅ **Doğrulama pipeline'ı:** FluentValidation kuralları, bir MediatR behavior'u ile handler'dan **önce** otomatik çalışır.
- 📦 **Standart cevap:** Bütün endpoint'ler `{ data, errors, isSuccessful }` formatında `BaseResult<T>` döner.
- 🛡️ **Merkezi hata yönetimi:** Beklenmeyen hatalar middleware'de yakalanır, loglanır, `traceId` ile döner.
- 🔐 **Güvenlik:** İşlemi yapan kullanıcı her zaman **token'dan** okunur, istek gövdesinden asla alınmaz.
- 🔌 **Bağımsız katmanlar:** Application, SignalR'ı tanımaz; sadece `IChatNotifier` arayüzünü kullanır.

---

## ⚡ Nasıl Çalışıyor?

### 💬 Bir mesajın yolculuğu

Mesaj **REST** ile gönderilip veritabanına kaydedilir, ardından **SignalR** ile karşı tarafa anında iletilir.

```mermaid
sequenceDiagram
    autonumber
    participant A as 👤 Ali (Blazor)
    participant API as ⚙️ API
    participant DB as 🐘 PostgreSQL
    participant H as 📡 UserHub
    participant B as 👤 Ayşe (Blazor)

    A->>API: POST /api/messages/{ayşe}/send
    API->>API: ✅ Doğrulama + arkadaş mı?
    API->>DB: 💾 Mesajı kaydet
    API->>H: IChatNotifier
    H-->>B: ⚡ MessageReceived
    Note over B: 🔔 Ses + bildirim + rozet
    API-->>A: ✓ Kaydedilen mesaj
    B->>API: POST /api/messages/{ali}/read
    API->>H: okundu bilgisi
    H-->>A: ✓✓ MessagesRead
```

### 📹 Bir görüntülü aramanın yolculuğu

Harici bir servis kullanılmaz. **SignalR hub'ı** iki tarayıcının birbirini bulmasını sağlayan **aracıdır** (signaling). Bağlantı kurulduktan sonra görüntü ve ses **sunucudan geçmeden** doğrudan akar.

```mermaid
sequenceDiagram
    autonumber
    participant A as 👤 Ali
    participant H as 📡 UserHub
    participant B as 👤 Ayşe

    A->>H: 📞 CallUser(Ayşe)
    H-->>B: 🔔 IncomingCall (zil çalar)
    B->>H: ✅ AcceptCall(Ali)
    H-->>A: CallAccepted
    A->>H: 📝 SendOffer (teklif)
    H-->>B: ReceiveOffer
    B->>H: 📝 SendAnswer (cevap)
    H-->>A: ReceiveAnswer
    A->>H: 🧭 ICE adayları
    H-->>B: 🧭 ICE adayları
    B->>H: 🧭 ICE adayları
    H-->>A: 🧭 ICE adayları
    Note over A,B: 🎥 Görüntü ve ses DOĞRUDAN akar (P2P) — sunucudan geçmez
```

| WebRTC kavramı | Anlamı |
|---|---|
| 📷 `getUserMedia` | Kamerayı ve mikrofonu açar |
| 🔗 `RTCPeerConnection` | İki tarayıcı arasındaki bağlantı |
| 📝 **Offer / Answer** | "Şu formatlarda görüntü gönderebilirim" — "Anlaştık" |
| 🧭 **ICE candidate** | "Bana şu adreslerden ulaşabilirsin" |
| 🌍 **STUN** | Tarayıcıya internette nasıl göründüğünü söyler |

---

## 📂 Klasör Yapısı

```
📦 BlazorWebRTC
│
├── 📦 BlazorWebRTC_Domain
│   └── Entities/
│       ├── Common/                 # BaseEntity (Id, CreatedAt)
│       ├── AppUser.cs · AppRole.cs
│       ├── Request.cs              # Arkadaşlık isteği
│       ├── UserFriend.cs           # Arkadaşlık
│       ├── MessageRoom.cs          # İki kişi arasındaki sohbet odası
│       └── Message.cs
│
├── 🧠 BlazorWebRTC_Application
│   ├── Base/                       # BaseResult<T>, Error
│   ├── Behaviors/                  # ValidationBehavior (MediatR pipeline)
│   ├── Contracts/                  # Repository ve servis arayüzleri
│   ├── Enums/                      # FriendshipStatus
│   ├── Extensions/                 # DI kayıtları
│   ├── Features/
│   │   ├── Commands/               # Register, Login, SendFriendRequest, SendMessage...
│   │   ├── Queries/                # GetUsers, GetFriends, GetMessages, GetConversations...
│   │   ├── Handlers/               # Command & query handler'ları
│   │   └── Results/                # Dönüş modelleri
│   ├── Mappings/                   # AutoMapper profilleri
│   ├── Services/                   # JwtService, FileService
│   └── Validators/                 # FluentValidation kuralları
│
├── 💾 BlazorWebRTC_Persistence
│   ├── Concrete/                   # User / Friendship / Message repository'leri
│   ├── Context/                    # AppDbContext + Fluent API
│   ├── Extensions/                 # DbContext, Identity, repository kayıtları
│   └── Migrations/
│
├── 🔧 BlazorWebRTC_Infrastructure
│   ├── Extensions/
│   └── Services/                   # CurrentUserService · PresenceTracker · CallTracker
│
├── 🌐 BlazorWebRTC_API
│   ├── Controllers/                # Users · FriendRequests · Friends · Messages
│   ├── CustomMiddlewares/          # Global hata yönetimi
│   ├── Hubs/                       # 📡 UserHub (çevrimiçi, mesaj, arama)
│   ├── Notifiers/                  # ChatNotifier (IHubContext)
│   ├── wwwroot/profiles/           # Yüklenen profil resimleri
│   └── Program.cs
│
└── 🖥️ BlazorWebRTC_Client
    ├── Models/                     # API cevaplarının client karşılıkları
    ├── Pages/                      # Index · Login · Register · Users · Requests · Friends · Messages · Chat
    ├── Services/
    │   ├── Api/                    # AuthApi · UserApi · FriendRequestApi · FriendApi · MessageApi
    │   ├── AuthTokenHandler.cs     # Her isteğe token ekler, 401'de çıkış yaptırır
    │   ├── TokenStorage.cs         # localStorage
    │   ├── PresenceService.cs      # 📡 Tek SignalR bağlantısı
    │   ├── NotificationService.cs  # 🔔 Ses, bildirim, rozet
    │   ├── CallService.cs          # 📹 Görüntülü arama akışı
    │   └── WebRtcInterop.cs        # C# ↔ JavaScript köprüsü
    ├── Shared/                     # Header · Avatar · ToastContainer · CallOverlay
    ├── wwwroot/
    │   ├── js/webrtc.js            # 🎥 WebRTC modülü
    │   ├── appsettings.json        # ApiBaseUrl
    │   └── index.html              # 🔊 Sesler (Web Audio API)
    └── Program.cs
```

---

## 🛠️ Kurulum

### 📋 Gereksinimler

| Araç | Sürüm |
|---|---|
| 🟣 [.NET SDK](https://dotnet.microsoft.com/download/dotnet/8.0) | 8.0 |
| 🐘 [PostgreSQL](https://www.postgresql.org/download/) | 14+ |
| 💻 IDE | Visual Studio 2022 (17.8+) / 2026 ya da JetBrains Rider |
| 🌐 Tarayıcı | Chrome, Edge ya da Firefox (güncel) |

### 1️⃣ Projeyi klonlayın

```bash
git clone https://github.com/<kullanici-adi>/<repo-adi>.git
cd <repo-adi>
```

### 2️⃣ Gizli ayarları girin

> [!IMPORTANT]
> Veritabanı şifresi ve JWT anahtarı kaynak koda yazılmamalıdır. Geliştirme ortamında **User Secrets** kullanın.

```bash
cd BlazorWebRTC_API
dotnet user-secrets init

dotnet user-secrets set "ConnectionStrings:PostqreSqlConnection" "Host=localhost;Port=5432;Database=WebRTC;Username=postgres;Password=SIFRENIZ"

dotnet user-secrets set "JwtTokenOptions:Issuer" "blazorWebRtc.com"
dotnet user-secrets set "JwtTokenOptions:Audience" "www.blazorWebRtc.com"
dotnet user-secrets set "JwtTokenOptions:Key" "EN-AZ-32-KARAKTERLIK-RASTGELE-BIR-ANAHTAR"
dotnet user-secrets set "JwtTokenOptions:ExpireInMinutes" "15"
```

> [!TIP]
> Visual Studio'da API projesine sağ tıklayıp **Manage User Secrets** ile aynı ayarları JSON olarak da girebilirsiniz.

### 3️⃣ Veritabanını oluşturun

**Visual Studio — Package Manager Console**<br/>
*(Default project: `BlazorWebRTC_Persistence` · Startup project: `BlazorWebRTC_API`)*

```powershell
Update-Database
```

**ya da .NET CLI:**

```bash
dotnet tool install --global dotnet-ef
dotnet ef database update --project BlazorWebRTC_Persistence --startup-project BlazorWebRTC_API
```

### 4️⃣ Client ayarını kontrol edin

`BlazorWebRTC_Client/wwwroot/appsettings.json`

```json
{
  "ApiBaseUrl": "https://localhost:7170/"
}
```

---

## ▶️ Çalıştırma

API ve Client **birlikte** çalışmalıdır.

**🟣 Visual Studio**
1. Çözüme sağ tıklayın → **Configure Startup Projects**
2. **Multiple startup projects**
3. `BlazorWebRTC_API` ve `BlazorWebRTC_Client` → **Action: Start** · profil: **https**
4. **F5** 🚀

**⌨️ .NET CLI** *(iki ayrı terminal)*

```bash
dotnet run --project BlazorWebRTC_API --launch-profile https
dotnet run --project BlazorWebRTC_Client --launch-profile https
```

| | Uygulama | Adres |
|:-:|---|---|
| 🖥️ | Client | https://localhost:7168 |
| ⚙️ | API | https://localhost:7170 |
| 📘 | Swagger | https://localhost:7170/swagger |

> [!TIP]
> İlk kullanımda **Kayıt Ol** sayfasından en az iki kullanıcı oluşturun ve birbirinize arkadaşlık isteği gönderin.

---

## 🎥 Görüntülü Aramayı Test Etme

### 💻 Aynı bilgisayarda

İki kullanıcıyla iki ayrı tarayıcı penceresinde giriş yapın (ör. normal + gizli pencere).

İki pencere aynı kamerayı aynı anda kullanamazsa, ikinci kullanıcı için tarayıcıyı **sahte kamerayla** açın: `Win + R` →

```
chrome.exe --use-fake-device-for-media-stream --user-data-dir="%TEMP%\chrome-test" https://localhost:7168
```

Bu komut normal profilinizi etkilemeyen ayrı bir profil açar ve gerçek kamera yerine renkli bir test görüntüsü kullanır. Edge için `msedge.exe` yazabilirsiniz.

> [!NOTE]
> Aynı bilgisayardaki iki pencere aynı hoparlör ve mikrofonu paylaştığı için yankı oluşabilir; gerçek iki cihazda bu sorun yaşanmaz.

### 📱 Telefon ↔ 💻 Bilgisayar

Tarayıcılar kameraya yalnızca **HTTPS** üzerinden izin verir. Cihazlar arası test için Visual Studio'nun ücretsiz **Dev Tunnels** özelliği kullanılabilir:

1. **Start ▼ → Dev Tunnels → Create a Tunnel...** → Type: **Persistent** · Access: **Public**
2. Uygulamayı başlatın; adresleri **View → Other Windows → Dev Tunnels** penceresinde görün
3. Client'taki `ApiBaseUrl` → API'nin tünel adresi (`https://xxxx-7170.<bölge>.devtunnels.ms/`)
4. Telefonda Client'ın tünel adresini açın (`https://xxxx-7168.<bölge>.devtunnels.ms`)

> [!WARNING]
> Tünel, uygulama Visual Studio'dan çalıştığı sürece **herkese açıktır**. Adresi paylaşmayın, test bitince uygulamayı durdurun.

---

## 🔌 API Uç Noktaları

🔒 işaretli uç noktalar `Authorization: Bearer <token>` başlığı gerektirir.

<details>
<summary><b>👤 Kullanıcılar</b> — <code>api/users</code></summary>

| Metot | Adres | Açıklama |
|---|---|---|
| 🟢 POST | `/register` | Kayıt *(multipart/form-data, profil resmi isteğe bağlı)* |
| 🟢 POST | `/login` | Giriş, JWT döner |
| 🔵 GET 🔒 | `/others` | Diğer kullanıcılar + arkadaşlık durumları |

</details>

<details>
<summary><b>🤝 Arkadaşlık İstekleri</b> — <code>api/friend-requests</code></summary>

| Metot | Adres | Açıklama |
|---|---|---|
| 🟢 POST 🔒 | `/send` | İstek gönder |
| 🔵 GET 🔒 | `/incoming` | Gelen bekleyen istekler |
| 🔵 GET 🔒 | `/outgoing` | Gönderilen bekleyen istekler |
| 🟢 POST 🔒 | `/{requestId}/accept` | Kabul et |
| 🟢 POST 🔒 | `/{requestId}/reject` | Reddet |
| 🔴 DELETE 🔒 | `/{requestId}/cancel` | Geri çek |

</details>

<details>
<summary><b>👥 Arkadaşlar</b> — <code>api/friends</code></summary>

| Metot | Adres | Açıklama |
|---|---|---|
| 🔵 GET 🔒 | `/` | Arkadaş listesi |
| 🔴 DELETE 🔒 | `/{friendUserId}/remove` | Arkadaşlıktan çıkar |

</details>

<details>
<summary><b>💬 Mesajlar</b> — <code>api/messages</code></summary>

| Metot | Adres | Açıklama |
|---|---|---|
| 🔵 GET 🔒 | `/conversations` | Sohbet listesi |
| 🔵 GET 🔒 | `/{friendUserId}?before=` | Mesaj geçmişi *(sayfalı, 30'ar)* |
| 🟢 POST 🔒 | `/{friendUserId}/send` | Mesaj gönder |
| 🟢 POST 🔒 | `/{friendUserId}/read` | Okundu olarak işaretle |

</details>

**📦 Standart cevap formatı**

```json
{
  "data": { },
  "errors": [
    { "propertyName": "Email", "errorMessage": "E-posta boş olamaz." }
  ],
  "isSuccessful": false
}
```

---

## 📡 SignalR Hub

**Adres:** `/hubs/user` · 🔒 JWT gerektirir (WebSocket'te token `access_token` sorgu parametresiyle gönderilir)

<table>
<tr>
<th>⬆️ Client → Hub</th>
<th>⬇️ Hub → Client</th>
</tr>
<tr>
<td valign="top">

| Metot | Açıklama |
|---|---|
| `Typing` | ✍️ Yazıyor sinyali |
| `CallUser` | 📞 Arama başlat |
| `AcceptCall` | ✅ Kabul et |
| `RejectCall` | ❌ Reddet |
| `EndCall` | 📴 Bitir / iptal |
| `SendOffer` | 📝 WebRTC teklifi |
| `SendAnswer` | 📝 WebRTC cevabı |
| `SendIceCandidate` | 🧭 Bağlantı adresi |

</td>
<td valign="top">

| Olay | Açıklama |
|---|---|
| `OnlineFriends` | 🟢 Çevrimiçi arkadaşlar |
| `FriendOnline` / `Offline` | 🟢⚪ Durum değişti |
| `MessageReceived` | 💬 Yeni mesaj |
| `FriendTyping` | ✍️ Yazıyor |
| `MessagesRead` | ✓✓ Okundu |
| `IncomingCall` | 🔔 Gelen arama |
| `CallAccepted` / `Rejected` / `Ended` | 📞 Arama durumu |
| `ReceiveOffer` / `Answer` / `IceCandidate` | 🎥 Signaling |

</td>
</tr>
</table>

---

## ⚠️ Bilinen Sınırlamalar

> [!WARNING]
> - 🧠 Çevrimiçi ve arama durumları sunucu belleğinde tutulur; tek sunucu için tasarlanmıştır (çoklu sunucu için Redis backplane gerekir).
> - 🌍 Yalnızca ücretsiz bir STUN sunucusu kullanılır; bazı kısıtlı ağlarda ayrıca bir **TURN** sunucusu gerekebilir.
> - 🗂️ Aranan kullanıcının birden fazla sekmesi açıksa arama tüm sekmelerde çalar.
> - 🔄 İki kullanıcı ikisi de çevrimiçiyken arkadaş olursa, durumlarını görmek için sayfa yenilenmelidir.
> - 🚧 Canlı ortam için yapılandırılmamıştır (CORS geliştirme adreslerine açık, refresh token yok).

---

## 🗺️ Yol Haritası

- [ ] 🟣 .NET 10'a geçiş
- [ ] 🔄 Refresh token
- [ ] 🧪 Unit ve integration testleri
- [ ] 🌍 TURN sunucusu desteği
- [ ] 👨‍👩‍👧 Grup sohbetleri
- [ ] 📎 Mesajlarda dosya ve resim paylaşımı
- [ ] ✏️ Kullanıcı profili düzenleme

---

<div align="center">

**C# · .NET · Blazor · SignalR · WebRTC** ile geliştirildi 💜

⭐ Projeyi beğendiyseniz yıldız vermeyi unutmayın!

</div>
