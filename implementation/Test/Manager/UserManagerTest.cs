using System.Collections.Generic;
using System.Threading.Tasks;
using Auth;
using Management.Data.Manager;
using Management.Data.Model;
using Microsoft.AspNetCore.Connections;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using NUnit.Framework;

namespace Test.Manager
{
    public class UserManagerTest
    {
        private UserManager _userManager = null!;
        private WebApplicationFactory<Startup>? _factory;


        [SetUp]
        public void SetupTest()
        {
            _factory = new CustomWebApplicationFactory<Startup>();
            var scope = _factory.Services.CreateScope();
            _userManager = scope.ServiceProvider.GetRequiredService<UserManager>();
        }

        [TearDown]
        public void TearDownTest()
        {
            _factory?.Dispose();
            _factory = null;
        }
        
        [Test]
        public async Task Initialisation()
        {
            var users = await _userManager.All();
            Assert.AreEqual(3, users.Count, "There should just be 3 product stored.");
            
            //check values of 'admin' user
            var userName = "admin";
            var admin = (await _userManager.Load(userName))!;
            Assert.NotNull(admin, $"The loaded user '{userName}' should not be null");
            StringAssert.AreEqualIgnoringCase("admin", admin.UserName);
            StringAssert.AreEqualIgnoringCase("ADMIN", admin.NormalizedUserName);
            StringAssert.AreEqualIgnoringCase("admin@example.com", admin.Email); 
            Assert.AreEqual(1, admin.Roles.Count);
            CollectionAssert.Contains(admin.Roles, "Admin");
            
            //check values of 'susi' user
            userName = "susi";
            var susi = (await _userManager.Load(userName))!;
            Assert.NotNull(susi, $"The loaded user '{userName}' should not be null");
            StringAssert.AreEqualIgnoringCase("susi", susi.UserName);
            StringAssert.AreEqualIgnoringCase("SUSI", susi.NormalizedUserName);
            StringAssert.AreEqualIgnoringCase("susi@example.com", susi.Email);
            Assert.AreEqual(0, susi.Roles.Count);
            
            //check values of 'franz' user
            userName = "franz";
            var franz = (await _userManager.Load(userName))!;
            Assert.NotNull(franz, $"The loaded user '{userName}' should not be null");
            StringAssert.AreEqualIgnoringCase("franz", franz.UserName);
            StringAssert.AreEqualIgnoringCase("FRANZ", franz.NormalizedUserName);
            StringAssert.AreEqualIgnoringCase("franz@example.com", franz.Email);
            Assert.AreEqual(0, franz.Roles.Count);
        }

        [Test]
        public async Task AddUserWithoutRole()
        {
            var newUser = new User
            {
                UserName = "user10",
                Email = "user10@example.com"
            };

            string password = "1Passwd!";
            var users = await _userManager.All();
            var exists = await _userManager.Exists(newUser.UserName);
            Assert.IsFalse(exists);
            Assert.AreEqual(3, users.Count);
            var stored = await _userManager.Save(newUser, password);
            Assert.NotNull(stored);
            
            var loaded = await _userManager.Load(newUser.UserName);
            // Attributes check
            StringAssert.AreEqualIgnoringCase(loaded?.Id, stored?.Id);
            StringAssert.AreEqualIgnoringCase("user10", stored?.UserName);
            StringAssert.AreEqualIgnoringCase("user10@example.com", stored?.Email);
            Assert.NotNull(stored?.Id);
            Assert.IsTrue(stored?.Id.Length > 0, "The length of id of the new created user should be greater than 0");
            Assert.IsNotEmpty(stored?.PasswordHash);
            Assert.IsTrue(await _userManager.CheckPasswordAsync(stored!, password));
            Assert.AreEqual(0, stored?.Roles.Count);

            users = await _userManager.All();
            exists = await _userManager.Exists("user10");
            Assert.IsTrue(exists);
            Assert.AreEqual(4, users.Count);
        }
        
