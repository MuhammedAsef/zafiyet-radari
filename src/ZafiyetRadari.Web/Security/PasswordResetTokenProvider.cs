using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;

namespace ZafiyetRadari.Web.Security;

/// <summary>
/// Şifre sıfırlama token'ları için ayrı sağlayıcı. Varsayılan DataProtector sağlayıcısının ömrü (24 saat)
/// e-posta doğrulamaya göre ayarlı; sıfırlama linki daha kısa yaşamalı.
/// Token kullanıcının security stamp'ine bağlıdır: şifre değişince stamp yenilenir ve link geçersiz olur (tek kullanımlık).
/// </summary>
public sealed class PasswordResetTokenProvider(
    IDataProtectionProvider dataProtectionProvider,
    IOptions<PasswordResetTokenProviderOptions> options,
    ILogger<DataProtectorTokenProvider<IdentityUser>> logger)
    : DataProtectorTokenProvider<IdentityUser>(dataProtectionProvider, options, logger)
{
    public const string ProviderName = "PasswordReset";
}

public sealed class PasswordResetTokenProviderOptions : DataProtectionTokenProviderOptions
{
}
