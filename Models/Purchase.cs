using OguzokShop.Models;
using System.ComponentModel.DataAnnotations.Schema;
namespace OguzokShop.Models
{
    public class Purchase
    {
        
        public int Id { get; set; }
        public string ProductName { get; set; }
        public decimal Price { get; set; }

        public DateTime Date { get; set; }

        public string UserId { get; set; }
        public virtual ApplicationUser User { get; set; }
    }
}