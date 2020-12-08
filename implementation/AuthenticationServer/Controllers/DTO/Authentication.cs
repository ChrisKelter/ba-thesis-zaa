using System.ComponentModel.DataAnnotations;

namespace AuthenticationService.Controllers.DTO
{
    public class LoginRequest
    {
        public string UserName { get; set; } = null!;
        public string Password { get; set; } = null!;
    }


    public class RegisterRequest
    {
        public string UserName { get; set; } = null!;

        [EmailAddress] public string Email { get; set; } = null!;

        public string Password { get; set; } = null!;
    }
}