using System;
using System.Collections.Generic;
using System.Collections.Immutable;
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
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Newtonsoft.Json;
using NUnit.Framework;
using Assert = NUnit.Framework.Assert;
using CollectionAssert = NUnit.Framework.CollectionAssert;
using StringAssert = NUnit.Framework.StringAssert;

namespace Test.Integration.Controller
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
            using var factory = CustomWebApplicationFactory<Startup>.CreateFactoryWithAdmin();
            using var scope = factory.Services.CreateScope();
            using var client = factory.CreateClientWithTestAuth();
            ProductManager productManager = scope.ServiceProvider.GetRequiredService<ProductManager>();
            var productId = "product-test-id";

            var dbProduct = (await productManager.Load(productId))!;
            Assert.NotNull(dbProduct, $"The loaded product with id '{productId}' should not be null");

            var response = await client.GetAsync($"/api/product/{productId}");
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);

            var responseString = await response.Content.ReadAsStringAsync();
            var product = JsonConvert.DeserializeObject<ProductDTO>(responseString);
            Assert.NotNull(responseString, "The result of the request should not be null");
            Assert.IsNotEmpty(responseString, "The result of the request should not be empty");
            Assert.NotNull(product, "The converted product should not be null");
            Assert.AreEqual(dbProduct.Id, product!.ID,
                "The id of the requested product and the directly loaded product should be equal");
            Assert.AreEqual(dbProduct.DisplayName, product.Name,
                "The name of the requested product and the directly loaded product should be equal");
            CollectionAssert.AreEquivalent(dbProduct.RedirectUriStrings.ToList(), product.RedirectUris,
                "The RedirectUris of the requested product and the directly loaded product should be equal");
        }

        [Test]
        public async Task GetNotExistingProductById()
        {
            using var factory = CustomWebApplicationFactory<Startup>.CreateFactoryWithAdmin();
            using var scope = factory.Services.CreateScope();
            using var client = factory.CreateClientWithTestAuth();
            ProductManager productManager = scope.ServiceProvider.GetRequiredService<ProductManager>();
            var productId = "product-dd2-id";

            var dbProduct = (await productManager.Load(productId))!;
            Assert.IsNull(dbProduct, $"The loaded product with id '{productId}' should be null");

            var response = await client.GetAsync($"/api/product/{productId}");
            Assert.AreEqual(HttpStatusCode.NotFound, response.StatusCode);
        }

        [Test]
        public async Task UpdateProductName()
        {
            using var factory = CustomWebApplicationFactory<Startup>.CreateFactoryWithAdmin();
            using var scope = factory.Services.CreateScope();
            using var client = factory.CreateClientWithTestAuth();
            ProductManager productManager = scope.ServiceProvider.GetRequiredService<ProductManager>();
            var productId = "product-test-id";
            Product loaded = (await productManager.Load(productId))!;
            Assert.NotNull(loaded, $"The loaded product with id {productId} should not be null");
            Assert.AreEqual("testProduct", loaded.DisplayName, $"The name of the loaded product is wrong");
            loaded.DisplayName = "New Testname";

            var productJson = new StringContent(
                JsonConvert.SerializeObject(new ProductDTO(loaded)),
                Encoding.UTF8,
                "application/json");

            var response = await client.PutAsync($"/api/product/{productId}", productJson);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            var responseString = await response.Content.ReadAsStringAsync();
            Assert.IsFalse(String.IsNullOrEmpty(responseString));
            var product = JsonConvert.DeserializeObject<ProductDTO>(responseString);
            Assert.NotNull(product);

            Product loadedAfterRequest = (await productManager.Load(productId))!;
            Assert.NotNull(responseString, "The result of the request should not be null");
            Assert.IsNotEmpty(responseString, "The result of the request should not be empty");
            Assert.NotNull(product, "The converted product should not be null");
            Assert.AreEqual("New Testname", product!.Name, "The name should be the updated name");
            Assert.AreEqual(1, product.RedirectUris.Count, $"The product {productId} should have 1 redirect uri");
            CollectionAssert.AreEquivalent(loadedAfterRequest.RedirectUriStrings, product.RedirectUris,
                $"The redirect uris of hte product {productId} should not be changed");
        }

        [Test]
        public async Task AddUserToProduct()
        {
            using var factory = CustomWebApplicationFactory<Startup>.CreateFactoryWithAdmin();
            using var scope = factory.Services.CreateScope();
            using var client = factory.CreateClientWithTestAuth();
            ProductManager productManager = scope.ServiceProvider.GetRequiredService<ProductManager>();
            UserManager<User> userManager = scope.ServiceProvider.GetRequiredService<UserManager<User>>();
            var productId = "product-test-id";

            Product loaded = (await productManager.Load(productId))!;
            User? userToAdd = await userManager.FindByNameAsync("franz");
            Assert.NotNull(userToAdd);
            Assert.NotNull(loaded);
            Assert.AreEqual("testProduct", loaded.DisplayName);

            loaded.Users.Add(userToAdd);
            var userIds = loaded.Users.Select(u => u.Id).ToList();

            var userIdsJson = new StringContent(
                JsonConvert.SerializeObject(userIds),
                Encoding.UTF8,
                "application/json");

            var response = await client.PutAsync($"/api/product/users/{productId}", userIdsJson);
            var responseString = await response.Content.ReadAsStringAsync();
            var product = JsonConvert.DeserializeObject<ProductDTO>(responseString);

            Assert.NotNull(responseString);
            Assert.IsNotEmpty(responseString);
            Assert.NotNull(product);
            Assert.AreEqual(loaded.DisplayName, product!.Name);

            await productManager.Reload(loaded);

            Assert.AreEqual(3, loaded.Users.Count);
            Assert.AreEqual(1, product.RedirectUris.Count);
            CollectionAssert.Contains(loaded.Users, userToAdd);
            CollectionAssert.AreEquivalent(loaded.RedirectUriStrings, product.RedirectUris);
        }

        [Test]
        public async Task RemoveUserFromProduct()
        {
            using var factory = CustomWebApplicationFactory<Startup>.CreateFactoryWithAdmin();
            using var scope = factory.Services.CreateScope();
            using var client = factory.CreateClientWithTestAuth();
            ProductManager productManager = scope.ServiceProvider.GetRequiredService<ProductManager>();
            UserManager<User> userManager = scope.ServiceProvider.GetRequiredService<UserManager<User>>();
            var productId = "product-test-id";
            Product loaded = (await productManager.Load(productId))!;
            User? usertoRemove = await userManager.FindByNameAsync("susi");
            Assert.NotNull(usertoRemove);
            Assert.NotNull(loaded);
            Assert.AreEqual("testProduct", loaded.DisplayName);
            loaded.Users.Remove(usertoRemove);
            var userIds = loaded.Users.Select(u => u.Id).ToList();

            var userIdsJson = new StringContent(
                JsonConvert.SerializeObject(userIds),
                Encoding.UTF8,
                "application/json");

            var response = await client.PutAsync($"/api/product/users/{productId}", userIdsJson);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            var responseString = await response.Content.ReadAsStringAsync();
            var product = JsonConvert.DeserializeObject<ProductDTO>(responseString);

            Assert.NotNull(responseString);
            Assert.IsNotEmpty(responseString);
            Assert.NotNull(product);

            await productManager.Reload(loaded);

            Assert.AreEqual(loaded.DisplayName, product!.Name);
            Assert.AreEqual(1, loaded.Users.Count);
            Assert.AreEqual(1, product.RedirectUris.Count);
            CollectionAssert.DoesNotContain(loaded.Users, usertoRemove);
            CollectionAssert.AreEquivalent(loaded.RedirectUriStrings, product.RedirectUris);
        }

        [Test]
        public async Task AddRedirectUriToProduct()
        {
            using var factory = CustomWebApplicationFactory<Startup>.CreateFactoryWithAdmin();
            using var scope = factory.Services.CreateScope();
            using var client = factory.CreateClientWithTestAuth();
            ProductManager productManager = scope.ServiceProvider.GetRequiredService<ProductManager>();
            var productId = "product-test-id";
            var uriToAdd = "https://example.com/login";
            Product loaded = (await productManager.Load(productId))!;
            Assert.NotNull(loaded, $"The loaded product with id {productId} should not be null");
            Assert.AreEqual("testProduct", loaded.DisplayName, $"The name of the loaded product is wrong");
            loaded.RedirectUriStrings = loaded.RedirectUriStrings.Add(uriToAdd);

            var productJson = new StringContent(
                JsonConvert.SerializeObject(new ProductDTO(loaded)),
                Encoding.UTF8,
                "application/json");

            var response = await client.PutAsync($"/api/product/{productId}", productJson);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            var responseString = await response.Content.ReadAsStringAsync();
            Assert.IsFalse(String.IsNullOrEmpty(responseString));
            var product = JsonConvert.DeserializeObject<ProductDTO>(responseString);
            Assert.NotNull(product);

            Assert.NotNull(responseString, "The result of the request should not be null");
            Assert.IsNotEmpty(responseString, "The result of the request should not be empty");
            Assert.NotNull(product, "The converted product should not be null");
            Assert.AreEqual(loaded.DisplayName, product!.Name, "The name should be the updated name");
            Assert.AreEqual(2, product.RedirectUris.Count, $"The product {productId} should have 2 redirect uri");
            CollectionAssert.Contains(product.RedirectUris, uriToAdd, $"The new uri {uriToAdd} should be in the set");
            CollectionAssert.AreEquivalent(loaded.RedirectUriStrings, product.RedirectUris,
                $"The redirect uris of the product {productId} from the database should be equal to the product from the request result");
        }
        
        [TestCase("")]
        [TestCase("http://new.example.com/redirect")]
        public async Task AddInvalidRedirectUriToProduct(string uriToAdd)
        {
            using var factory = CustomWebApplicationFactory<Startup>.CreateFactoryWithAdmin();
            using var scope = factory.Services.CreateScope();
            using var client = factory.CreateClientWithTestAuth();
            ProductManager productManager = scope.ServiceProvider.GetRequiredService<ProductManager>();
            var productId = "product-test-id";
            Product loaded = (await productManager.Load(productId))!;
            Assert.NotNull(loaded, $"The loaded product with id {productId} should not be null");
            Assert.AreEqual("testProduct", loaded.DisplayName, $"The name of the loaded product is wrong");
            loaded.RedirectUriStrings = loaded.RedirectUriStrings.Add(uriToAdd);

            var productJson = new StringContent(
                JsonConvert.SerializeObject(new ProductDTO(loaded)),
                Encoding.UTF8,
                "application/json");

            var response = await client.PutAsync($"/api/product/{productId}", productJson);
            Assert.AreEqual(HttpStatusCode.BadRequest, response.StatusCode);
        }
        
        [Test]
        public async Task RemoveRedirectUriFromProduct()
        {
            using var factory = CustomWebApplicationFactory<Startup>.CreateFactoryWithAdmin();
            using var scope = factory.Services.CreateScope();
            using var client = factory.CreateClientWithTestAuth();
            ProductManager productManager = scope.ServiceProvider.GetRequiredService<ProductManager>();
            var productId = "product-test-id";
            var uriToRemove = "https://example.com/login";
            Product loaded = (await productManager.Load(productId))!;
            Assert.NotNull(loaded, $"The loaded product with id {productId} should not be null");
            Assert.AreEqual("testProduct", loaded.DisplayName, $"The name of the loaded product is wrong");
            loaded.RedirectUriStrings = loaded.RedirectUriStrings.Remove(uriToRemove);

            var productJson = new StringContent(
                JsonConvert.SerializeObject(new ProductDTO(loaded)),
                Encoding.UTF8,
                "application/json");

            var response = await client.PutAsync($"/api/product/{productId}", productJson);
            var responseString = await response.Content.ReadAsStringAsync();
            var product = JsonConvert.DeserializeObject<ProductDTO>(responseString);

            Assert.NotNull(responseString, "The result of the request should not be null");
            Assert.IsNotEmpty(responseString, "The result of the request should not be empty");
            Assert.NotNull(product, "The converted product should not be null");
            Assert.AreEqual(loaded.DisplayName, product!.Name, "The name should be the updated name");
            Assert.AreEqual(0, product.RedirectUris.Count, $"The product {productId} should have 0 redirect uri");
            CollectionAssert.DoesNotContain(product.RedirectUris, uriToRemove,
                $"The new uri {uriToRemove} should be in the set");
            CollectionAssert.AreEquivalent(loaded.RedirectUriStrings, product.RedirectUris,
                $"The redirect uris of the product {productId} from the database should be equal to the product from the request result");
        }

        [Test]
        public async Task CreateProduct()
        {
            using var factory = CustomWebApplicationFactory<Startup>.CreateFactoryWithAdmin();
            using var client = factory.CreateClientWithTestAuth();
            var redirectUris = ImmutableList.Create<string>(
                "https://new.example.com/login",
                "https://new.example.com/login2"
            );
            Product product = new()
            {
                DisplayName = "New product name",
                RedirectUriStrings = redirectUris
            };


            var productJson = new StringContent(
                JsonConvert.SerializeObject(new ProductDTO(product)),
                Encoding.UTF8,
                "application/json");

            var response = await client.PostAsync($"/api/product", productJson);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            var responseString = await response.Content.ReadAsStringAsync();
            Assert.IsFalse(String.IsNullOrEmpty(responseString));
            var productResponse = JsonConvert.DeserializeObject<ProductDTO>(responseString);
            Assert.NotNull(productResponse);
            Assert.IsFalse(String.IsNullOrEmpty(productResponse!.ID));
            Assert.IsFalse(String.IsNullOrEmpty(productResponse.ClientID));
            Assert.AreEqual(product.DisplayName, productResponse.Name);
            // Assert.AreEqual(0, productResponse.Users.Count);
            // CollectionAssert.AreEquivalent(product.Users, productResponse.Users);
            Assert.AreEqual(2, productResponse.RedirectUris.Count);
            CollectionAssert.AreEquivalent(product.RedirectUriStrings, productResponse.RedirectUris);
        }
        
        [TestCase("")]
        [TestCase("http://new.example.com/redirect")]
        public async Task CreateProductInsecureRedirect(string uris)
        {
            using var factory = CustomWebApplicationFactory<Startup>.CreateFactoryWithAdmin();
            using var client = factory.CreateClientWithTestAuth();
            var redirectUris = ImmutableList.Create(uris);
            Product product = new()
            {
                DisplayName = "New product name",
                RedirectUriStrings = redirectUris
            };


            var productJson = new StringContent(
                JsonConvert.SerializeObject(new ProductDTO(product)),
                Encoding.UTF8,
                "application/json");

            var response = await client.PostAsync($"/api/product", productJson);
            Assert.AreEqual(HttpStatusCode.BadRequest, response.StatusCode);
        }

        [Test]
        public async Task CreateProductWithEmptyName()
        {
            using var factory = CustomWebApplicationFactory<Startup>.CreateFactoryWithAdmin();
            using var client = factory.CreateClientWithTestAuth();
            var redirectUris = ImmutableList.Create<string>(
                "https://new.example.com/login",
                "https://new.example.com/login"
            );
            Product product = new()
            {
                RedirectUriStrings = redirectUris
            };


            var productJson = new StringContent(
                JsonConvert.SerializeObject(product),
                Encoding.UTF8,
                "application/json");

            var response = await client.PostAsync($"/api/product", productJson);
            Assert.AreEqual(HttpStatusCode.BadRequest, response.StatusCode);

            product = new Product()
            {
                DisplayName = " ",
                RedirectUriStrings = ImmutableList<string>.Empty
            };
            productJson = new StringContent(
                JsonConvert.SerializeObject(product),
                Encoding.UTF8,
                "application/json");

            response = await client.PostAsync("/api/product", productJson);
            Assert.AreEqual(HttpStatusCode.BadRequest, response.StatusCode);

            product = new Product()
            {
                DisplayName = "",
                RedirectUriStrings = ImmutableList<string>.Empty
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
            using var factory = CustomWebApplicationFactory<Startup>.CreateFactoryWithAdmin();
            using var client = factory.CreateClientWithTestAuth();

            string productId = "product-test-id";
            var response = await client.DeleteAsync($"/api/product/{productId}");
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
        }

        [Test]
        public async Task RemoveNotExistingProduct()
        {
            using var factory = CustomWebApplicationFactory<Startup>.CreateFactoryWithAdmin();
            using var client = factory.CreateClientWithTestAuth();

            string productId = "product-test-id2";
            var response = await client.DeleteAsync($"/api/product/{productId}");
            Assert.AreEqual(HttpStatusCode.NotFound, response.StatusCode);
        }

        [Test]
        public async Task GetProductPaged()
        {
            using var factory = CustomWebApplicationFactory<Startup>.CreateFactoryWithAdmin();
            using var client = factory.CreateClientWithTestAuth();

            var query = HttpUtility.ParseQueryString(string.Empty);
            query["PageSize"] = "1";
            query["PageNumber"] = "1";

            var response = await client.GetAsync("/api/product/paged?" + query);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);

            var responseString = await response.Content.ReadAsStringAsync();
            Assert.NotNull(responseString);
            var productPaginationResponse =
                JsonConvert.DeserializeObject<PagingResponseDTO<ProductDTO>>(responseString);
            Assert.NotNull(productPaginationResponse);

            CollectionAssert.IsNotEmpty(productPaginationResponse!.Elements);
            Assert.AreEqual(1, productPaginationResponse.Elements.Count);
            Assert.AreEqual(3, productPaginationResponse.Count);

            var product = productPaginationResponse.Elements.First();
            StringAssert.AreEqualIgnoringCase("management", product.ID);
        }

        [Test]
        public async Task GetProductPagedDesc()
        {
            using var factory = CustomWebApplicationFactory<Startup>.CreateFactoryWithAdmin();
            using var client = factory.CreateClientWithTestAuth();

            var query = HttpUtility.ParseQueryString(string.Empty);
            query["PageSize"] = "1";
            query["PageNumber"] = "1";
            query["SortOrder"] = "desc";

            var response = await client.GetAsync("/api/product/paged?" + query);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);

            var responseString = await response.Content.ReadAsStringAsync();
            Assert.NotNull(responseString);
            var productPaginationResponse =
                JsonConvert.DeserializeObject<PagingResponseDTO<ProductDTO>>(responseString);
            Assert.NotNull(productPaginationResponse);

            CollectionAssert.IsNotEmpty(productPaginationResponse!.Elements);
            Assert.AreEqual(1, productPaginationResponse.Elements.Count);
            Assert.AreEqual(3, productPaginationResponse.Count);

            var product = productPaginationResponse.Elements.First();
            StringAssert.AreEqualIgnoringCase("product-test-id", product.ID);
        }

        [Test]
        public async Task GetProductPagedFiltered()
        {
            using var factory = CustomWebApplicationFactory<Startup>.CreateFactoryWithAdmin();
            using var client = factory.CreateClientWithTestAuth();

            var query = HttpUtility.ParseQueryString(string.Empty);
            query["PageSize"] = "2";
            query["Filter"] = "Man";

            var response = await client.GetAsync("/api/product/paged?" + query);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);

            var responseString = await response.Content.ReadAsStringAsync();
            Assert.NotNull(responseString);
            var productPaginationResponse =
                JsonConvert.DeserializeObject<PagingResponseDTO<ProductDTO>>(responseString);
            Assert.NotNull(productPaginationResponse);

            CollectionAssert.IsNotEmpty(productPaginationResponse!.Elements);
            Assert.AreEqual(1, productPaginationResponse.Elements.Count);
            Assert.AreEqual(1, productPaginationResponse.Count);

            var product = productPaginationResponse.Elements.First();
            StringAssert.AreEqualIgnoringCase("management", product.ID);
        }

        [Test]
        public async Task GetUsersByProductId()
        {
            var managementId = "management";
            var testProductId = "product-test-id";

            using var factory = CustomWebApplicationFactory<Startup>.CreateFactoryWithAdmin();
            using var client = factory.CreateClientWithTestAuth();

            var responseManagement = await client.GetAsync($"/api/product/users/{managementId}");
            Assert.AreEqual(HttpStatusCode.OK, responseManagement.StatusCode);

            var responseManagementString = await responseManagement.Content.ReadAsStringAsync();
            Assert.NotNull(responseManagementString);
            var managementUsers = JsonConvert.DeserializeObject<List<UserDTO>>(responseManagementString);
            Assert.NotNull(managementUsers);

            Assert.AreEqual(1, managementUsers!.Count);
            var adminManagement = managementUsers.FirstOrDefault(u => u.Username == "admin");
            Assert.NotNull(adminManagement);

            var responseTestProduct = await client.GetAsync($"/api/product/users/{testProductId}");
            Assert.AreEqual(HttpStatusCode.OK, responseTestProduct.StatusCode);

            var responseTestProductString = await responseTestProduct.Content.ReadAsStringAsync();
            Assert.NotNull(responseTestProductString);
            var testProductUsers = JsonConvert.DeserializeObject<List<UserDTO>>(responseTestProductString);
            Assert.NotNull(testProductUsers);

            Assert.AreEqual(2, testProductUsers!.Count);
            var adminTestProduct = testProductUsers.FirstOrDefault(u => u.Username == "admin");
            var susiTestProduct = testProductUsers.FirstOrDefault(u => u.Username == "susi");
            Assert.NotNull(adminTestProduct);
            Assert.NotNull(susiTestProduct);
        }

        [Test]
        public async Task GetUsersByProductIdNotExisting()
        {
            var productId = "notfound";
            using var factory = CustomWebApplicationFactory<Startup>.CreateFactoryWithAdmin();
            using var client = factory.CreateClientWithTestAuth();

            var responseManagement = await client.GetAsync($"/api/product/users/{productId}");
            Assert.AreEqual(HttpStatusCode.NotFound, responseManagement.StatusCode);
        }
    }
}