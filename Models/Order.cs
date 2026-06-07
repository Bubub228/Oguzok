using System;

namespace OguzokShop.Models
{
    public class Order
    {
        public int Id { get; set; }
        public string UserId { get; set; }
        public virtual ApplicationUser User { get; set; }
        public int ProductId { get; set; }
        public virtual Product Product { get; set; }
        public DateTime PurchaseDate { get; set; }
        public decimal PricePaid { get; set; }

   
        public string GeneratedKey { get; set; } = string.Empty;
        public string DownloadUrlAtPurchase { get; set; } = string.Empty;
    }
}