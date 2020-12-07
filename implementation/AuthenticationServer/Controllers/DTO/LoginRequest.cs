using System.ComponentModel.DataAnnotations;

namespace AuthenticationService.Controllers.DTO
{
    public class LoginRequest
    {
       public string Username { get; set; }
       public string Password { get; set; }
    }


    public class RegisterModel
    {
        public string Username { get; set; }  
  
        [EmailAddress]  
        public string Email { get; set; }  
  
        public string Password { get; set; }  
    }
}