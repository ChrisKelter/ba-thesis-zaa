using System;
using System.Linq;
using AuthenticationService.Data.Model;

namespace AuthenticationService.Data
{
    public class DbInitializer
    {
        public static void Initialize(ZaaDbContext zaaDbContext)
        {
            zaaDbContext.Database.EnsureCreated();

            // Look for any users.
            if (zaaDbContext.Users.Any())
            {
                Console.WriteLine("EXISTS");
                return; // DB has been seeded
            }

            var users = new User[]
            {
                new User("Max", "Mustermann") {CreateDate = DateTime.Now, UpdateDate = DateTime.Now},
                new User("Susi", "Kauffrau") {CreateDate = DateTime.Now, UpdateDate = DateTime.Now},
                new User("Admin", "Istrator") {CreateDate = DateTime.Now, UpdateDate = DateTime.Now},
            };

            zaaDbContext.Users.AddRange(users);
            zaaDbContext.SaveChanges();
        }
    }
}