using System.ComponentModel.DataAnnotations;

namespace RAGnaRock.Web.Models;

public class RegisterViewModel
{
    [Display(Name = "Ad soyad")]
    [Required(ErrorMessage = "{0} zorunludur.")]
    [StringLength(100, ErrorMessage = "{0} en fazla {1} karakter olabilir.")]
    public string FullName { get; set; } = string.Empty;

    [Display(Name = "E-posta")]
    [Required(ErrorMessage = "{0} zorunludur.")]
    [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi girin.")]
    public string Email { get; set; } = string.Empty;

    [Display(Name = "Şifre")]
    [Required(ErrorMessage = "{0} zorunludur.")]
    [MinLength(6, ErrorMessage = "{0} en az {1} karakter olmalıdır.")]
    public string Password { get; set; } = string.Empty;

    [Display(Name = "Şifre tekrar")]
    [Required(ErrorMessage = "{0} zorunludur.")]
    [Compare(nameof(Password), ErrorMessage = "Şifreler aynı değil.")]
    public string ConfirmPassword { get; set; } = string.Empty;
}
