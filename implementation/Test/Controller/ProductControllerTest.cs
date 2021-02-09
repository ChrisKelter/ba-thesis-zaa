using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using Management;
using Management.Controllers.DTO;
using Management.Data.Manager;
using Management.Data.Model;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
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
            Assert.AreEqual(dbProduct.ID, product.ID, "The id of the requested product and the directly loaded product should be equal");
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

        [Test]
        public async Task addUserToProduct()
        {
            var factory = CustomWebApplicationFactory<Startup>.CreateFactoryWithAdmin();
            var scope = factory.Services.CreateScope();
            var client = factory.CreateClientWithTestAuth();
            IProductManager productManager = scope.ServiceProvider.GetRequiredService<IProductManager>();
            UserManager<User> userManager = scope.ServiceProvider.GetRequiredService<UserManager<User>>();
            var productId = "product-test-id";
            Product loaded = (await productManager.Load(productId))!;
            User? userToAdd = await userManager.FindByNameAsync("franz");
            Assert.NotNull(userToAdd, "The user 'franz' should not be null");
            Assert.NotNull(loaded, $"The loaded product with id {productId} should not be null");
            Assert.AreEqual("testProduct", loaded.Name, $"The name of the loaded product is wrong");
            loaded.Users.Add(userToAdd);

            var productJson = new StringContent(
                JsonConvert.SerializeObject(loaded),
                Encoding.UTF8,
                "application/json");

            var response = await client.PutAsync($"/api/product/{productId}", productJson);
            var responseString = await response.Content.ReadAsStringAsync();
            var product = JsonConvert.DeserializeObject<Product>(responseString);
            
            Assert.NotNull(responseString, "The result of the request should not be null");
            Assert.IsNotEmpty(responseString, "The result of the request should not be empty");
            Assert.NotNull(product, "The converted product should not be null");
            Assert.AreEqual(loaded.Name, product.Name, "The name should be the updated name");
            Assert.AreEqual(3, product.Users.Count, $"The product {productId} should be assigned to 3 users");
            Assert.AreEqual(1, product.RedirectUris.Count, $"The product {productId} should have 1 redirect uri");
            CollectionAssert.Contains(product.Users, userToAdd, $"The user {userToAdd.UserName} should be in the set");
            CollectionAssert.AreEquivalent(loaded.Users, product.Users, $"The users of the product {productId} form the database should be equal to the product from the request result");
            CollectionAssert.AreEquivalent(loaded.RedirectUris, product.RedirectUris, $"The redirect uris of the product {productId} from the database should be equal to the product from the request result");
        }

        [Test]
        public async Task removeUserFromProduct()
        {
            var factory = CustomWebApplicationFactory<Startup>.CreateFactoryWithAdmin();
            var scope = factory.Services.CreateScope();
            var client = factory.CreateClientWithTestAuth();
            IProductManager productManager = scope.ServiceProvider.GetRequiredService<IProductManager>();
            UserManager<User> userManager = scope.ServiceProvider.GetRequiredService<UserManager<User>>();
            var productId = "product-test-id";
            Product loaded = (await productManager.Load(productId))!;
            User? usertoRemove = await userManager.FindByNameAsync("susi");
            Assert.NotNull(usertoRemove, "The user 'susi' should not be null");
            Assert.NotNull(loaded, $"The loaded product with id {productId} should not be null");
            Assert.AreEqual("testProduct", loaded.Name, $"The name of the loaded product is wrong");
            loaded.Users.Remove(usertoRemove);

            var productJson = new StringContent(
                JsonConvert.SerializeObject(loaded),
                Encoding.UTF8,
                "application/json");

            var response = await client.PutAsync($"/api/product/{productId}", productJson);
            var responseString = await response.Content.ReadAsStringAsync();
            var product = JsonConvert.DeserializeObject<Product>(responseString);
            
            Assert.NotNull(responseString, "The result of the request should not be null");
            Assert.IsNotEmpty(responseString, "The result of the request should not be empty");
            Assert.NotNull(product, "The converted product should not be null");
            Assert.AreEqual(loaded.Name, product.Name, "The name should be the updated name");
            Assert.AreEqual(1, product.Users.Count, $"The product {productId} should be assigned to 1 users");
            Assert.AreEqual(1, product.RedirectUris.Count, $"The product {productId} should have 1 redirect uri");
            CollectionAssert.DoesNotContain(product.Users, usertoRemove, "The user 'susi' should be in the set");
            CollectionAssert.AreEquivalent(loaded.Users, product.Users, $"The users of the product {productId} before the request should be equal to the product from the request result");
            CollectionAssert.AreEquivalent(loaded.RedirectUris, product.RedirectUris, $"The redirect uris of the product {productId} before the request should be equal to the product from the request result");
        }
        
        [Test]
        public async Task addRedirectUriToProduct()
        {
            var factory = CustomWebApplicationFactory<Startup>.CreateFactoryWithAdmin();
            var scope = factory.Services.CreateScope();
            var client = factory.CreateClientWithTestAuth();
            IProductManager productManager = scope.ServiceProvider.GetRequiredService<IProductManager>();
            var productId = "product-test-id";
            var uriToAdd = new Uri("http://example.com/login");
            Product loaded = (await productManager.Load(productId))!;
            Assert.NotNull(loaded, $"The loaded product with id {productId} should not be null");
            Assert.AreEqual("testProduct", loaded.Name, $"The name of the loaded product is wrong");
            loaded.RedirectUris.Add(uriToAdd);

            var productJson = new StringContent(
                JsonConvert.SerializeObject(new ProductDTO(loaded)),
                Encoding.UTF8,
                "application/json");

            var response = await client.PutAsync($"/api/product/{productId}", productJson);
            var responseString = await response.Content.ReadAsStringAsync();
            var product = JsonConvert.DeserializeObject<Product>(responseString);
            
            Assert.NotNull(responseString, "The result of the request should not be null");
            Assert.IsNotEmpty(responseString, "The result of the request should not be empty");
            Assert.NotNull(product, "The converted product should not be null");
            Assert.AreEqual(loaded.Name, product.Name, "The name should be the updated name");
            Assert.AreEqual(2, product.Users.Count, $"The product {productId} should be assigned to 2 users");
            Assert.AreEqual(2, product.RedirectUris.Count, $"The product {productId} should have 2 redirect uri");
            CollectionAssert.Contains(product.RedirectUris, uriToAdd, $"The new uri {uriToAdd} should be in the set");
            CollectionAssert.AreEquivalent(loaded.Users, product.Users, $"The users of the product {productId} form the database should be equal to the product from the request result");
            CollectionAssert.AreEquivalent(loaded.RedirectUris, product.RedirectUris, $"The redirect uris of the product {productId} from the database should be equal to the product from the request result");
        }

        [Test]
        public async Task removeRedirectUriFromProduct()
        {
            var factory = CustomWebApplicationFactory<Startup>.CreateFactoryWithAdmin();
            var scope = factory.Services.CreateScope();
            var client = factory.CreateClientWithTestAuth();
            IProductManager productManager = scope.ServiceProvider.GetRequiredService<IProductManager>();
            var productId = "product-test-id";
            var uriToRemove = new Uri("https://example.com/login");
            Product loaded = (await productManager.Load(productId))!;
            Assert.NotNull(loaded, $"The loaded product with id {productId} should not be null");
            Assert.AreEqual("testProduct", loaded.Name, $"The name of the loaded product is wrong");
            loaded.RedirectUris.Remove(uriToRemove);

            var productJson = new StringContent(
                JsonConvert.SerializeObject(loaded),
                Encoding.UTF8,
                "application/json");

            var response = await client.PutAsync($"/api/product/{productId}", productJson);
            var responseString = await response.Content.ReadAsStringAsync();
            var product = JsonConvert.DeserializeObject<Product>(responseString);
            
            Assert.NotNull(responseString, "The result of the request should not be null");
            Assert.IsNotEmpty(responseString, "The result of the request should not be empty");
            Assert.NotNull(product, "The converted product should not be null");
            Assert.AreEqual(loaded.Name, product.Name, "The name should be the updated name");
            Assert.AreEqual(2, product.Users.Count, $"The product {productId} should be assigned to 2 users");
            Assert.AreEqual(0, product.RedirectUris.Count, $"The product {productId} should have 0 redirect uri");
            CollectionAssert.DoesNotContain(product.RedirectUris, uriToRemove, $"The new uri {uriToRemove} should be in the set");
            CollectionAssert.AreEquivalent(loaded.Users, product.Users, $"The users of the product {productId} form the database should be equal to the product from the request result");
            CollectionAssert.AreEquivalent(loaded.RedirectUris, product.RedirectUris, $"The redirect uris of the product {productId} from the database should be equal to the product from the request result");
        }

        [Test]
        public async Task CreateProduct()
        {
            var factory = CustomWebApplicationFactory<Startup>.CreateFactoryWithAdmin();
            var client = factory.CreateClientWithTestAuth();
            List<Uri> redirectUris = new List<Uri>()
            {
                new("http://new.example.com/login"), 
                new("https://new.example.com/login")
            };
            Product product = new()
            {
                Name = "New product name",
                RedirectUris = redirectUris
            };
            
            
            var productJson = new StringContent(
                JsonConvert.SerializeObject(new ProductDTO(product)),
                Encoding.UTF8,
                "application/json");
            
            var response = await client.PostAsync($"/api/product", productJson);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            var responseString = await response.Content.ReadAsStringAsync();
            Assert.IsFalse(String.IsNullOrEmpty(responseString));
            var productResponse = JsonConvert.DeserializeObject<Product>(responseString);
            Assert.NotNull(productResponse);
            Assert.IsFalse(String.IsNullOrEmpty(productResponse.ID));
            Assert.IsFalse(String.IsNullOrEmpty(productResponse.ClientID));
            Assert.AreEqual(product.Name, productResponse.Name);
            Assert.AreEqual(0, productResponse.Users.Count);
            Assert.AreEqual(2, productResponse.RedirectUris.Count);
            CollectionAssert.AreEquivalent(product.Users, productResponse.Users);
            CollectionAssert.AreEquivalent(product.RedirectUris, productResponse.RedirectUris);
        }
        
        [Test]
        public async Task CreateProductWithEmptyName()
        {
            var factory = CustomWebApplicationFactory<Startup>.CreateFactoryWithAdmin();
            var client = factory.CreateClientWithTestAuth();
            List<Uri> redirectUris = new List<Uri>()
            {
                new Uri("http://new.example.com/login"), 
                new Uri("https://new.example.com/login")
            };
            Product product = new Product()
            {
                RedirectUris = redirectUris
            };
            
            
            var productJson = new StringContent(
                JsonConvert.SerializeObject(product),
                Encoding.UTF8,
                "application/json");
            
            var response = await client.PostAsync($"/api/product", productJson);
            Assert.AreEqual(HttpStatusCode.BadRequest, response.StatusCode);

            product = new Product()
            {
                Name = " ",
                RedirectUris = new List<Uri>()
            };
            productJson = new StringContent(
                JsonConvert.SerializeObject(product),
                Encoding.UTF8,
                "application/json");
            
            response = await client.PostAsync("/api/product", productJson);
            Assert.AreEqual(HttpStatusCode.BadRequest, response.StatusCode);
            
            product = new Product()
            {
                Name = "",
                RedirectUris = new List<Uri>()
            };
            productJson = new StringContent(
                JsonConvert.SerializeObject(product),
                Encoding.UTF8,
                "application/json");
            
            response = await client.PostAsync($"/api/product", productJson);
            Assert.AreEqual(HttpStatusCode.BadRequest, response.StatusCode);
        }

        [Test]
        public async Task RemoveProduct()
        {
            var factory = CustomWebApplicationFactory<Startup>.CreateFactoryWithAdmin();
            var client = factory.CreateClientWithTestAuth();
            
            string productId = "product-test-id";
            var response = await client.DeleteAsync($"/api/product/{productId}");
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
        }

        [Test]
        public async Task RemoveNotExistingProduct()
        {
            var factory = CustomWebApplicationFactory<Startup>.CreateFactoryWithAdmin();
            var client = factory.CreateClientWithTestAuth();
            
            string productId = "product-test-id2";
            var response = await client.DeleteAsync($"/api/product/{productId}");
            Assert.AreEqual(HttpStatusCode.NotFound, response.StatusCode);
        }

        [Test]
        public async Task GetProductPaged()
        {
            var factory = CustomWebApplicationFactory<Startup>.CreateFactoryWithAdmin();
            var client = factory.CreateClientWithTestAuth();
            var query = HttpUtility.ParseQueryString(string.Empty);
            query["PageSize"] = "1";
            query["PageNumber"] = "1";
            var response = await client.GetAsync("/api/product/paged?" + query);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            var responseString = await response.Content.ReadAsStringAsync();
            Assert.NotNull(responseString);
            var productsResponse = JsonConvert.DeserializeObject<List<Product>>(responseString);
            Assert.NotNull(productsResponse);
            CollectionAssert.IsNotEmpty(productsResponse);
            Assert.AreEqual(1, productsResponse.Count);
            var product = productsResponse.First();
            StringAssert.AreEqualIgnoringCase("management", product.ID);
        }
        
        [Test]
        public async Task GetProductPagedDesc()
        {
            var factory = CustomWebApplicationFactory<Startup>.CreateFactoryWithAdmin();
            var client = factory.CreateClientWithTestAuth();
            var query = HttpUtility.ParseQueryString(string.Empty);
            query["PageSize"] = "1";
            query["PageNumber"] = "1";
            query["SortOrder"] = "desc";
            var response = await client.GetAsync("/api/product/paged?" + query);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            var responseString = await response.Content.ReadAsStringAsync();
            Assert.NotNull(responseString);
            var productsResponse = JsonConvert.DeserializeObject<List<Product>>(responseString);
            Assert.NotNull(productsResponse);
            CollectionAssert.IsNotEmpty(productsResponse);
            Assert.AreEqual(1, productsResponse.Count);
            var product = productsResponse.First();
            StringAssert.AreEqualIgnoringCase("product-test-id", product.ID);
        }

        [Test]
        public async Task GetProductPagedFiltered()
        {
            var factory = CustomWebApplicationFactory<Startup>.CreateFactoryWithAdmin();
            var client = factory.CreateClientWithTestAuth();
            var query = HttpUtility.ParseQueryString(string.Empty);
            query["PageSize"] = "2";
            query["Filter"] = "man";
            var response = await client.GetAsync("/api/product/paged?" + query);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            var responseString = await response.Content.ReadAsStringAsync();
            Assert.NotNull(responseString);
            var productsResponse = JsonConvert.DeserializeObject<List<Product>>(responseString);
            Assert.NotNull(productsResponse);
            CollectionAssert.IsNotEmpty(productsResponse);
            Assert.AreEqual(1, productsResponse.Count);
            var product = productsResponse.First();
            StringAssert.AreEqualIgnoringCase("management", product.ID);
        }
    }
}