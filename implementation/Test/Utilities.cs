using System;
using System.Collections.Generic;
using Management.Data;
using Management.Data.Model;
using Microsoft.AspNetCore.Identity;

namespace Test
{
    public static class Utilities
    {
        public static void InitializeDbForTests(ZaaDbContext dbContext)
        {
            // Insert 3 user with password: Passwd1!
            var uSusi = dbContext.Users.Add(new User
            {
                Id = "user-id-susi",
                UserName =  "susi",
                NormalizedUserName = "SUSI",
                Email = "susi@example.com",
                PasswordHash = "AQAAAAEAACcQAAAAEDNz3AvRCsDjgzrMoub805HoYicuNJM788Qdiv5u7FgdTiztfbyJTnc4LbeF6QLKLA==",
            }).Entity;
            
            var uFranz = dbContext.Users.Add(new User()
            {
                Id  = "user-id-franz",
                UserName =  "franz",
                NormalizedUserName = "FRANZ",
                Email = "franz@example.com",
                PasswordHash = "AQAAAAEAACcQAAAAEDNz3AvRCsDjgzrMoub805HoYicuNJM788Qdiv5u7FgdTiztfbyJTnc4LbeF6QLKLA==",
            }).Entity;

            var uAdmin = dbContext.Users.Add(new User
            {
                Id = "user-id-admin",
                UserName = "admin",
                NormalizedUserName = "ADMIN",
                Email = "admin@example.com",
                PasswordHash = "AQAAAAEAACcQAAAAEDNz3AvRCsDjgzrMoub805HoYicuNJM788Qdiv5u7FgdTiztfbyJTnc4LbeF6QLKLA==",
            }).Entity;
            var adminRole = dbContext.Roles.Add(new UserRole
            {
                Name = UserRole.Admin, 
                NormalizedName = UserRole.Admin.ToUpper()
            }).Entity;

            dbContext.UserRoles.Add(new IdentityUserRole<string>
            {
                RoleId = adminRole.Id,
                UserId = uAdmin.Id
            });

            // Insert 2 Product Test data
            var managementProduct = dbContext.Products.Add(new Product
            {
                Name = "management",
                ID = "management",
                RedirectUris = new List<Uri> {new("https://management.example.com/login")},
                Users = new HashSet<User> {uAdmin}
            }).Entity;

            var testProduct = dbContext.Products.Add(new Product
            {
                Name = "testProduct",
                ID = "product-test-id",
                RedirectUris = new List<Uri> {new("https://example.com/login")},
                Users = new HashSet<User> {uAdmin, uSusi}
            }).Entity;
            
            dbContext.SaveChanges();
        }
    }
}