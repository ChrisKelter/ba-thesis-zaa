using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using Management;
using Management.Controllers.DTO;
using Management.Data;
using Management.Data.Manager;
using Microsoft.Extensions.DependencyInjection;
using Newtonsoft.Json;
using NUnit.Framework;

namespace Test.Controller
{
    public class UserControllerTest
    {
        [Test]
        public async Task TestAdminOk()
        {
            using var factory = CustomWebApplicationFactory<Startup>.CreateFactoryWithAdmin();
            using var client = factory.CreateClientWithTestAuth();
            var response = await client.GetAsync("/api/user");

            // Assert
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
        }

        [Test]
        public async Task TestWithoutAuth()
        {
            using var factory = new CustomWebApplicationFactory<Startup>();
            using var client = factory.CreateClient();
            var response = await client.GetAsync("/api/user");

            // Assert
            Assert.AreEqual(HttpStatusCode.Unauthorized, response.StatusCode);
        }

        // Real Test
        [Test]
        public async Task GetUserById()
        {
            using var factory = CustomWebApplicationFactory<Startup>.CreateFactoryWithAdmin();
            using var scope = factory.Services.CreateScope();
            using var client = factory.CreateClientWithTestAuth();
            UserManager userManager = scope.ServiceProvider.GetRequiredService<UserManager>();
            var userId = "user-id-admin";

            var dbUser = (await userManager.LoadById(userId))!;
            Assert.NotNull(userId, $"The loaded user with id '{userId}' should not be null");

            var response = await client.GetAsync($"/api/user/{userId}");
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);

            var responseString = await response.Content.ReadAsStringAsync();
            Assert.NotNull(responseString, "The result of the request should not be null");
            Assert.IsNotEmpty(responseString, "The result of the request should not be empty");
            var responseUser = JsonConvert.DeserializeObject<UserDTO>(responseString);

            Assert.NotNull(responseUser, "The converted product should not be null");
            Assert.AreEqual(dbUser.Id, responseUser!.Id, "The id of the requested user and the directly loaded user should be equal");
            Assert.AreEqual(dbUser.UserName, responseUser.Username, "The username of the requested user and the directly loaded user should be equal");
        }

        [Test]
        public async Task GetNotExistingUserById()
        {
            using var factory = CustomWebApplicationFactory<Startup>.CreateFactoryWithAdmin();
            using var scope = factory.Services.CreateScope();
            using var client = factory.CreateClientWithTestAuth();
            UserManager userManager = scope.ServiceProvider.GetRequiredService<UserManager>();
            var userId = "user-not-existing-id";

            var dbUser = (await userManager.Load(userId))!;
            Assert.IsNull(dbUser, $"The loaded user with id '{userId}' should be null");

            var response = await client.GetAsync($"/api/user/{userId}");
            Assert.AreEqual(HttpStatusCode.NotFound, response.StatusCode);
        }

        [Test]
        public async Task GetAllUsers()
        {
            using var factory = CustomWebApplicationFactory<Startup>.CreateFactoryWithAdmin();
            using var scope = factory.Services.CreateScope();
            using var client = factory.CreateClientWithTestAuth();
            UserManager userManager = scope.ServiceProvider.GetRequiredService<UserManager>();

            var dbUsers = (await userManager.All())!.Select(u => new UserDTO(u)).ToList();
            Assert.NotNull(dbUsers);

            var response = await client.GetAsync($"/api/user");
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);

            var responseString = await response.Content.ReadAsStringAsync();
            Assert.NotNull(responseString, "The result of the request should not be null");
            Assert.IsNotEmpty(responseString, "The result of the request should not be empty");
            var responseUsers = JsonConvert.DeserializeObject<List<UserDTO>>(responseString);
            Assert.NotNull(responseUsers);

