using System.ComponentModel.DataAnnotations;

namespace OguzokShop.Models
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "Введите логин или Email")]
        public string UserName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Введите пароль")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        public bool RememberMe { get; set; }
    }
}