using System.ComponentModel.DataAnnotations;
using ZafiyetRadari.Web.Security;

namespace ZafiyetRadari.Web.Models.Account;

public sealed class ResetPasswordViewModel
{
    [Required]
    [StringLength(450)]
    public string UserId { get; set; } = string.Empty;

    [Required]
    [StringLength(2000)]
    public string Code { get; set; } = string.Empty;

    /// <summary>Sadece gösterim ve istemci tarafı şifre kuralı ("e-posta adını içermez") için; sunucu kullanıcıyı UserId'den bulur.</summary>
    public string? Email { get; set; }

    [Required(ErrorMessage = "Şifre gerekli.")]
    [StringLength(IdentitySetup.MaxPasswordLength, MinimumLength = IdentitySetup.MinPasswordLength,
        ErrorMessage = "Şifre {2} ile {1} karakter arasında olmalı.")]
    [DataType(DataType.Password)]
    [Display(Name = "Yeni şifre")]
    public string Password { get; set; } = string.Empty;

    [Required(ErrorMessage = "Şifre tekrarı gerekli.")]
    [Compare(nameof(Password), ErrorMessage = "Şifreler eşleşmiyor.")]
    [DataType(DataType.Password)]
    [Display(Name = "Yeni şifre (tekrar)")]
    public string ConfirmPassword { get; set; } = string.Empty;
}
