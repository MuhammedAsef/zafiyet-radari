namespace ZafiyetRadari.Web.Security;

/// <summary>Controller'larda [EnableRateLimiting(...)] ile kullanılan politika adları. Sınırlar IP başına (WebSecurityExtensions).</summary>
public static class RateLimitPolicies
{
    /// <summary>Giriş ve kayıt (parola deneme yüzeyi): 5 dakikada 10 istek.</summary>
    public const string Authentication = "auth";

    /// <summary>Mail gönderen işlemler (şifremi unuttum, doğrulama maili tekrarı, kanal test maili): 15 dakikada 5 istek.</summary>
    public const string OutgoingMail = "mail";

    /// <summary>Maildeki tek kullanımlık linkler (e-posta doğrulama, şifre sıfırlama formu): 5 dakikada 30 istek.</summary>
    public const string AccountLink = "account-link";

    /// <summary>SBOM / lock dosyası yükleme: 10 dakikada 20 istek.</summary>
    public const string FileUpload = "upload";
}
