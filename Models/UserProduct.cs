using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OguzokShop.Models
{
    [Table("UserProducts")] // Это заставит EF искать именно "UserProducts"
    public class UserProduct
    {
        [Key]
        public int Id { get; set; }

        public string UserId { get; set; }
        public int ProductId { get; set; }

        public DateTime PurchaseDate { get; set; } = DateTime.UtcNow;
        public DateTime ExpiryDate { get; set; }

        // Связи
        [ForeignKey("UserId")]
        public virtual ApplicationUser User { get; set; }

        [ForeignKey("ProductId")]
        public virtual Product Product { get; set; }
    }
}