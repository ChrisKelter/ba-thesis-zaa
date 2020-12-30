using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AuthenticationService.Controllers.DTO
{
    public class UserEditRequest
    {
        public string UserName { get; set; } = null!;

        [EmailAddress] public string Email { get; set; } = null!;

        public string? Password { get; set; }

        public IEnumerable<string> Roles { get; set; } = Array.Empty<string>();
    }
}