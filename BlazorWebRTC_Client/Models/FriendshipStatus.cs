using System.Text.Json.Serialization;

namespace BlazorWebRTC_Client.Models;

// API'deki FriendshipStatus enum'ının client karşılığı.
// API enum'ları yazı olarak gönderiyor ("RequestSent" gibi).
// Bu attribute, JSON'daki yazının enum değerine çevrilmesini sağlıyor.
[JsonConverter(typeof(JsonStringEnumConverter<FriendshipStatus>))]
public enum FriendshipStatus
{
    None,
    RequestSent,
    RequestReceived,
    Friends
}