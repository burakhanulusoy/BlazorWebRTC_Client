namespace BlazorWebRTC_Client.Models;

// API'deki BaseResult'ın client tarafındaki karşılığı.
// API her cevabı { data, errors, isSuccessful } formatında gönderiyor.
// Bu sınıf o JSON'u C# nesnesine çevirmemizi sağlıyor.
public class BaseResult<T>
{
    // İşlem başarılıysa gelen veri (ör. token, kullanıcı listesi)
    public T? Data { get; set; }

    // Hata varsa hata listesi
    public List<Error> Errors { get; set; } = new();









    // Hata yoksa başarılı (API'deki mantığın aynısı)
    public bool IsSuccessful => Errors.Count == 0;

    // API'ye hiç ulaşılamadığında ya da cevap bozuk geldiğinde
    // client tarafında kendimiz hata sonucu üretmek için kullanacağız.
    public static BaseResult<T> Fail(string message) =>
        new() { Errors = new() { new Error { ErrorMessage = message } } };
}

public class Error
{
    public string PropertyName { get; set; } = string.Empty;   // hangi alanla ilgili (ör. "Email")
    public string ErrorMessage { get; set; } = string.Empty;   // kullanıcıya gösterilecek mesaj
}