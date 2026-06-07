using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace OguzokShop.Models
{
    // Добавь это перечисление, чтобы исправить ошибку
    public enum ProductType
    {
        Cheat,
        Script
    }

    public class Product
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;
        public string? Tag { get; set; }

        public decimal Price1Day { get; set; }
        public decimal Price7Days { get; set; } 
        public decimal Price30Days { get; set; }
        public decimal Price365Days { get; set; } 

        public string? ImagePath { get; set; }
        public decimal Price { get; set; }
        public string ImageUrl { get; set; } = "";
        public double Rating { get; set; }

    
        public ProductType Type { get; set; }

        public string DownloadUrl { get; set; } = string.Empty;

        public string ProductKey { get; set; } = "OGUZ-SHOP-DEFAULT-KEY";

        public virtual ICollection<Review> Reviews { get; set; } = new List<Review>();
    }
}