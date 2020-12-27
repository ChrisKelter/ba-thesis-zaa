using System;
using System.ComponentModel.DataAnnotations;

namespace AuthenticationService.Data.Model
{
    public class PkceChallenge
    {
        [Key] public string CodeChallenge { get; set; }

        public User User { get; set; }
        public Product Product { get; set; }
        public string Code { get; set; }
        public DateTime Expiration { get; set; }
    }
    
}