using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;
using Management;
using Management.Data.Manager;
using Management.Data.Model;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Newtonsoft.Json;
using NUnit.Framework;

namespace Test.Controller
{
    public class ProductControllerTest
    {

        [Test]
        public async Task TestAdminOk()
        {
            var factory = CustomWebApplicationFactory<Startup>.CreateFactoryWithAdmin();
            var client = factory.CreateClientWithTestAuth();
            var response = await client.GetAsync("/api/product");
            
            // Assert
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
        }
        
        [Test]
        public async Task TestUserForbidden()
        {
            var factory = CustomWebApplicationFactory<Startup>.CreateFactoryWithUser();
            var client = factory.CreateClientWithTestAuth();
            var response = await client.GetAsync("/api/product");
            
            // Assert
            Assert.AreEqual(HttpStatusCode.Forbidden, response.StatusCode);
        }
        
        [Test]
        public async Task TestWithoutAuth()
        {
            var factory = new CustomWebApplicationFactory<Startup>();
            var client = factory.CreateClient();
            var response = await client.GetAsync("/api/product");
            
            // Assert
            Assert.AreEqual(HttpStatusCode.Unauthorized, response.StatusCode);
        }
        
        // REAL TESTS
        [Test]
        public async Task GetProductById()
        {
            var factory = CustomWebApplicationFactory<Startup>.CreateFactoryWithAdmin();
            var scope = factory.Services.CreateScope();
            var client = factory.CreateClientWithTestAuth();
            IProductManager productManager = scope.ServiceProvider.GetRequiredService<IProductManager>();
            var productId = "product-test-id";
            
            var dbProduct = (await productManager.Load(productId))!;
            Assert.NotNull(dbProduct, $"The loaded product with id '{productId}' should not be null");
            
            var response = await client.GetAsync($"/api/product/{productId}");
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            
            var responseString = await response.Content.ReadAsStringAsync();
            var product = JsonConvert.DeserializeObject<Product>(responseString);
            Assert.NotNull(responseString, "The result of the request should not be null");
            Assert.IsNotEmpty(responseString, "The result of the request should not be empty");
            Assert.NotNull(product, "The converted product should not be null");
            Assert.AreEqual(dbProduct.Id, product.Id, "The id of the requested product and the directly loaded product should be equal");
            Assert.AreEqual(dbProduct.Name, product.Name, "The name of the requested product and the directly loaded product should be equal");
            CollectionAssert.AreEquivalent(dbProduct.Users, product.Users, "The users of the requested product and the directly loaded product should be equal");
            CollectionAssert.AreEquivalent(dbProduct.RedirectUris, product.RedirectUris, "The RedirectUris of the requested product and the directly loaded product should be equal");
        }

        [Test]
        public async Task GetNotExistingProductById()
        {
            var factory = CustomWebApplicationFactory<Startup>.CreateFactoryWithAdmin();
            var scope = factory.Services.CreateScope();
            var client = factory.CreateClientWithTestAuth();
            IProductManager productManager = scope.ServiceProvider.GetRequiredService<IProductManager>();
            var productId = "product-dd2-id";

            var dbProduct = (await productManager.Load(productId))!;
            Assert.IsNull(dbProduct, $"The loaded product with id '{productId}' should be null");

            var response = await client.GetAsync($"/api/product/{productId}");
            Assert.AreEqual(HttpStatusCode.NotFound, response.StatusCode);
        }

        [Test]
        public async Task UpdateProductName()
        {
            var factory = CustomWebApplicationFactory<Startup>.CreateFactoryWithAdmin();
            var scope = factory.Services.CreateScope();
            var client = factory.CreateClientWithTestAuth();
            IProductManager productManager = scope.ServiceProvider.GetRequiredService<IProductManager>();
            var productId = "product-test-id";
            Product loaded = (await productManager.Load(productId))!;
            Assert.NotNull(loaded, $"The loaded product with id {productId} should not be null");
            Assert.AreEqual("testProduct", loaded.Name, $"The name of the loaded product is wrong");
            loaded.Name = "New Testname";
            var tmp = JsonConvert.SerializeObject(loaded);
            
            var productJson = new StringContent(
                tmp,
                Encoding.UTF8,
                "application/json");

            var response = await client.PutAsync($"/api/product/{productId}", productJson);
            var responseString = await response.Content.ReadAsStringAsync();
            var product = JsonConvert.DeserializeObject<Product>(responseString);
            
            Product loadedAfterRequest = (await productManager.Load(productId))!;
            Assert.NotNull(responseString, "The result of the request should not be null");
            Assert.IsNotEmpty(responseString, "The result of the request should not be empty");
            Assert.NotNull(product, "The converted product should not be null");
            Assert.AreEqual("New Testname", product.Name, "The name should be the updated name");
            Assert.AreEqual(2, product.Users.Count, $"The product {productId} should be assigned to 2 users");
            Assert.AreEqual(1, product.RedirectUris.Count, $"The product {productId} should have 1 redirect uri");
            CollectionAssert.AreEquivalent(loadedAfterRequest.Users, product.Users, $"The users of the product {productId} should not be changed");
            CollectionAssert.AreEquivalent(loadedAfterRequest.RedirectUris, product.RedirectUris, $"The redirect uris of hte product {productId} should not be changed");
        }
    }
}