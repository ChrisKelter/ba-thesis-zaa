using System;
using System.Collections.Generic;
using AuthenticationService.Data;
using AuthenticationService.Data.Model;
using Microsoft.AspNetCore.Identity;

namespace Test
{
    public static class Utilities
    {
        public static void InitializeDbForTests(ZaaDbContext dbContext)
        {
            // Insert 2 user with password: Passwd1!
            var uSusi = dbContext.Users.Add(new User()
            {
                UserName =  "susi",
                NormalizedUserName = "SUSI",
                Email = "susi@example.com",
                PasswordHash = "AQAAAAEAACcQAAAAEDNz3AvRCsDjgzrMoub805HoYicuNJM788Qdiv5u7FgdTiztfbyJTnc4LbeF6QLKLA==",
            }).Entity;

            var uAdmin = dbContext.Users.Add(new User()
            {
                UserName = "admin",
                NormalizedEmail = "ADMIN",
                Email = "susi@example.com",
                PasswordHash = "AQAAAAEAACcQAAAAEDNz3AvRCsDjgzrMoub805HoYicuNJM788Qdiv5u7FgdTiztfbyJTnc4LbeF6QLKLA==",
            }).Entity;
            var adminRole = dbContext.Roles.Add(new UserRole
            {
                Name = UserRole.Admin, 
                NormalizedName = UserRole.Admin.ToUpper()
            }).Entity;
            dbContext.SaveChanges();

            dbContext.UserRoles.Add(new IdentityUserRole<string>
            {
                RoleId = adminRole.Id,
                UserId = uAdmin.Id
            });
            dbContext.SaveChanges();

            // Insert 2 Product Test data
            var managementProduct = dbContext.Products.Add(new Product
            {
                Name = "management",
                Id = "management",
                RedirectUris = new List<Uri> {new("https://management.example.com/login")},
                Users = new HashSet<User> {uAdmin}
            }).Entity;

            var testProduct = dbContext.Products.Add(new Product
            {
                Name = "testProduct",
                Id = "product-test-id",
                RedirectUris = new List<Uri> {new("https://example.com/login")},
                Users = new HashSet<User> {uAdmin, uSusi}
            }).Entity;
            
            dbContext.SaveChanges();
        }
    }
}