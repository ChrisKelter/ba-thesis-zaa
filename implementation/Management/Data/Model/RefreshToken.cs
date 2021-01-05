using System;
using System.ComponentModel.DataAnnotations;

namespace Management.Data.Model
{
    public class RefreshToken
    {
        [Key] public string Token { get; set; } = null!;
        public User User { get; set; } = null!;
        public Product Product { get; set; } = null!;
        public DateTime Expiration { get; set; } = DateTime.UtcNow;
    }
}