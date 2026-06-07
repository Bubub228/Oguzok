using System.ComponentModel.DataAnnotations;

namespace OguzokShop.ViewModels
{
    public class ForgotPasswordViewModel
    {
        [Required(ErrorMessage = "Введите Email")]
        [EmailAddress]
        public string Email { get; set; }
    }
}