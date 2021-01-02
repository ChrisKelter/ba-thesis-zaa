using System.ComponentModel.DataAnnotations;

namespace AuthenticationService.Data.Model
{
    public class RefreshToken
    {
        [Key] public string Token { get; set; }
        public User User { get; set; }
        public Product Product { get; set; }
    }
}