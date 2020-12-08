using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using Microsoft.AspNetCore.Identity;

namespace AuthenticationService.Data.Model
{
    public class User : IdentityUser
    {
        public DateTime CreateDate { get; set; } = DateTime.Now;
        public DateTime UpdateDate { get; set; } = DateTime.Now;

        public override string ToString() => $"{UserName} ({Id})";
    }
    
}