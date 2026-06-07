using System;
using System.ComponentModel.DataAnnotations;

namespace OguzokShop.Models
{
    public class Review
    {
        public int Id { get; set; }

        [Required]
        public int ProductId { get; set; }

        public string? UserName { get; set; }

        [Required(ErrorMessage = "Введите текст отзыва")]
        public string Text { get; set; } = string.Empty;

        [Range(1, 5)]
        public int Rating { get; set; }

        public DateTime DateCreated { get; set; }
        
     
    }
}