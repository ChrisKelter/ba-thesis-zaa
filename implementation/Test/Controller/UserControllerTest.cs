using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Management;
using Management.Controllers.DTO;
using Management.Data;
using Management.Data.Manager;
using Management.Data.Model;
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
            var factory = CustomWebApplicationFactory<Startup>.CreateFactoryWithAdmin();
            var client = factory.CreateClientWithTestAuth();
            var response = await client.GetAsync("/api/user");
            
            // Assert
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
        }
        
        [Test]
        public async Task TestUserForbidden()
        {
            var factory = CustomWebApplicationFactory<Startup>.CreateFactoryWithUser();
            var client = factory.CreateClientWithTestAuth();
            var response = await client.GetAsync("/api/user");
            
            // Assert
            Assert.AreEqual(HttpStatusCode.Forbidden, response.StatusCode);
        }
        
        [Test]
        public async Task TestWithoutAuth()
        {
            var factory = new CustomWebApplicationFactory<Startup>();
            var client = factory.CreateClient();
            var response = await client.GetAsync("/api/user");
            
            // Assert
            Assert.AreEqual(HttpStatusCode.Unauthorized, response.StatusCode);
        }
        
        // Real Test
        [Test]
        public async Task GetUserById()
        {
            var factory = CustomWebApplicationFactory<Startup>.CreateFactoryWithAdmin();
            var scope = factory.Services.CreateScope();
            var client = factory.CreateClientWithTestAuth();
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
            Assert.AreEqual(dbUser.Id, responseUser.Id, "The id of the requested user and the directly loaded user should be equal");
            Assert.AreEqual(dbUser.UserName, responseUser.Username, "The username of the requested user and the directly loaded user should be equal");
            CollectionAssert.AreEquivalent(dbUser.Roles, responseUser.Roles, "The roles of the requested user and the directly loaded user should be equal");
            CollectionAssert.AreEquivalent(dbUser.Products, responseUser.Products, "The products of the requested user and the directly loaded user should be equal");
        }
        
        [Test]
        public async Task GetNotExistingUserById()
        {
            var factory = CustomWebApplicationFactory<Startup>.CreateFactoryWithAdmin();
            var scope = factory.Services.CreateScope();
            var client = factory.CreateClientWithTestAuth();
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
            var factory = CustomWebApplicationFactory<Startup>.CreateFactoryWithAdmin();
            var scope = factory.Services.CreateScope();
            var client = factory.CreateClientWithTestAuth();
            UserManager userManager = scope.ServiceProvider.GetRequiredService<UserManager>();

            var dbUsers = (await userManager.All())!.Select( u => new UserDTO(u)).ToList();
            Assert.NotNull(dbUsers);
            
            var response = await client.GetAsync($"/api/user");
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            
            var responseString = await response.Content.ReadAsStringAsync();
            Assert.NotNull(responseString, "The result of the request should not be null");
            Assert.IsNotEmpty(responseString, "The result of the request should not be empty");
            var responseUsers = JsonConvert.DeserializeObject<List<UserDTO>>(responseString);
            Assert.NotNull(responseUsers);
            
            Assert.AreEqual(dbUsers.Count, responseUsers.Count);
            CollectionAssert.AreEquivalent(dbUsers, responseUsers);
        }

        [Test]
        public async Task UpdateUser()
        {
            var factory = CustomWebApplicationFactory<Startup>.CreateFactoryWithAdmin();
            var scope = factory.Services.CreateScope();
            var client = factory.CreateClientWithTestAuth();
            UserManager userManager = scope.ServiceProvider.GetRequiredService<UserManager>();

            var dbUser = (await userManager.Load("susi"))!;
            Assert.NotNull(dbUser);
            dbUser.Email = "susi.neu@example.com";
            dbUser.UserName = "susi.neu";
            
            var userJson = new StringContent(
                JsonConvert.SerializeObject(dbUser),
                Encoding.UTF8,
                "application/json");

            var response = await client.PutAsync($"/api/user/{dbUser.Id}", userJson);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            var responseString = await response.Content.ReadAsStringAsync();
            Assert.NotNull(responseString, "The result of the request should not be null");
            Assert.IsNotEmpty(responseString, "The result of the request should not be empty");
            var responseUser = JsonConvert.DeserializeObject<UserDTO>(responseString);
            
            StringAssert.AreEqualIgnoringCase(dbUser.Email, responseUser.Email);
            StringAssert.AreEqualIgnoringCase(dbUser.Id, responseUser.Id);
            StringAssert.AreEqualIgnoringCase(dbUser.UserName, responseUser.Username);
            Assert.AreEqual(dbUser.Roles.Count, responseUser.Roles.Count);
            CollectionAssert.AreEquivalent(dbUser.Roles, responseUser.Roles);
        }
        
        [Test]
        public async Task AddAdminRole()
        {
            var factory = CustomWebApplicationFactory<Startup>.CreateFactoryWithAdmin();
            var scope = factory.Services.CreateScope();
            var client = factory.CreateClientWithTestAuth();
            UserManager userManager = scope.ServiceProvider.GetRequiredService<UserManager>();

            var dbUser = (await userManager.Load("susi"))!;
            Assert.NotNull(dbUser);
            dbUser.Email = "susi.neu@example.com";
            dbUser.UserName = "susi.neu";
            dbUser.Roles.Add("Admin");
            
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
            
            StringAssert.AreEqualIgnoringCase(dbUser.Email, responseUser.Email);
            StringAssert.AreEqualIgnoringCase(dbUser.Id, responseUser.Id);
            StringAssert.AreEqualIgnoringCase(dbUser.UserName, responseUser.Username);
            Assert.AreEqual(dbUser.Roles.Count, responseUser.Roles.Count);
            CollectionAssert.AreEquivalent(dbUser.Roles, responseUser.Roles);
        }

        [Test]
        public async Task AddNewRole()
        {
            var factory = CustomWebApplicationFactory<Startup>.CreateFactoryWithAdmin();
            var scope = factory.Services.CreateScope();
            var client = factory.CreateClientWithTestAuth();
            UserManager userManager = scope.ServiceProvider.GetRequiredService<UserManager>();

            var dbUser = (await userManager.Load("susi"))!;
            Assert.NotNull(dbUser);
            dbUser.Email = "susi.neu@example.com";
            dbUser.UserName = "susi.neu";
            dbUser.Roles.Add("NewRole");
            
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
            
            StringAssert.AreEqualIgnoringCase(dbUser.Email, responseUser.Email);
            StringAssert.AreEqualIgnoringCase(dbUser.Id, responseUser.Id);
            StringAssert.AreEqualIgnoringCase(dbUser.UserName, responseUser.Username);
            Assert.AreEqual(dbUser.Roles.Count, responseUser.Roles.Count);
            CollectionAssert.AreEquivalent(dbUser.Roles, responseUser.Roles);
        }

        [Test]
        public async Task RemoveRole()
        {
            var factory = CustomWebApplicationFactory<Startup>.CreateFactoryWithAdmin();
            var scope = factory.Services.CreateScope();
            var client = factory.CreateClientWithTestAuth();
            UserManager userManager = scope.ServiceProvider.GetRequiredService<UserManager>();

            var dbUser = (await userManager.Load("admin"))!;
            Assert.NotNull(dbUser);
            dbUser.Roles.Remove("Admin");
            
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
            StringAssert.AreEqualIgnoringCase(dbUser.Id, responseUser.Id);
            Assert.AreEqual(dbUser.Roles.Count, responseUser.Roles.Count);
            CollectionAssert.AreEquivalent(dbUser.Roles, responseUser.Roles);
        }

        [Test]
        public async Task UpdatePassword()
        {
            var factory = CustomWebApplicationFactory<Startup>.CreateFactoryWithAdmin();
            var scope = factory.Services.CreateScope();
            var client = factory.CreateClientWithTestAuth();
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
            StringAssert.AreEqualIgnoringCase(dbUser.Id, responseUser.Id);
            await userManager.Reload(dbUser); // reloading user from dbcontext
            Assert.IsTrue(await userManager.CheckPasswordAsync(dbUser, dtoUser.Password));
        }

        [Test]
        public async Task UpdateUserWithExistingUsername()
        {
            var factory = CustomWebApplicationFactory<Startup>.CreateFactoryWithAdmin();
            var scope = factory.Services.CreateScope();
            var client = factory.CreateClientWithTestAuth();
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
            var factory = CustomWebApplicationFactory<Startup>.CreateFactoryWithAdmin();
            var scope = factory.Services.CreateScope();
            var client = factory.CreateClientWithTestAuth();
            UserManager userManager = scope.ServiceProvider.GetRequiredService<UserManager>();

            var dbUser = (await userManager.Load("susi"))!;
            Assert.NotNull(dbUser);
            dbUser.Email = "susi.neu@example.com";
            dbUser.UserName = "susi.neu";
            var userId = "user-id-susi-2000";
            
            var userJson = new StringContent(
                JsonConvert.SerializeObject(dbUser),
                Encoding.UTF8,
                "application/json");

            var response = await client.PutAsync($"/api/user/{userId}", userJson);
            Assert.AreEqual(HttpStatusCode.NotFound, response.StatusCode);
        }

        [Test]
        public async Task CreateUserWithoutRole()
        {
            var factory = CustomWebApplicationFactory<Startup>.CreateFactoryWithAdmin();
            var scope = factory.Services.CreateScope();
            var client = factory.CreateClientWithTestAuth();
            UserManager userManager = scope.ServiceProvider.GetRequiredService<UserManager>();
            
            var user = new UserDTO
            {
                Email = "new@example.com",
                Password = "Test1234!",
                Username = "newUser"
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
            StringAssert.AreEqualIgnoringCase(user.Username, responseUser.Username);
            StringAssert.AreEqualIgnoringCase(user.Email, responseUser.Email);
            Assert.AreEqual(0, responseUser.Roles.Count);
            Assert.AreEqual(0, responseUser.Products.Count);
            CollectionAssert.AreEquivalent(user.Roles, responseUser.Roles);
        }
        
        [Test]
        public async Task CreateUserWithAdminRole()
        {
            var factory = CustomWebApplicationFactory<Startup>.CreateFactoryWithAdmin();
            var scope = factory.Services.CreateScope();
            var client = factory.CreateClientWithTestAuth();
            UserManager userManager = scope.ServiceProvider.GetRequiredService<UserManager>();
            
            var user = new UserDTO
            {
                Email = "new@example.com",
                Password = "Test1234!",
                Username = "newUser",
                Roles = new List<string> {"Admin"}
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
            StringAssert.AreEqualIgnoringCase(user.Username, responseUser.Username);
            StringAssert.AreEqualIgnoringCase(user.Email, responseUser.Email);
            Assert.AreEqual(1, responseUser.Roles.Count);
            Assert.AreEqual(0, responseUser.Products.Count);
            CollectionAssert.AreEquivalent(user.Roles, responseUser.Roles);
            User dbUser = (await userManager.LoadById(responseUser.Id!))!;
            Assert.NotNull(dbUser);
            Assert.IsTrue(await userManager.CheckPasswordAsync(dbUser, user.Password));
        }
        
        [Test]
        public async Task CreateUserWithoutPassword()
        {
            var factory = CustomWebApplicationFactory<Startup>.CreateFactoryWithAdmin();
            var scope = factory.Services.CreateScope();
            var client = factory.CreateClientWithTestAuth();
            UserManager userManager = scope.ServiceProvider.GetRequiredService<UserManager>();
            
            var user = new UserDTO
            {
                Email = "new@example.com",
                Username = "newUser",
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
            StringAssert.AreEqualIgnoringCase(user.Username, responseUser.Username);
            StringAssert.AreEqualIgnoringCase(user.Email, responseUser.Email);
            Assert.AreEqual(0, responseUser.Roles.Count);
            Assert.AreEqual(0, responseUser.Products.Count);
            CollectionAssert.AreEquivalent(user.Roles, responseUser.Roles);
            var dbUser = (await userManager.LoadById(responseUser.Id!))!;
            Assert.NotNull(dbUser);
            Assert.IsFalse(await userManager.CheckPasswordAsync(dbUser, null));
        }
        
        [Test]
        public async Task CreateUserWithExistingUsername()
        {
            var factory = CustomWebApplicationFactory<Startup>.CreateFactoryWithAdmin();
            var scope = factory.Services.CreateScope();
            var client = factory.CreateClientWithTestAuth();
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
            var factory = CustomWebApplicationFactory<Startup>.CreateFactoryWithAdmin();
            var scope = factory.Services.CreateScope();
            var client = factory.CreateClientWithTestAuth();
            UserManager userManager = scope.ServiceProvider.GetRequiredService<UserManager>();
            string userId = "user-id-franz";

            var response = await client.DeleteAsync($"/api/user/{userId}");
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.IsFalse(await userManager.Exists("franz"));
        }
        
        [Test]
        public async Task RemoveNotExistingUser()
        {
            var factory = CustomWebApplicationFactory<Startup>.CreateFactoryWithAdmin();
            var client = factory.CreateClientWithTestAuth();
            string userId = "user-id-franz200";

            var response = await client.DeleteAsync($"/api/user/{userId}");
            Assert.AreEqual(HttpStatusCode.NotFound, response.StatusCode);
        }
    }
}