using System;
using System.ComponentModel.DataAnnotations;

namespace Management.Data.Model
{
    public class RefreshToken
    {
        [Key] public string Token { get; set; }
        public User User { get; set; }
        public Product Product { get; set; }
        
        public DateTime Expiration { get; set; }
    }
}