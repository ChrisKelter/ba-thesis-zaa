using System.Collections.Generic;
using System.Threading.Tasks;
using Auth;
using Management.Data.Manager;
using Management.Data.Model;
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

            //check values of 'susi' user
            userName = "susi";
            var susi = (await _userManager.Load(userName))!;
            Assert.NotNull(susi, $"The loaded user '{userName}' should not be null");
            StringAssert.AreEqualIgnoringCase("susi", susi.UserName);
            StringAssert.AreEqualIgnoringCase("SUSI", susi.NormalizedUserName);
            StringAssert.AreEqualIgnoringCase("susi@example.com", susi.Email);

            //check values of 'franz' user
            userName = "franz";
            var franz = (await _userManager.Load(userName))!;
            Assert.NotNull(franz, $"The loaded user '{userName}' should not be null");
            StringAssert.AreEqualIgnoringCase("franz", franz.UserName);
            StringAssert.AreEqualIgnoringCase("FRANZ", franz.NormalizedUserName);
            StringAssert.AreEqualIgnoringCase("franz@example.com", franz.Email);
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

            users = await _userManager.All();
            exists = await _userManager.Exists("user10");
            Assert.IsTrue(exists);
            Assert.AreEqual(4, users.Count);
        }

        [Test]
        public async Task UpdateUser()
        {
            var susi = (await _userManager.Load("susi"))!;
            Assert.NotNull(susi);
            StringAssert.AreEqualIgnoringCase("susi@example.com", susi.Email);
            StringAssert.AreEqualIgnoringCase("susi", susi.UserName);

            susi.Email = "susi.neu@example.com";
            susi.UserName = "susi.neu";
            var updated = (await _userManager.Save(susi))!;
            Assert.NotNull(updated);
            StringAssert.AreEqualIgnoringCase("susi.neu@example.com", updated.Email);
            StringAssert.AreEqualIgnoringCase("susi.neu", updated.UserName);

            var loaded = (await _userManager.Load("susi.neu"))!;
            Assert.NotNull(updated);
        }
        

        [Test]
        public async Task UpdatePassword()
        {
            var susi = (await _userManager.Load("susi"))!;
            Assert.NotNull(susi);
            string password = "test1234!";
            var updated = (await _userManager.Save(susi, password))!;
            Assert.NotNull(updated);
            Assert.NotNull(updated.PasswordHash);
            Assert.IsNotEmpty(updated.PasswordHash);
            Assert.IsTrue(await _userManager.CheckPasswordAsync(updated, password));
        }

        [Test]
        public async Task RemoveUser()
        {
            var franz = (await _userManager.Load("franz"))!;
            Assert.NotNull(franz);
            await _userManager.Remove(franz);
            var loadedAfterRemove = (await _userManager.Load("franz"))!;
            Assert.Null(loadedAfterRemove);
        }

        [Test]
        public async Task UserExists()
        {
            var resultAdmin = await _userManager.Exists("admin");
            var resultNils = await _userManager.Exists("nils");

            var susi = (await _userManager.Load("susi"))!;
            var klaus = new User()
            {
                Id = "hallo",
                UserName = "gamer10002",
                Email = "klaus@fake.com",
            };
            var resultSusi = await _userManager.Exists(susi);
            var resultKlaus = await _userManager.Exists(klaus);
            
            Assert.IsTrue(resultAdmin);
            Assert.IsTrue(resultSusi);
            Assert.IsFalse(resultNils);
            Assert.IsFalse(resultKlaus);
        }
    }
}