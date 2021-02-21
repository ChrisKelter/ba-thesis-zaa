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
            const string passwordHash = "AQAAAAEAACcQAAAAEDNz3AvRCsDjgzrMoub805HoYicuNJM788Qdiv5u7FgdTiztfbyJTnc4LbeF6QLKLA==";
            var uAdmin = dbContext.Users.Add(new User
            {
                Id = "user-id-admin",
                UserName = "admin",
                NormalizedUserName = "ADMIN",
                Email = "admin@example.com",
                PasswordHash = passwordHash,
                FirstName = "Admin",
                LastName = "Istrator",
                WindowsIdentity = "DOMAIN\\WindowsIdentity"
            }).Entity;
            
            
            var uSusi = dbContext.Users.Add(new User
            {
                Id = "user-id-susi",
                UserName =  "susi",
                NormalizedUserName = "SUSI",
                Email = "susi@example.com",
                PasswordHash = passwordHash,
                FirstName = "Susi",
                LastName = "Kaufgern",
                CreateObjectUser = uAdmin,
                UpdateObjectUser = uAdmin
            }).Entity;
            
            var uFranz = dbContext.Users.Add(new User()
            {
                Id  = "user-id-franz",
                UserName =  "franz",
                NormalizedUserName = "FRANZ",
                Email = "franz@example.com",
                PasswordHash = passwordHash,
                FirstName = "Franz",
                LastName = "Supergau",
                CreateObjectUser = uAdmin,
                UpdateObjectUser = uAdmin
            }).Entity;

            // Insert 3 Product Test data
            var managementProduct = dbContext.Products.Add(new Product
            {
                Name = "Product and user Management",
                ID = "management",
                RedirectUris = new List<Uri> {new("https://management.example.com/login")},
                Users = new HashSet<User> {uAdmin},
                ClientID = "management-client-id",
                CreateObjectUser = uAdmin,
                UpdateObjectUser = uAdmin
            }).Entity;

            var testProduct = dbContext.Products.Add(new Product
            {
                Name = "testProduct",
                ID = "product-test-id",
                RedirectUris = new List<Uri> {new("https://example.com/login")},
                Users = new HashSet<User> {uAdmin, uSusi},
                ClientID = "test-product-client-id",
                CreateObjectUser = uAdmin,
                UpdateObjectUser = uAdmin
            }).Entity;
            
            var testProduct2 = dbContext.Products.Add(new Product
            {
                Name = "testProduct2",
                ID = "product-test-2-id",
                RedirectUris = new List<Uri> {new("https://example2.com/login"), new Uri("http://example2.com/login")},
                Users = new HashSet<User> {uAdmin, uSusi},
                ClientID = "test-product-2-client-id",
                CreateObjectUser = uAdmin,
                UpdateObjectUser = uAdmin
            }).Entity;
            
            dbContext.SaveChanges();
        }
    }
}