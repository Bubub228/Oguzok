using Microsoft.AspNetCore.Identity;

namespace OguzokShop.Models
{
    public class ApplicationUser : IdentityUser
    {
        // Добавляем поле баланса
        public decimal Balance { get; set; } = 0;
        public virtual ICollection<Purchase> Purchases { get; set; } = new List<Purchase>();
    }
}
