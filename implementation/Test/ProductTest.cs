using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Management;
using Management.Data.Manager;
using Management.Data.Model;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using NUnit.Framework;

namespace Test
{
    public class ProductTest
    {
        private WebApplicationFactory<Startup>? _factory;
        private IProductManager _productManager = null!;
        private UserManager<User> _userManager = null!;


        [SetUp]
        public void SetupTest()
        {
            _factory = new CustomWebApplicationFactory<Startup>();
            var scope = _factory.Services.CreateScope();

            _productManager = scope.ServiceProvider.GetRequiredService<IProductManager>();
            _userManager = scope.ServiceProvider.GetRequiredService<UserManager<User>>();
        }

        [TearDown]
        public void TearDownTest()
        {
            _factory?.Dispose();
            _factory = null;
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
            StringAssert.AreEqualIgnoringCase("management", managementProduct.Name,
                "The name of the product with id 'management' should be 'management'");
            Assert.AreEqual(1, managementProduct.RedirectUris.Count,
                "Product with id 'management' should just have 1 redirect url");
            Assert.Contains(new Uri("https://management.example.com/login"), managementProduct.RedirectUris,
                "The product with id 'management' should contain the 'https://management.example.com/login' URI");
            Assert.AreEqual(1, managementProduct.Users.Count, "Product with id 'management' should just have 1 user");
            Assert.Contains(new User {UserName = "admin"}, managementProduct.Users.ToList(),
                "The product with id 'management' should contain the user with username 'admin'");

            //check values of 'management' product
            var testProduct = await _productManager.Load("product-test-id");
            Assert.NotNull(testProduct, "Loaded Product with id 'product-test-id' should not be null");
            StringAssert.AreEqualIgnoringCase("product-test-id", testProduct.Id);
            StringAssert.AreEqualIgnoringCase("testProduct", testProduct.Name,
                "The name of the product with id 'product-test-id' should be 'management'");
            Assert.AreEqual(1, testProduct.RedirectUris.Count,
                "Product with id 'product-test-id' should just have 2 redirect url");
            Assert.Contains(new Uri("https://example.com/login"), testProduct.RedirectUris,
                "The product with id 'product-test-id' should contain the 'https://example.com/login' URI");
            Assert.AreEqual(2, testProduct.Users.Count, "Product with id 'product-test-id' should just have 2 users");
            Assert.Contains(new User {UserName = "admin"}, testProduct.Users.ToList(),
                "The product with id 'product-test-id' should contain the user with username 'admin'");
            Assert.Contains(new User {UserName = "susi"}, testProduct.Users.ToList(),
                "The product with id 'product-test-id' should contain the user with username 'susi'");
        }

        [Test]
        public async Task AddProductTest()
        {
            var rawProduct = new Product
            {
                Id = "product-test-2",
                Name = "Product 2",
                RedirectUris = new List<Uri> {new("https://2.example.com/login")},
                Users = {new User {UserName = "susi"}}
            };

            var storedProduct = await _productManager.Save(rawProduct);
            Assert.NotNull(storedProduct, "The new stored product with id 'product-test-2' should not be null");
            StringAssert.AreEqualIgnoringCase("product-test-2", storedProduct.Id,
                "The id of the new created product should be 'product-test-2'");
            StringAssert.AreEqualIgnoringCase("Product 2", storedProduct.Name,
                "The name of the new created Product with the id 'product-test-2' should be 'Product 2'");
            Assert.AreEqual(1, storedProduct.RedirectUris.Count,
                "The new created product with id 'product-test-2' should have 1 redirect uri");
            Assert.Contains(new Uri("https://2.example.com/login"), storedProduct.RedirectUris,
                "The new created product with id 'product-test-2' should contain the uri 'https://2.example.com/login'");
            Assert.AreEqual(1, storedProduct.Users.Count,
                "The new created product with id 'product-test-2' should be assigned to one user");
            Assert.Contains(new User {UserName = "susi"}, storedProduct.Users.ToList(),
                "The new created product with id 'product-test-2' should be assigned to the user with username 'susi'");
        }

        [Test]
        public async Task UpdateProductTest()
        {
            var product = await _productManager.Load("product-test-id");
            Assert.NotNull(product, "The product with id 'product-test-id' to change should not be null!");
            product.Name = "Product 33";
            product.Users.Remove(new User {UserName = "susi"});
            product.RedirectUris.Add(new Uri("http://example.com/login"));
            
            var stored = await _productManager.Save(product);
            
            Assert.NotNull(product, "The updated product with id 'product-test-id' should not be null!");
            StringAssert.AreEqualIgnoringCase("Product 33", stored.Name,
                "The updated product with id 'product-test-id' should have the new name 'Product 33'");
            Assert.AreEqual(2, stored.RedirectUris.Count,
                "The updated product with id 'product-test-id' should now have 2 uris");
            Assert.Contains(new Uri("https://example.com/login"), stored.RedirectUris,
                "The updated product with id 'product-test-id' should have the old uri 'https://example.com/login'");
            Assert.Contains(new Uri("http://example.com/login"), stored.RedirectUris,
                "The updated product with id 'product-test-id' should have the new uri 'http://example.com/login'");
            Assert.AreEqual(1, stored.Users.Count,
                "The updated product with id 'product-test-id' should now have just 1 user");
            Assert.Contains(new User {UserName = "admin"}, stored.Users.ToList(),
                "The updated product with the id 'product-test-id' should contain the user with username 'admin'");
            CollectionAssert.DoesNotContain(stored.Users.ToList(), new User {UserName = "susi"},
                "The updated product with id 'product-test-id' should not be assigned to the user with username 'susi'");
        }

        [Test][Ignore("tracking is not setup correctly //TODO christopher")]
        public async Task AddNotExistingUserTest()
        {
            var product = await _productManager.Load("product-test-id");
            Assert.NotNull(product, "The product with id 'product-test-id' to change should not be null!");
            product.Users.Add(new User {UserName = "max"});
            Assert.ThrowsAsync<Exception>(async delegate { await _productManager.Save(product); });
            Product stored = await _productManager.Load("product-test-id");
            Assert.AreEqual(2, stored.Users.Count, "The updated product 'test-product-id' should have the old 2 users");
            CollectionAssert.DoesNotContain(stored.Users.ToList(), new User {UserName = "max"},
                "the updated test product 'test-product-id' should not have the not existing user 'max'");
        }

        private async Task StoreProductAsync(Product product)
        {
            try
            {
                var stored = await _productManager.Save(product);
            }

            catch (Exception ex)
            {
                throw ex.GetBaseException();
            }
        }
    }
}