            Assert.AreEqual(dbUsers.Count, responseUsers!.Count);
            CollectionAssert.AreEquivalent(dbUsers, responseUsers);
        }

        [Test]
        public async Task UpdateUser()
        {
            using var factory = CustomWebApplicationFactory<Startup>.CreateFactoryWithAdmin();
            using var scope = factory.Services.CreateScope();
            using var client = factory.CreateClientWithTestAuth();
            UserManager userManager = scope.ServiceProvider.GetRequiredService<UserManager>();

            var dbUser = (await userManager.Load("susi"))!;
            Assert.NotNull(dbUser);
            dbUser.Email = "susi.neu@example.com";
            dbUser.UserName = "susi.neu";
            dbUser.FirstName = "Susi 2";
            dbUser.LastName = "Kaufnichtgern";

            var userJson = new StringContent(
                JsonConvert.SerializeObject(new UserDTO(dbUser)),
                Encoding.UTF8,
                "application/json");

            var response = await client.PutAsync($"/api/user/{dbUser.Id}", userJson);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            var responseString = await response.Content.ReadAsStringAsync();
            Assert.NotNull(responseString, "The result of the request should not be null");
            Assert.IsNotEmpty(responseString, "The result of the request should not be empty");
            var responseUser = JsonConvert.DeserializeObject<UserDTO>(responseString);

            StringAssert.AreEqualIgnoringCase(dbUser.Email, responseUser!.Email);
            StringAssert.AreEqualIgnoringCase(dbUser.Id, responseUser.Id);
            StringAssert.AreEqualIgnoringCase(dbUser.UserName, responseUser.Username);
            StringAssert.AreEqualIgnoringCase(dbUser.FirstName, responseUser.FirstName);
            StringAssert.AreEqualIgnoringCase(dbUser.LastName, responseUser.LastName);
            Assert.AreNotEqual(dbUser.UpdateObjectUser, responseUser.UpdateObjectDateTime);
            Assert.IsTrue(dbUser.UpdateObjectDateTime < responseUser.UpdateObjectDateTime);
        }

        [Test]
        public async Task UpdatePassword()
        {
            using var factory = CustomWebApplicationFactory<Startup>.CreateFactoryWithAdmin();
            using var scope = factory.Services.CreateScope();
            using var client = factory.CreateClientWithTestAuth();
            UserManager userManager = scope.ServiceProvider.GetRequiredService<UserManager>();
            ZaaDbContext zaaDbContext = scope.ServiceProvider.GetRequiredService<ZaaDbContext>();

            var dbUser = (await userManager.Load("admin"))!;
            Assert.NotNull(dbUser);
            var dtoUser = new UserDTO(dbUser);
            dtoUser.Password = "1234!Test";

            var userJson = new StringContent(
                JsonConvert.SerializeObject(dtoUser),
                Encoding.UTF8,
                "application/json");

            var response = await client.PutAsync($"/api/user/{dbUser.Id}", userJson);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            var responseString = await response.Content.ReadAsStringAsync();
            Assert.NotNull(responseString, "The result of the request should not be null");
            Assert.IsNotEmpty(responseString, "The result of the request should not be empty");

            var responseUser = JsonConvert.DeserializeObject<UserDTO>(responseString);
            StringAssert.AreEqualIgnoringCase(dbUser.Id, responseUser!.Id);
            await userManager.Reload(dbUser); // reloading user from dbcontext
            Assert.IsTrue(await userManager.CheckPasswordAsync(dbUser, dtoUser.Password));
        }

        [Test]
        public async Task UpdateUserWithExistingUsername()
        {
            using var factory = CustomWebApplicationFactory<Startup>.CreateFactoryWithAdmin();
            using var scope = factory.Services.CreateScope();
            using var client = factory.CreateClientWithTestAuth();
            UserManager userManager = scope.ServiceProvider.GetRequiredService<UserManager>();

            var dbUser = (await userManager.Load("susi"))!;
            dbUser.UserName = "franz";

            var userJson = new StringContent(
                JsonConvert.SerializeObject(new UserDTO(dbUser)),
                Encoding.UTF8,
                "application/json");

            var response = await client.PutAsync($"/api/user/{dbUser.Id}", userJson);
            Assert.AreEqual(HttpStatusCode.BadRequest, response.StatusCode);
        }

        [Test]
        public async Task UpdateNotExistingUser()
        {
            using var factory = CustomWebApplicationFactory<Startup>.CreateFactoryWithAdmin();
            using var scope = factory.Services.CreateScope();
            using var client = factory.CreateClientWithTestAuth();
            UserManager userManager = scope.ServiceProvider.GetRequiredService<UserManager>();

            var dbUser = (await userManager.Load("susi"))!;
            Assert.NotNull(dbUser);
            dbUser.Email = "susi.neu@example.com";
            dbUser.UserName = "susi.neu";
            var userId = "user-id-susi-2000";

            var userJson = new StringContent(
                JsonConvert.SerializeObject(new UserDTO(dbUser)),
                Encoding.UTF8,
                "application/json");

            var response = await client.PutAsync($"/api/user/{userId}", userJson);
            Assert.AreEqual(HttpStatusCode.NotFound, response.StatusCode);
        }

        [Test]
        public async Task CreateUser()
        {
            using var factory = CustomWebApplicationFactory<Startup>.CreateFactoryWithAdmin();
            using var scope = factory.Services.CreateScope();
            using var client = factory.CreateClientWithTestAuth();
            UserManager userManager = scope.ServiceProvider.GetRequiredService<UserManager>();

            var user = new UserDTO
            {
                Email = "new@example.com",
                Password = "Test1234!",
                Username = "newUser",
                FirstName = "New",
                LastName = "User"
            };

            Assert.IsFalse(await userManager.Exists("newuser"));

            var userJson = new StringContent(
                JsonConvert.SerializeObject(user),
                Encoding.UTF8,
                "application/json");

            var response = await client.PostAsync($"/api/user", userJson);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            var responseString = await response.Content.ReadAsStringAsync();
            Assert.NotNull(responseString, "The result of the request should not be null");
            Assert.IsNotEmpty(responseString, "The result of the request should not be empty");
            var responseUser = JsonConvert.DeserializeObject<UserDTO>(responseString);
            StringAssert.AreEqualIgnoringCase(user.Username, responseUser!.Username);
            StringAssert.AreEqualIgnoringCase(user.Email, responseUser.Email);
            StringAssert.AreEqualIgnoringCase(user.FirstName, responseUser.FirstName);
            StringAssert.AreEqualIgnoringCase(user.LastName, responseUser.LastName);
            Assert.NotNull(responseUser.CreateObjectDatetime);
            Assert.NotNull(responseUser.UpdateObjectDateTime);
        }

        [Test]
        public async Task CreateUserWithoutPassword()
        {
            using var factory = CustomWebApplicationFactory<Startup>.CreateFactoryWithAdmin();
            using var scope = factory.Services.CreateScope();
            using var client = factory.CreateClientWithTestAuth();
            UserManager userManager = scope.ServiceProvider.GetRequiredService<UserManager>();

            var user = new UserDTO
            {
                Email = "new@example.com",
                Username = "newUser",
                FirstName = "First",
                LastName = "Last"
            };

            Assert.IsFalse(await userManager.Exists("newuser"));

            var userJson = new StringContent(
                JsonConvert.SerializeObject(user),
                Encoding.UTF8,
                "application/json");

            var response = await client.PostAsync($"/api/user", userJson);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            var responseString = await response.Content.ReadAsStringAsync();
            Assert.NotNull(responseString, "The result of the request should not be null");
            Assert.IsNotEmpty(responseString, "The result of the request should not be empty");
            var responseUser = JsonConvert.DeserializeObject<UserDTO>(responseString);
            Assert.NotNull(responseUser);
            StringAssert.AreEqualIgnoringCase(user.Username, responseUser!.Username);
            StringAssert.AreEqualIgnoringCase(user.Email, responseUser.Email);
            StringAssert.AreEqualIgnoringCase(user.FirstName, responseUser.FirstName);
            StringAssert.AreEqualIgnoringCase(user.LastName, responseUser.LastName);
            Assert.NotNull(responseUser.CreateObjectDatetime);
            Assert.NotNull(responseUser.UpdateObjectDateTime);

            var dbUser = (await userManager.LoadById(responseUser.Id!));
            Assert.NotNull(dbUser);
            Assert.IsFalse(await userManager.CheckPasswordAsync(dbUser!, null));
        }

        [Test]
        public async Task CreateUserWithExistingUsername()
        {
            using var factory = CustomWebApplicationFactory<Startup>.CreateFactoryWithAdmin();
            using var scope = factory.Services.CreateScope();
            using var client = factory.CreateClientWithTestAuth();
            UserManager userManager = scope.ServiceProvider.GetRequiredService<UserManager>();

            var user = new UserDTO
            {
                Email = "susi@example.com",
                Username = "susi",
            };

            Assert.IsTrue(await userManager.Exists(user.Username));

            var userJson = new StringContent(
                JsonConvert.SerializeObject(user),
                Encoding.UTF8,
                "application/json");

            var response = await client.PostAsync($"/api/user", userJson);
            Assert.AreEqual(HttpStatusCode.BadRequest, response.StatusCode);
        }

        [Test]
        public async Task RemoveUser()
        {
            using var factory = CustomWebApplicationFactory<Startup>.CreateFactoryWithAdmin();
            using var scope = factory.Services.CreateScope();
            using var client = factory.CreateClientWithTestAuth();
            UserManager userManager = scope.ServiceProvider.GetRequiredService<UserManager>();
            string userId = "user-id-franz";

            var response = await client.DeleteAsync($"/api/user/{userId}");
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.IsFalse(await userManager.Exists("franz"));
        }

        [Test]
        public async Task RemoveNotExistingUser()
        {
            using var factory = CustomWebApplicationFactory<Startup>.CreateFactoryWithAdmin();
            using var client = factory.CreateClientWithTestAuth();
            string userId = "user-id-franz200";

            var response = await client.DeleteAsync($"/api/user/{userId}");
            Assert.AreEqual(HttpStatusCode.NotFound, response.StatusCode);
        }

        [Test]
        public async Task UserPagedDesc()
        {
            using var factory = CustomWebApplicationFactory<Startup>.CreateFactoryWithAdmin();
            using var client = factory.CreateClientWithTestAuth();

            var query = HttpUtility.ParseQueryString(string.Empty);
            query["PageSize"] = "5";
            query["PageNumber"] = "1";
            query["SortOrder"] = "desc";

            var response = await client.GetAsync("/api/user/paged?" + query);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            var responseString = await response.Content.ReadAsStringAsync();
            Assert.IsFalse(String.IsNullOrEmpty(responseString));
            var responsePaged = JsonConvert.DeserializeObject<PagingResponseDTO<UserDTO>>(responseString);
            Assert.NotNull(responsePaged);

            Assert.NotNull(responsePaged!.Elements);
            Assert.AreEqual(3, responsePaged.Elements.Count);
            Assert.AreEqual(3, responsePaged.Count);

            var userNames = responsePaged.Elements.Select(u => u.Username).ToList();
            StringAssert.AreEqualIgnoringCase("susi", userNames[0]);
            StringAssert.AreEqualIgnoringCase("franz", userNames[1]);
            StringAssert.AreEqualIgnoringCase("admin", userNames[2]);
        }

        [Test]
        public async Task UserPagedDescFiltered()
        {
            using var factory = CustomWebApplicationFactory<Startup>.CreateFactoryWithAdmin();
            using var client = factory.CreateClientWithTestAuth();

            var query = HttpUtility.ParseQueryString(string.Empty);
            query["PageSize"] = "5";
            query["PageNumber"] = "1";
            query["SortOrder"] = "desc";
            query["Filter"] = "a";

            var response = await client.GetAsync("/api/user/paged?" + query);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            var responseString = await response.Content.ReadAsStringAsync();
            Assert.IsFalse(String.IsNullOrEmpty(responseString));
            var responsePaged = JsonConvert.DeserializeObject<PagingResponseDTO<UserDTO>>(responseString);
            Assert.NotNull(responsePaged);

            Assert.NotNull(responsePaged!.Elements);
            Assert.AreEqual(2, responsePaged.Elements.Count);
            Assert.AreEqual(2, responsePaged.Count);

            var userNames = responsePaged.Elements.Select(u => u.Username).ToList();
            StringAssert.AreEqualIgnoringCase("franz", userNames[0]);
            StringAssert.AreEqualIgnoringCase("admin", userNames[1]);
        }

        [Test]
        public async Task UserPagedAsc()
        {
            using var factory = CustomWebApplicationFactory<Startup>.CreateFactoryWithAdmin();
            using var client = factory.CreateClientWithTestAuth();

            var query = HttpUtility.ParseQueryString(string.Empty);
            query["PageSize"] = "5";
            query["PageNumber"] = "1";
            query["SortOrder"] = "asc";

            var response = await client.GetAsync("/api/user/paged?" + query);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            var responseString = await response.Content.ReadAsStringAsync();
            Assert.IsFalse(String.IsNullOrEmpty(responseString));
            var responsePaged = JsonConvert.DeserializeObject<PagingResponseDTO<UserDTO>>(responseString);
            Assert.NotNull(responsePaged);

            Assert.NotNull(responsePaged!.Elements);
            Assert.AreEqual(3, responsePaged.Elements.Count);
            Assert.AreEqual(3, responsePaged.Count);

            var userNames = responsePaged.Elements.Select(u => u.Username).ToList();
            StringAssert.AreEqualIgnoringCase("admin", userNames[0]);
            StringAssert.AreEqualIgnoringCase("franz", userNames[1]);
            StringAssert.AreEqualIgnoringCase("susi", userNames[2]);
        }

        [Test]
        public async Task UserPagedAscFiltered()
        {
            using var factory = CustomWebApplicationFactory<Startup>.CreateFactoryWithAdmin();
            using var client = factory.CreateClientWithTestAuth();

            var query = HttpUtility.ParseQueryString(string.Empty);
            query["PageSize"] = "5";
            query["PageNumber"] = "1";
            query["SortOrder"] = "asc";
            query["Filter"] = "a";

            var response = await client.GetAsync("/api/user/paged?" + query);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            var responseString = await response.Content.ReadAsStringAsync();
            Assert.IsFalse(String.IsNullOrEmpty(responseString));
            var responsePaged = JsonConvert.DeserializeObject<PagingResponseDTO<UserDTO>>(responseString);
            Assert.NotNull(responsePaged);

            Assert.NotNull(responsePaged!.Elements);
            Assert.AreEqual(2, responsePaged.Elements.Count);
            Assert.AreEqual(2, responsePaged.Count);

            var userNames = responsePaged.Elements.Select(u => u.Username).ToList();
            StringAssert.AreEqualIgnoringCase("admin", userNames[0]);
            StringAssert.AreEqualIgnoringCase("franz", userNames[1]);
        }

        [Test]
        public async Task UserPagedDescSizeOne()
        {
            using var factory = CustomWebApplicationFactory<Startup>.CreateFactoryWithAdmin();
            using var client = factory.CreateClientWithTestAuth();

            var query = HttpUtility.ParseQueryString(string.Empty);
            query["PageSize"] = "1";
            query["PageNumber"] = "1";
            query["SortOrder"] = "desc";

            var response = await client.GetAsync("/api/user/paged?" + query);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            var responseString = await response.Content.ReadAsStringAsync();
            Assert.IsFalse(String.IsNullOrEmpty(responseString));
            var responsePaged = JsonConvert.DeserializeObject<PagingResponseDTO<UserDTO>>(responseString);
            Assert.NotNull(responsePaged);

            Assert.NotNull(responsePaged!.Elements);
            Assert.AreEqual(1, responsePaged.Elements.Count);
            Assert.AreEqual(3, responsePaged.Count);
            StringAssert.AreEqualIgnoringCase("susi", responsePaged.Elements.First().Username);

            query["PageNumber"] = "2";
            response = await client.GetAsync("/api/user/paged?" + query);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            responseString = await response.Content.ReadAsStringAsync();
            Assert.IsFalse(String.IsNullOrEmpty(responseString));
            responsePaged = JsonConvert.DeserializeObject<PagingResponseDTO<UserDTO>>(responseString);
            Assert.NotNull(responsePaged);

            Assert.NotNull(responsePaged!.Elements);
            Assert.AreEqual(1, responsePaged.Elements.Count);
            Assert.AreEqual(3, responsePaged.Count);
            StringAssert.AreEqualIgnoringCase("franz", responsePaged.Elements.First().Username);

            query["PageNumber"] = "4";
            response = await client.GetAsync("/api/user/paged?" + query);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            responseString = await response.Content.ReadAsStringAsync();
            Assert.IsFalse(String.IsNullOrEmpty(responseString));
            responsePaged = JsonConvert.DeserializeObject<PagingResponseDTO<UserDTO>>(responseString);
            Assert.NotNull(responsePaged);

            Assert.NotNull(responsePaged!.Elements);
            Assert.AreEqual(0, responsePaged.Elements.Count);
            Assert.AreEqual(3, responsePaged.Count);
        }

        [Test]
        public async Task LoadCurrentUser()
        {
            using var factory = CustomWebApplicationFactory<Startup>.CreateFactoryWithAdmin();
            using var client = factory.CreateClientWithTestAuth();

            var response = await client.GetAsync("/api/user/current");
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            var responseString = await response.Content.ReadAsStringAsync();
            Assert.IsFalse(String.IsNullOrEmpty(responseString));
            var user = JsonConvert.DeserializeObject<UserDTO>(responseString);
            Assert.NotNull(user);
            StringAssert.AreEqualIgnoringCase("admin", user!.Username);
            StringAssert.AreEqualIgnoringCase("Admin", user.FirstName);
            StringAssert.AreEqualIgnoringCase("Istrator", user.LastName);
        }

        [Test]
        public async Task ProductsByUserId()
        {
            var userId = "user-id-admin";
            using var factory = CustomWebApplicationFactory<Startup>.CreateFactoryWithAdmin();
            using var client = factory.CreateClientWithTestAuth();

            var response = await client.GetAsync($"/api/user/products/{userId}");
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            var responseString = await response.Content.ReadAsStringAsync();
            Assert.IsFalse(String.IsNullOrEmpty(responseString));
            var products = JsonConvert.DeserializeObject<List<ProductDTO>>(responseString);
            Assert.NotNull(products);

            var productIds = products!.Select(p => p.ID).ToList();
            Assert.AreEqual(3, products!.Count);
            CollectionAssert.Contains(productIds, "management");
            CollectionAssert.Contains(productIds, "product-test-id");
            CollectionAssert.Contains(productIds, "product-test-2-id");
        }

        [Test]
        public async Task ProductsByUserIdNotExisting()
        {
            var userId = "user-id-not-existing";
            var factory = CustomWebApplicationFactory<Startup>.CreateFactoryWithAdmin();
            var client = factory.CreateClientWithTestAuth();

            var response = await client.GetAsync($"/api/user/products/{userId}");
            Assert.AreEqual(HttpStatusCode.NotFound, response.StatusCode);
        }

        [Test]
        public async Task AssignProductsToUser()
        {
            using var factory = CustomWebApplicationFactory<Startup>.CreateFactoryWithAdmin();
            using var scope = factory.Services.CreateScope();
            using var client = factory.CreateClientWithTestAuth();
            UserManager userManager = scope.ServiceProvider.GetRequiredService<UserManager>();

            var productIds = new List<string> {"management", "product-test-id"};

            var userId = "user-id-franz";
            var productIdsJson = new StringContent(
                JsonConvert.SerializeObject(productIds),
                Encoding.UTF8,
                "application/json");


            var user = (await userManager.LoadById(userId))!;
            Assert.NotNull(user);
            var products = (await userManager.Products(user))!;
            Assert.NotNull(products);
            CollectionAssert.IsEmpty(products);

            var response = await client.PutAsync($"/api/user/products/{userId}", productIdsJson);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);

            var productsAfterRequest = await userManager.Products(user);
            Assert.NotNull(productsAfterRequest);
            Assert.AreEqual(2, productsAfterRequest.Count);
            var productsAfterRequestIds = productsAfterRequest.Select(p => p.Id).ToList();
            CollectionAssert.AreEquivalent(productIds, productsAfterRequestIds);
        }

        [Test]
        public async Task RemoveAllProductsFromUser()
        {
            using var factory = CustomWebApplicationFactory<Startup>.CreateFactoryWithAdmin();
            using var scope = factory.Services.CreateScope();
            using var client = factory.CreateClientWithTestAuth();
            UserManager userManager = scope.ServiceProvider.GetRequiredService<UserManager>();
            var productIds = new List<string>();

            var userId = "user-id-susi";
            var productIdsJson = new StringContent(
                JsonConvert.SerializeObject(productIds),
                Encoding.UTF8,
                "application/json");


            var user = (await userManager.LoadById(userId))!;
            Assert.NotNull(user);
            var products = (await userManager.Products(user))!;
            Assert.NotNull(products);
            Assert.AreEqual(2, products.Count);
            var response = await client.PutAsync($"/api/user/products/{userId}", productIdsJson);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);

            await userManager.Reload(user);
            var productsAfterRequest = await userManager.Products(user);
            Assert.NotNull(productsAfterRequest);
            CollectionAssert.IsEmpty(productsAfterRequest);
        }

        [Test]
        public async Task AssignNotExistingProductToUser()
        {
            using var factory = CustomWebApplicationFactory<Startup>.CreateFactoryWithAdmin();
            using var scope = factory.Services.CreateScope();
            using var client = factory.CreateClientWithTestAuth();
            UserManager userManager = scope.ServiceProvider.GetRequiredService<UserManager>();

            var productIds = new List<string> {"does-not-exist", "product-test-id"};

            var userId = "user-id-franz";
            var productIdsJson = new StringContent(
                JsonConvert.SerializeObject(productIds),
                Encoding.UTF8,
                "application/json");


            var user = (await userManager.LoadById(userId))!;
            Assert.NotNull(user);
            var products = (await userManager.Products(user))!;
            Assert.NotNull(products);
            CollectionAssert.IsEmpty(products);

            var response = await client.PutAsync($"/api/user/products/{userId}", productIdsJson);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);

            var productsAfterRequest = await userManager.Products(user);
            Assert.NotNull(productsAfterRequest);
            Assert.AreEqual(1, productsAfterRequest.Count);
            var productsAfterRequestIds = productsAfterRequest.Select(p => p.Id).ToList();
            CollectionAssert.Contains(productsAfterRequestIds, "product-test-id");
            CollectionAssert.DoesNotContain(productsAfterRequestIds, "does-not-exist");
        }

        [Test]
        public async Task AssignProductsToNotExistingUser()
        {
            using var factory = CustomWebApplicationFactory<Startup>.CreateFactoryWithAdmin();
            using var scope = factory.Services.CreateScope();
            using var client = factory.CreateClientWithTestAuth();
            scope.ServiceProvider.GetRequiredService<UserManager>();

            var productIds = new List<string> {"management", "product-test-id"};
            var userId = "user-id-not-exists";
            var productIdsJson = new StringContent(
                JsonConvert.SerializeObject(productIds),
                Encoding.UTF8,
                "application/json");

            var response = await client.PutAsync($"/api/user/products/{userId}", productIdsJson);
            Assert.AreEqual(HttpStatusCode.NotFound, response.StatusCode);
        }
    }
}