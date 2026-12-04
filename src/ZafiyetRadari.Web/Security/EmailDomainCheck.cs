using System.ComponentModel.DataAnnotations;

namespace ZafiyetRadari.Web.Security;

/// <summary>
/// Kayıtta e-posta alan adının yazım hatalarını yakalar. Amaç izin listesi değil (kurumsal adresler serbest),
/// yaygın sağlayıcıların ve uzantıların bariz yazım hatalarını kullanıcıya göstermek: gmal.com, hotmial.com, gmail.con...
/// Adresin gerçekten kullanıcıya ait olduğunu doğrulama maili kanıtlar; bu kontrol sadece yanlış adrese mail gitmesini önler.
/// </summary>
public static class EmailDomainCheck
{
    /// <summary>Yazım hatası kontrolünden muaf tutulan, gerçek ve yaygın sağlayıcı alan adları.</summary>
    private static readonly HashSet<string> KnownDomains = new(StringComparer.Ordinal)
    {
        "gmail.com", "googlemail.com",
        "hotmail.com", "hotmail.co.uk", "hotmail.fr", "hotmail.de", "hotmail.it", "hotmail.es",
        "outlook.com", "outlook.com.tr", "outlook.fr", "outlook.de", "outlook.es",
        "live.com", "live.co.uk", "msn.com",
        "yahoo.com", "yahoo.co.uk", "yahoo.fr", "yahoo.de", "ymail.com",
        "icloud.com", "me.com", "mac.com",
        "yandex.com", "yandex.com.tr", "yandex.ru",
        "proton.me", "protonmail.com", "pm.me",
        "aol.com", "gmx.com", "gmx.de", "gmx.net", "mail.com", "mail.ru", "email.com", "zoho.com", "mynet.com", "cloud.com"
    };

    /// <summary>Yazım hatası aranan sağlayıcı adları ve önerilecek doğru alan adı.</summary>
    private static readonly Dictionary<string, string> Providers = new(StringComparer.Ordinal)
    {
        ["gmail"] = "gmail.com",
        ["googlemail"] = "googlemail.com",
        ["hotmail"] = "hotmail.com",
        ["outlook"] = "outlook.com",
        ["yahoo"] = "yahoo.com",
        ["icloud"] = "icloud.com",
        ["yandex"] = "yandex.com",
        ["protonmail"] = "protonmail.com"
    };

    /// <summary>Var olmayan ama ".com" / ".net" / ".org" yerine sık yazılan uzantılar.</summary>
    private static readonly Dictionary<string, string> TldTypos = new(StringComparer.Ordinal)
    {
        ["con"] = "com", ["cmo"] = "com", ["cpm"] = "com", ["vom"] = "com", ["xom"] = "com",
        ["ocm"] = "com", ["comm"] = "com", ["coom"] = "com", ["cim"] = "com", ["cm"] = "com", ["om"] = "com",
        ["nte"] = "net", ["nett"] = "net", ["ent"] = "net",
        ["ogr"] = "org", ["orgg"] = "org", ["rog"] = "org"
    };

    /// <summary>
    /// Alan adı geçerli görünüyorsa null; değilse kullanıcıya gösterilecek mesaj.
    /// Biçim kontrolü (tek @ vb.) [EmailAddress] tarafından yapılır; burada sadece @ sonrasına bakılır.
    /// </summary>
    public static string? Check(string? email)
    {
        if (string.IsNullOrWhiteSpace(email))
        {
            return null; // [Required] ilgilenir
        }

        var at = email.LastIndexOf('@');
        if (at <= 0 || at == email.Length - 1)
        {
            return null; // [EmailAddress] ilgilenir
        }

        var domain = email[(at + 1)..].Trim().TrimEnd('.').ToLowerInvariant();
        var labels = domain.Split('.');

        if (labels.Length < 2 || labels.Any(l => l.Length == 0 || l.Length > 63 || l.StartsWith('-') || l.EndsWith('-')
                || !l.All(c => c is (>= 'a' and <= 'z') or (>= '0' and <= '9') or '-')))
        {
            return "E-posta alan adı geçersiz görünüyor (ör. ornek.com).";
        }

        var tld = labels[^1];
        var tldValid = tld.StartsWith("xn--", StringComparison.Ordinal)
            ? tld.Length > 4
            : tld.Length is >= 2 and <= 24 && tld.All(char.IsAsciiLetterLower);
        if (!tldValid)
        {
            return "E-posta adresinin uzantısı geçersiz görünüyor (ör. .com, .com.tr).";
        }

        if (KnownDomains.Contains(domain))
        {
            return null;
        }

        var name = labels[0];

        // Sağlayıcı adı doğru, uzantı hatalı: gmail.con, hotmail.cm, gmail.co
        if (Providers.TryGetValue(name, out var providerDomain)
            && (TldTypos.ContainsKey(tld) || (labels.Length == 2 && tld == "co") || name == "gmail"))
        {
            return Suggest(email, at, providerDomain);
        }

        // Sağlayıcı adında yazım hatası: gmal.com, hotmial.com, outlok.com, yaho.com
        if (labels.Length <= 3)
        {
            foreach (var (provider, correct) in Providers)
            {
                var distance = Distance(name, provider);
                var limit = provider.Length >= 7 ? 2 : 1;
                if (distance > 0 && distance <= limit)
                {
                    return Suggest(email, at, correct);
                }
            }
        }

        // Herhangi bir alan adında yaygın uzantı hatası: firma.con, firma.cmo
        if (TldTypos.TryGetValue(tld, out var correctTld))
        {
            var fixedDomain = string.Join('.', labels[..^1]) + "." + correctTld;
            return Suggest(email, at, fixedDomain);
        }

        return null;
    }

    private static string Suggest(string email, int at, string domain) =>
        $"E-posta adresinde yazım hatası olabilir. {email[..at]}@{domain} mi demek istedin?";

    /// <summary>Damerau-Levenshtein (OSA): harf ekleme, silme, değiştirme ve yan yana iki harfin yer değiştirmesi 1 sayılır.</summary>
    internal static int Distance(string a, string b)
    {
        var d = new int[a.Length + 1, b.Length + 1];
        for (var i = 0; i <= a.Length; i++) d[i, 0] = i;
        for (var j = 0; j <= b.Length; j++) d[0, j] = j;

        for (var i = 1; i <= a.Length; i++)
        {
            for (var j = 1; j <= b.Length; j++)
            {
                var cost = a[i - 1] == b[j - 1] ? 0 : 1;
                d[i, j] = Math.Min(Math.Min(d[i - 1, j] + 1, d[i, j - 1] + 1), d[i - 1, j - 1] + cost);
                if (i > 1 && j > 1 && a[i - 1] == b[j - 2] && a[i - 2] == b[j - 1])
                {
                    d[i, j] = Math.Min(d[i, j], d[i - 2, j - 2] + 1);
                }
            }
        }

        return d[a.Length, b.Length];
    }
}

/// <summary>Kayıt formunda <see cref="EmailDomainCheck"/> kuralını uygular.</summary>
[AttributeUsage(AttributeTargets.Property)]
public sealed class LikelyValidEmailDomainAttribute : ValidationAttribute
{
    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        var message = EmailDomainCheck.Check(value as string);
        return message is null
            ? ValidationResult.Success
            : new ValidationResult(message, validationContext.MemberName is { } member ? [member] : null);
    }
}