        [Test]
        public async Task AddUserWithoutPassword()
        {
            var newUser = new User
            {
                UserName = "user10",
                Email = "user10@example.com"
            };
            
            var users = await _userManager.All();
            var exists = await _userManager.Exists(newUser.UserName);
            Assert.IsFalse(exists);
            Assert.AreEqual(3, users.Count);
            var stored = await _userManager.Save(newUser);
            Assert.NotNull(stored);
            
            var loaded = await _userManager.Load(newUser.UserName);
            // Attributes check
            StringAssert.AreEqualIgnoringCase(loaded?.Id, stored?.Id);
            StringAssert.AreEqualIgnoringCase("user10", stored?.UserName);
            StringAssert.AreEqualIgnoringCase("user10@example.com", stored?.Email);
            Assert.NotNull(stored?.Id);
            Assert.IsTrue(stored?.Id.Length > 0, "The length of id of the new created user should be greater than 0");
            Assert.IsNull(stored?.PasswordHash);
            Assert.AreEqual(0, stored?.Roles.Count);

            users = await _userManager.All();
            exists = await _userManager.Exists("user10");
            Assert.IsTrue(exists);
            Assert.AreEqual(4, users.Count);
        }
        
        [Test]
        public async Task AddUserWithAdminRole()
        {
            var newUser = new User
            {
                UserName = "user10",
                Email = "user10@example.com",
                Roles = new List<string>(){"Admin"}
            };
            string password = "1Passwd!";
            
            var users = await _userManager.All();
            var exists = await _userManager.Exists(newUser.UserName);
            Assert.IsFalse(exists);
            Assert.AreEqual(3, users.Count);
            var stored = await _userManager.Save(newUser, password);
            Assert.NotNull(stored);
            
            var loaded = await _userManager.Load(newUser.UserName);
            // Attributes check
            StringAssert.AreEqualIgnoringCase(loaded?.Id, stored?.Id);
            StringAssert.AreEqualIgnoringCase("user10", stored?.UserName);
            StringAssert.AreEqualIgnoringCase("user10@example.com", stored?.Email);
            Assert.NotNull(stored?.Id);
            Assert.IsTrue(stored?.Id.Length > 0, "The length of id of the new created user should be greater than 0");
            Assert.NotNull(stored?.PasswordHash);
            Assert.IsTrue(await _userManager.CheckPasswordAsync(stored!, password));
            Assert.AreEqual(1, stored?.Roles.Count);
            CollectionAssert.Contains(stored?.Roles, "Admin");
            
            users = await _userManager.All();
            exists = await _userManager.Exists("user10");
            Assert.IsTrue(exists);
            Assert.AreEqual(4, users.Count);
        }
        
        [Test]
        public async Task AddUserWithNewRole()
        {
            var newUser = new User
            {
                UserName = "user10",
                Email = "user10@example.com",
                Roles = new List<string>(){"NewRole"}
            };
            string password = "1Passwd!";

            var users = await _userManager.All();
            var exists = await _userManager.Exists(newUser.UserName);
            Assert.IsFalse(exists);
            Assert.AreEqual(3, users.Count);
            var stored = await _userManager.Save(newUser, password);
            Assert.NotNull(stored);

            var loaded = await _userManager.Load(newUser.UserName);
            // Attributes check
            StringAssert.AreEqualIgnoringCase(loaded?.Id, stored?.Id);
            StringAssert.AreEqualIgnoringCase("user10", stored?.UserName);
            StringAssert.AreEqualIgnoringCase("user10@example.com", stored?.Email);
            Assert.NotNull(stored?.Id);
            Assert.IsTrue(stored?.Id.Length > 0, "The length of id of the new created user should be greater than 0");
            Assert.AreEqual(1, stored?.Roles.Count);
            Assert.IsNotEmpty(stored?.PasswordHash);
            Assert.IsTrue(await _userManager.CheckPasswordAsync(stored!, password));
            CollectionAssert.Contains(stored?.Roles, "NewRole");
            
            users = await _userManager.All();
            exists = await _userManager.Exists("user10");
            Assert.IsTrue(exists);
            Assert.AreEqual(4, users.Count);
        }
    }
}