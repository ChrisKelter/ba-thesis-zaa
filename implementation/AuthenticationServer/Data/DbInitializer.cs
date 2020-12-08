using System;
using System.Linq;
using AuthenticationService.Data.Model;
using Microsoft.AspNetCore.Identity;

namespace AuthenticationService.Data
{
    public class DbInitializer
    {
        public static void Initialize(ZaaDbContext context)
        {
            context.Database.EnsureCreated();

            // Look for any users.
            if (context.Users.Any())
            {
                Console.WriteLine("EXISTS");
                return; // DB has been seeded
            }

            // Passwd1!
            const string passwordHash =
                "AQAAAAEAACcQAAAAEDNz3AvRCsDjgzrMoub805HoYicuNJM788Qdiv5u7FgdTiztfbyJTnc4LbeF6QLKLA==";

            var userNames = new[] {"max", "susi", "admin"};
            var users = userNames.Select(u => new User
            {
                UserName = u, NormalizedUserName = u.ToUpper(), Email = $"{u}@example.com", PasswordHash = passwordHash
            });
            context.Users.AddRange(users);

            context.SaveChanges();
        }
    }
}