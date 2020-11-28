using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using authentication_service.Data.Model;

namespace authentication_service.Data
{
    public class DbInitializer
    {
        public static void Initialize(AuthenticationServiceContext context)
        {
            context.Database.EnsureCreated();

            // Look for any users.
            if (context.Users.Any())
            {
                Console.WriteLine("EXISTS");
                return;   // DB has been seeded
            }

            var users = new User[]
            {
                new User{FirstName = "Max", LastName = "Mustermann", CreateDate = DateTime.Now, UpdateDate = DateTime.Now},
                new User{FirstName = "Susi", LastName = "Kauffrau", CreateDate = DateTime.Now, UpdateDate = DateTime.Now},
                new User{FirstName = "Admin", LastName = "Istrator", CreateDate = DateTime.Now, UpdateDate = DateTime.Now},
            };

            foreach(User user in users)
            {
                context.Users.Add(user);
            }
            context.SaveChanges();
        }
    }
}
