using ZafiyetRadari.Web.Security;

namespace ZafiyetRadari.UnitTests.Security;

/// <summary>Kayıtta alan adı yazım hatası kontrolü: kurumsal adresler serbest, bariz sağlayıcı/uzantı hataları yakalanır.</summary>
public sealed class EmailDomainCheckTests
{
    [Theory]
    [InlineData("kisi@gmail.com")]
    [InlineData("kisi@hotmail.fr")]
    [InlineData("kisi@outlook.com.tr")]
    [InlineData("kisi@yahoo.co.uk")]
    [InlineData("kisi@aa.com.tr")]              // kurumsal
    [InlineData("kisi@uludag.edu.tr")]
    [InlineData("kisi@sub.firma.com.tr")]
    [InlineData("kisi@aon.com")]                // aol.com'a benzer ama gerçek şirket
    [InlineData("kisi@mail.ru")]                // gmail'e benzer ama gerçek sağlayıcı
    [InlineData("kisi@firma.co")]               // .co geçerli bir uzantı
    [InlineData("kisi@xn--bcher-kva.de")]       // punycode
    public void Accepts_RealDomains(string email) =>
        Assert.Null(EmailDomainCheck.Check(email));

    [Theory]
    [InlineData("kisi@gmal.com", "kisi@gmail.com")]
    [InlineData("kisi@gamil.com", "kisi@gmail.com")]       // yer değiştirme
    [InlineData("kisi@gmail.con", "kisi@gmail.com")]
    [InlineData("kisi@gmail.co", "kisi@gmail.com")]
    [InlineData("kisi@gmail.com.tr", "kisi@gmail.com")]    // gmail'in tek alan adı var
    [InlineData("kisi@hotmial.com", "kisi@hotmail.com")]
    [InlineData("kisi@outlok.com", "kisi@outlook.com")]
    [InlineData("kisi@yahooo.com", "kisi@yahoo.com")]
    [InlineData("kisi@firma.con", "kisi@firma.com")]
    public void SuggestsCorrection_ForTypos(string email, string suggestion)
    {
        var message = EmailDomainCheck.Check(email);

        Assert.NotNull(message);
        Assert.Contains(suggestion, message, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("kisi@gmail")]
    [InlineData("kisi@gmail.c")]
    [InlineData("kisi@gmail.123")]
    [InlineData("kisi@-firma.com")]
    [InlineData("kisi@firma..com")]
    public void Rejects_InvalidDomainOrExtension(string email) =>
        Assert.NotNull(EmailDomainCheck.Check(email));
}
