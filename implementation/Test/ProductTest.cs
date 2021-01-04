using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AuthenticationService.Data;
using AuthenticationService.Data.Manager;
using AuthenticationService.Data.Model;
using AuthenticationService.Data.Repository;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;
using NUnit.Framework;

namespace Test
{
    public class ProductTest
    {
        private ProductManager _productManager;
        private ZaaDbContext _zaaDbContext;

        [SetUp]
        public void Setup()
        {
            // initialize test db context and repository 
            var options = new DbContextOptionsBuilder<ZaaDbContext>()
                .UseInMemoryDatabase(databaseName: "ZAA_TESTDB")
                .Options;
            
            var mockProductManagerLogger = new Mock<ILogger<ProductManager>>();
            _zaaDbContext = new ZaaDbContext(options);
            var productRepository = new ProductRepository(_zaaDbContext);
            _productManager = new ProductManager(productRepository, mockProductManagerLogger.Object);
            
            // Insert 2 user with password: Passwd1!
            var uSusi = _zaaDbContext.Users.Add(new User()
            {
                UserName =  "susi",
                NormalizedUserName = "SUSI",
                Email = "susi@example.com",
                PasswordHash = "AQAAAAEAACcQAAAAEDNz3AvRCsDjgzrMoub805HoYicuNJM788Qdiv5u7FgdTiztfbyJTnc4LbeF6QLKLA==",
            }).Entity;

            var uAdmin = _zaaDbContext.Users.Add(new User()
            {
                UserName = "admin",
                NormalizedEmail = "ADMIN",
                Email = "susi@example.com",
                PasswordHash = "AQAAAAEAACcQAAAAEDNz3AvRCsDjgzrMoub805HoYicuNJM788Qdiv5u7FgdTiztfbyJTnc4LbeF6QLKLA==",
            }).Entity;
            var adminRole = _zaaDbContext.Roles.Add(new UserRole
            {
                Name = UserRole.Admin, 
                NormalizedName = UserRole.Admin.ToUpper()
            }).Entity;

            _zaaDbContext.UserRoles.Add(new IdentityUserRole<string>
            {
                RoleId = adminRole.Id,
                UserId = uAdmin.Id
            });

            // Insert 2 Product Test data
            var managementProduct = _zaaDbContext.Products.Add(new Product
            {
                Name = "management",
                Id = "management",
                RedirectUris = new List<Uri> {new("https://management.example.com/login")},
                Users = {uAdmin}
            }).Entity;
            
            var testProduct = _zaaDbContext.Products.Add(new Product
            {
                Name = "testProduct",
                Id = "product-test-id",
                RedirectUris = new List<Uri> {new("https://example.com/login")},
                Users = {uAdmin, uSusi}
            }).Entity;
            
            _zaaDbContext.SaveChanges();
        }

        [TearDown]
        public async Task TearDown()
        {
            // delete database after running each test method
            await _zaaDbContext.Database.EnsureDeletedAsync();
            await _zaaDbContext.DisposeAsync();
        }

        [Test]
        public async Task InitialisationTest()
        {
            var products = await _productManager.All();
            Assert.AreEqual(2, products.Count, "There should just be 1 product stored.");
            
            //check values of 'management' product
            var managementProduct = await _productManager.Load("management");
            Assert.NotNull(managementProduct, "Loaded Product with id 'management' should not be null");
            StringAssert.AreEqualIgnoringCase("management", managementProduct.Id);
            StringAssert.AreEqualIgnoringCase("management", managementProduct.Name, "The name of the product with id 'management' should be 'management'");
            Assert.AreEqual(1, managementProduct.RedirectUris.Count, "Product with id 'management' should just have 1 redirect url");
            Assert.Contains(new Uri("https://management.example.com/login"), managementProduct.RedirectUris, "The product with id 'management' should contain the 'https://management.example.com/login' URI");
            Assert.AreEqual(1, managementProduct.Users.Count, "Product with id 'management' should just have 1 user");
            Assert.Contains(new User(){UserName = "admin"}, managementProduct.Users.ToList(), "The product with id 'management' should contain the user with username 'admin'");
            
            //check values of 'management' product
            var testProduct = await _productManager.Load("product-test-id");
            Assert.NotNull(testProduct, "Loaded Product with id 'product-test-id' should not be null");
            StringAssert.AreEqualIgnoringCase("product-test-id", testProduct.Id);
            StringAssert.AreEqualIgnoringCase("testProduct", testProduct.Name, "The name of the product with id 'product-test-id' should be 'management'");
            Assert.AreEqual(1, testProduct.RedirectUris.Count, "Product with id 'product-test-id' should just have 2 redirect url");
            Assert.Contains(new Uri("https://example.com/login"), testProduct.RedirectUris, "The product with id 'product-test-id' should contain the 'https://example.com/login' URI");
            Assert.AreEqual(2, testProduct.Users.Count, "Product with id 'product-test-id' should just have 2 users");
            Assert.Contains(new User(){UserName = "admin"}, testProduct.Users.ToList(), "The product with id 'product-test-id' should contain the user with username 'admin'");
            Assert.Contains(new User(){UserName = "susi"}, testProduct.Users.ToList(), "The product with id 'product-test-id' should contain the user with username 'susi'");
        }

        [Test]
        public async Task AddProductTest()
        {
            var rawProduct = new Product()
            {
                Id = "product-test-2",
                Name = "Product 2",
                RedirectUris = new List<Uri> {new("https://2.example.com/login")},
                Users = {new User() {UserName = "susi"}}
            };

            var storedProduct = await _productManager.Save(rawProduct);
            Assert.NotNull(storedProduct, "The new stored product with id 'product-test-2' should not be null");
            StringAssert.AreEqualIgnoringCase("product-test-2", storedProduct.Id, "The id of the new created product should be 'product-test-2'");
            StringAssert.AreEqualIgnoringCase("Product 2", storedProduct.Name, "The name of the new created Product with the id 'product-test-2' should be 'Product 2'");
            Assert.AreEqual(1, storedProduct.RedirectUris.Count, "The new created product with id 'product-test-2' should have 1 redirect uri");
            Assert.Contains(new Uri("https://2.example.com/login"), storedProduct.RedirectUris, "The new created product with id 'product-test-2' should contain the uri 'https://2.example.com/login'");
            Assert.AreEqual(1, storedProduct.Users.Count, "The new created product with id 'product-test-2' should be assigned to one user");
            Assert.Contains(new User(){UserName = "susi"}, storedProduct.Users.ToList(), "The new created product with id 'product-test-2' should be assigned to the user with username 'susi'");
        }
    }
}