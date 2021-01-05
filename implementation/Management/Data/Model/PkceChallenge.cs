using System;
using System.ComponentModel.DataAnnotations;

namespace Management.Data.Model
{
    public class PkceChallenge
    {
        [Key] public string CodeChallenge { get; set; } = null!;
        public User User { get; set; } = null!;
        public Product Product { get; set; } = null!;
        public string Code { get; set; } = null!;
        public DateTime Expiration { get; set; } = DateTime.UtcNow;
    }
}