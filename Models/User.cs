using System;

namespace OguzokShop.Models
{
    public class User
    {
        public int Id { get; set; }
   
        public string Email { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;

        public string UserName { get; set; } = string.Empty;

        public decimal Balance { get; set; }



    }
}