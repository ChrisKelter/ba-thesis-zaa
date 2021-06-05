using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using Management.Data;
using Management.Data.Model;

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
            var managementProduct = dbContext.Add(new Product
            {
                DisplayName = "Product and user Management",
                Id = "management",
                RedirectUriStrings = ImmutableList.Create("https://management.example.com/login"),
                Users = new HashSet<User> {uAdmin},
                ClientId = "management-client-id",
                CreateObjectUser = uAdmin,
                UpdateObjectUser = uAdmin
            }).Entity;

            var testProduct = dbContext.Add(new Product
            {
                DisplayName = "testProduct",
                Id = "product-test-id",
                RedirectUriStrings = ImmutableList.Create("https://example.com/login"),
                Users = new HashSet<User> {uAdmin, uSusi},
                ClientId = "test-product-client-id",
                CreateObjectUser = uAdmin,
                UpdateObjectUser = uAdmin
            }).Entity;
            
            var testProduct2 = dbContext.Add(new Product
            {
                DisplayName = "testProduct2",
                Id = "product-test-2-id",
                RedirectUriStrings = ImmutableList.Create("https://example2.com/login","http://example2.com/login"),
                Users = new HashSet<User> {uAdmin, uSusi},
                ClientId = "test-product-2-client-id",
                CreateObjectUser = uAdmin,
                UpdateObjectUser = uAdmin
            }).Entity;
            
            dbContext.SaveChanges();
        }
        
        public static void InitializeDbForSelenium(ZaaDbContext dbContext)
        {
            // Insert 3 user with password: Passwd1!
            const string passwordHash = "AQAAAAEAACcQAAAAEDNz3AvRCsDjgzrMoub805HoYicuNJM788Qdiv5u7FgdTiztfbyJTnc4LbeF6QLKLA==";
            var uAdmin = dbContext.Users.Add(new User
            {
                Id = Guid.NewGuid().ToString(),
                UserName = "admin",
                NormalizedUserName = "ADMIN",
                Email = "admin@example.com",
                PasswordHash = passwordHash,
                FirstName = "Admin",
                LastName = "Istrator",
                WindowsIdentity = $"{Environment.GetEnvironmentVariable("UserDomain")}\\{Environment.GetEnvironmentVariable("UserName")}"
            }).Entity;
            
            
            var uSusi = dbContext.Users.Add(new User
            {
                Id = Guid.NewGuid().ToString(),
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
                Id  = Guid.NewGuid().ToString(),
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
            var managementProduct = dbContext.Add(new Product
            {
                DisplayName = "Product and user Management",
                Id = Guid.NewGuid().ToString(),
                RedirectUriStrings = ImmutableList.Create("https://localhost:44346/login"),
                Users = new HashSet<User> {uAdmin, uSusi},
                ClientId = "management",
                CreateObjectUser = uAdmin,
                UpdateObjectUser = uAdmin
            }).Entity;

            var testProduct = dbContext.Add(new Product
            {
                DisplayName = "testProduct",
                Id = Guid.NewGuid().ToString(),
                RedirectUriStrings = ImmutableList.Create("https://example.com/login"),
                Users = new HashSet<User> {uAdmin, uSusi},
                ClientId = "test-product-client-id",
                CreateObjectUser = uAdmin,
                UpdateObjectUser = uAdmin
            }).Entity;
            
            var testProduct2 = dbContext.Add(new Product
            {
                DisplayName = "testProduct2",
                Id = Guid.NewGuid().ToString(),
                RedirectUriStrings = ImmutableList.Create("https://example2.com/login","https://example2.com/login2"),
                Users = new HashSet<User> {uAdmin, uSusi},
                ClientId = "test-product-2-client-id",
                CreateObjectUser = uAdmin,
                UpdateObjectUser = uAdmin
            }).Entity;
            
            dbContext.SaveChanges();
        }
        
        public static void InitializeDbForAppium(ZaaDbContext dbContext)
        {
            // Insert 3 user with password: Passwd1!
            const string passwordHash = "AQAAAAEAACcQAAAAEDNz3AvRCsDjgzrMoub805HoYicuNJM788Qdiv5u7FgdTiztfbyJTnc4LbeF6QLKLA==";
            var uAdmin = dbContext.Users.Add(new User
            {
                Id = Guid.NewGuid().ToString(),
                UserName = "admin",
                NormalizedUserName = "ADMIN",
                Email = "admin@example.com",
                PasswordHash = passwordHash,
                FirstName = "Admin",
                LastName = "Istrator",
                WindowsIdentity = $"{Environment.GetEnvironmentVariable("UserDomain")}\\{Environment.GetEnvironmentVariable("UserName")}"
            }).Entity;
            
            
            var uSusi = dbContext.Users.Add(new User
            {
                Id = Guid.NewGuid().ToString(),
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
                Id  = Guid.NewGuid().ToString(),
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
            var managementProduct = dbContext.Add(new Product
            {
                DisplayName = "Product and user Management",
                Id = Guid.NewGuid().ToString(),
                RedirectUriStrings = ImmutableList.Create("https://localhost:44346/login"),
                Users = new HashSet<User> {uAdmin, uSusi},
                ClientId = "management",
                CreateObjectUser = uAdmin,
                UpdateObjectUser = uAdmin
            }).Entity;

            var testProduct = dbContext.Add(new Product
            {
                DisplayName = "testProduct",
                Id = Guid.NewGuid().ToString(),
                RedirectUriStrings = ImmutableList.Create("https://example.com/login"),
                Users = new HashSet<User> {uAdmin, uSusi},
                ClientId = "test-product-client-id",
                CreateObjectUser = uAdmin,
                UpdateObjectUser = uAdmin
            }).Entity;
            
            var testProduct2 = dbContext.Add(new Product
            {
                DisplayName = "testProduct2",
                Id = Guid.NewGuid().ToString(),
                RedirectUriStrings = ImmutableList.Create("https://example2.com/login","https://example2.com/login2"),
                Users = new HashSet<User> {uAdmin, uSusi},
                ClientId = "test-product-2-client-id",
                CreateObjectUser = uAdmin,
                UpdateObjectUser = uAdmin
            }).Entity;
            
            var nativeProduct = dbContext.Add(new Product
            {
                DisplayName = "Example Native Client",
                Id = Guid.NewGuid().ToString(),
                RedirectUriStrings = ImmutableList.Create("native.app://login"),
                Users = new HashSet<User> {uAdmin, uSusi},
                ClientId = "native",
                CreateObjectUser = uAdmin,
                UpdateObjectUser = uAdmin
            }).Entity;

            dbContext.SaveChanges();
        }
    }
}