using System.Collections.Generic;
namespace OguzokShop.Models
{
    public class UserProfile
    {
        public string Username { get; set; }
        public string Email { get; set; }
        public decimal Balance { get; set; }
        public List<Purchase> Purchases { get; set; } = new List<Purchase>();
    }

    public class UserPurchase
    {
        public string ProductName { get; set; }
        public DateTime PurchaseDate { get; set; }
        public DateTime ExpiryDate { get; set; } // Дата окончания подписки
        public string Status { get; set; } // "Активен" или "Истек"
    }
}