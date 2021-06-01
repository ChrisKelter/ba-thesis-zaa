using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Auth;
using Management.Controllers.DTO;
using Management.Data.Manager;
using Management.Data.Model;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using NUnit.Framework;
using OpenIddict.Abstractions;
using Test.Manager;

namespace Test.Integration.Manager
{
    public class UserManagerTest
    {
        private WebApplicationFactory<Startup>? _factory;
        private IServiceScope? _scope;

        private UserManager _userManager = null!;


        [SetUp]
        public void SetupTest()
        {
            _factory = new CustomWebApplicationFactory<Startup>();
            _scope = _factory.Services.CreateScope();
            _userManager = _scope.ServiceProvider.GetRequiredService<UserManager>();
        }

        [TearDown]
        public void TearDownTest()
        {
            _scope?.Dispose();
            _scope = null;

            _factory?.Dispose();
            _factory = null;
        }

        [Test]
        public async Task Initialisation()
        {
            var users = await _userManager.All();
            Assert.AreEqual(3, users.Count);

            //check values of 'admin' user
            var userName = "admin";
            var admin = (await _userManager.Load(userName))!;
            Assert.NotNull(admin);
            StringAssert.AreEqualIgnoringCase("admin", admin.UserName);
            StringAssert.AreEqualIgnoringCase("ADMIN", admin.NormalizedUserName);
            StringAssert.AreEqualIgnoringCase("admin@example.com", admin.Email);
            StringAssert.AreEqualIgnoringCase("Admin", admin.FirstName);
            StringAssert.AreEqualIgnoringCase("Istrator", admin.LastName);
            Assert.Null(admin.CreateObjectUser);
            Assert.Null(admin.UpdateObjectUser);
            Assert.NotNull(admin.CreateObjectDateTime);
            Assert.NotNull(admin.UpdateObjectDateTime);

            //check values of 'susi' user
            userName = "susi";
            var susi = (await _userManager.Load(userName))!;
            Assert.NotNull(susi);
            StringAssert.AreEqualIgnoringCase("susi", susi.UserName);
            StringAssert.AreEqualIgnoringCase("SUSI", susi.NormalizedUserName);
            StringAssert.AreEqualIgnoringCase("susi@example.com", susi.Email);
            StringAssert.AreEqualIgnoringCase("Susi", susi.FirstName);
            StringAssert.AreEqualIgnoringCase("Kaufgern", susi.LastName);
            Assert.NotNull(susi.CreateObjectUser);
            Assert.NotNull(susi.UpdateObjectUser);
            Assert.AreEqual(susi.CreateObjectUser, admin);
            Assert.AreEqual(susi.UpdateObjectUser, admin);
            Assert.NotNull(susi.CreateObjectDateTime);
            Assert.NotNull(susi.UpdateObjectDateTime);

            //check values of 'franz' user
            userName = "franz";
            var franz = (await _userManager.Load(userName))!;
            Assert.NotNull(franz, $"The loaded user '{userName}' should not be null");
            StringAssert.AreEqualIgnoringCase("franz", franz.UserName);
            StringAssert.AreEqualIgnoringCase("FRANZ", franz.NormalizedUserName);
            StringAssert.AreEqualIgnoringCase("franz@example.com", franz.Email);
            StringAssert.AreEqualIgnoringCase("Franz", franz.FirstName);
            StringAssert.AreEqualIgnoringCase("Supergau", franz.LastName);
            Assert.NotNull(franz.CreateObjectUser);
            Assert.NotNull(franz.UpdateObjectUser);
            Assert.AreEqual(franz.CreateObjectUser, admin);
            Assert.AreEqual(franz.UpdateObjectUser, admin);
            Assert.NotNull(franz.CreateObjectDateTime);
            Assert.NotNull(franz.UpdateObjectDateTime);
        }

        [Test]
        public async Task AddUserWithPassword()
        {
            var adminUser = (await _userManager.Load("admin"))!;
            Assert.NotNull(adminUser);

            string password = "1Passwd!";
            var newUser = new User
            {
                UserName = "user10",
                Email = "user10@example.com",
                FirstName = "New",
                LastName = "User 10",
                CreateObjectUser = adminUser,
                UpdateObjectUser = adminUser
            };

            var users = await _userManager.All();
            var exists = await _userManager.Exists(newUser.UserName);
            Assert.IsFalse(exists);
            Assert.AreEqual(3, users.Count);

            var stored = await _userManager.Save(newUser, password);
            Assert.NotNull(stored);


            var loadedStored = (await _userManager.Load(newUser.UserName))!;
            // Attributes check
            Assert.IsFalse(String.IsNullOrEmpty(loadedStored.Id));
            StringAssert.AreEqualIgnoringCase("user10", loadedStored.UserName);
            StringAssert.AreEqualIgnoringCase("user10@example.com", loadedStored.Email);
            StringAssert.AreEqualIgnoringCase("New", loadedStored.FirstName);
            StringAssert.AreEqualIgnoringCase("user 10", loadedStored.LastName);
            Assert.AreEqual(adminUser, loadedStored.CreateObjectUser);
            Assert.AreEqual(adminUser, loadedStored.UpdateObjectUser);
            Assert.NotNull(loadedStored.CreateObjectDateTime);
            Assert.NotNull(loadedStored.UpdateObjectDateTime);
            Assert.IsFalse(String.IsNullOrEmpty(loadedStored.PasswordHash));
            Assert.IsTrue(await _userManager.CheckPasswordAsync(loadedStored, password));

            users = await _userManager.All();
            exists = await _userManager.Exists("user10");
            Assert.IsTrue(exists);
            Assert.AreEqual(4, users.Count);
        }

        [Test]
        public async Task AddUserWithoutPassword()
        {
            var adminUser = (await _userManager.Load("admin"))!;
            Assert.NotNull(adminUser);

            var newUser = new User
            {
                UserName = "user10",
                Email = "user10@example.com",
                FirstName = "New",
                LastName = "User 10",
                CreateObjectUser = adminUser,
                UpdateObjectUser = adminUser
            };

            var users = await _userManager.All();
            var exists = await _userManager.Exists(newUser.UserName);
            Assert.IsFalse(exists);
            Assert.AreEqual(3, users.Count);

            var stored = (await _userManager.Save(newUser))!;
            Assert.NotNull(stored);

            var loadedStored = (await _userManager.Load(newUser.UserName))!;
            // Attributes check
            Assert.IsFalse(String.IsNullOrEmpty(loadedStored.Id));
            StringAssert.AreEqualIgnoringCase("user10", stored.UserName);
            StringAssert.AreEqualIgnoringCase("user10@example.com", stored.Email);
            StringAssert.AreEqualIgnoringCase("New", loadedStored.FirstName);
            StringAssert.AreEqualIgnoringCase("user 10", loadedStored.LastName);
            Assert.AreEqual(adminUser, loadedStored.CreateObjectUser);
            Assert.AreEqual(adminUser, loadedStored.UpdateObjectUser);
            Assert.NotNull(loadedStored.CreateObjectDateTime);
            Assert.NotNull(loadedStored.UpdateObjectDateTime);
            Assert.IsNull(stored.PasswordHash);

            users = await _userManager.All();
            exists = await _userManager.Exists("user10");
            Assert.IsTrue(exists);
            Assert.AreEqual(4, users.Count);
        }

        [Test]
        public async Task AddUserWithExistingUsername()
        {
            var adminUser = (await _userManager.Load("admin"))!;
            Assert.NotNull(adminUser);

            var franzUser = (await _userManager.Load("franz"))!;
            Assert.NotNull(franzUser);

            var newUser = new User
            {
                UserName = "susi",
                Email = "new.susi@example.com",
                FirstName = "New",
                LastName = "Susi",
                CreateObjectUser = franzUser,
                UpdateObjectUser = franzUser
            };

            var users = await _userManager.All();
            var exists = await _userManager.Exists(newUser.UserName);
            Assert.IsTrue(exists);
            Assert.AreEqual(3, users.Count);

            var stored = (await _userManager.Save(newUser))!;
            Assert.IsNull(stored);

            var loadedAfterStore = (await _userManager.Load(newUser.UserName))!;
            // Attributes check
            StringAssert.AreEqualIgnoringCase("user-id-susi", loadedAfterStore.Id);
            StringAssert.AreEqualIgnoringCase("susi", loadedAfterStore.UserName);
            StringAssert.AreEqualIgnoringCase("susi@example.com", loadedAfterStore.Email);
            StringAssert.AreEqualIgnoringCase("Susi", loadedAfterStore.FirstName);
            StringAssert.AreEqualIgnoringCase("Kaufgern", loadedAfterStore.LastName);
            Assert.AreEqual(adminUser, loadedAfterStore.CreateObjectUser);
            Assert.AreEqual(adminUser, loadedAfterStore.UpdateObjectUser);
            Assert.NotNull(loadedAfterStore.CreateObjectDateTime);
            Assert.NotNull(loadedAfterStore.UpdateObjectDateTime);
            Assert.IsNotEmpty(loadedAfterStore.PasswordHash);

            users = await _userManager.All();
            Assert.AreEqual(3, users.Count);
        }

        [Test]
        public async Task UpdateUser()
        {
            var franzUser = (await _userManager.Load("franz"))!;
            Assert.NotNull(franzUser);

            var susi = (await _userManager.Load("susi"))!;
            Assert.NotNull(susi);
            StringAssert.AreEqualIgnoringCase("susi@example.com", susi.Email);
            StringAssert.AreEqualIgnoringCase("susi", susi.UserName);

            susi.Email = "susi.neu@example.com";
            susi.UserName = "susi.neu";
            susi.FirstName = "Susan";
            susi.LastName = "Newman";
            susi.UpdateObjectUser = franzUser;
            var updated = (await _userManager.Save(susi))!;
            await _userManager.Reload(updated);
            Assert.NotNull(updated);

            StringAssert.AreEqualIgnoringCase("susi.neu@example.com", updated.Email);
            StringAssert.AreEqualIgnoringCase("susi.neu", updated.UserName);
            StringAssert.AreEqualIgnoringCase("Susan", updated.FirstName);
            StringAssert.AreEqualIgnoringCase("Newman", updated.LastName);
            Assert.AreEqual(franzUser, updated.UpdateObjectUser);

            var loaded = (await _userManager.Load("susi.neu"))!;
            Assert.NotNull(loaded);
        }


        [Test]
        public async Task UpdatePassword()
        {
            var susi = (await _userManager.Load("susi"))!;
            Assert.NotNull(susi);

            string password = "test1234!";
            var updated = (await _userManager.Save(susi, password))!;
            await _userManager.Reload(updated);

            Assert.NotNull(updated);
            Assert.IsFalse(String.IsNullOrEmpty(updated.PasswordHash));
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

        [Test]
        public async Task LoadPagedDesc()
        {
            var pagingDto = new PagingRequestDTO
            {
                PageNumber = 1,
                PageSize = 5,
                SortOrder = "desc"
            };

            var usersDesc = (await _userManager.LoadPaged(pagingDto))!;
            Assert.NotNull(usersDesc);
            Assert.AreEqual(3, usersDesc.Count);

            var user1 = usersDesc[0];
            Assert.NotNull(user1);
            var user2 = usersDesc[1];
            Assert.NotNull(user2);
            var user3 = usersDesc[2];
            Assert.NotNull(user3);

            StringAssert.AreEqualIgnoringCase("user-id-susi", user1.Id);
            StringAssert.AreEqualIgnoringCase("user-id-franz", user2.Id);
            StringAssert.AreEqualIgnoringCase("user-id-admin", user3.Id);
        }

        [Test]
        public async Task LoadPagedDescFiltered()
        {
            var pagingDto = new PagingRequestDTO
            {
                PageNumber = 1,
                PageSize = 5,
                SortOrder = "desc",
                Filter = "ad"
            };

            var usersDesc = (await _userManager.LoadPaged(pagingDto))!;
            Assert.NotNull(usersDesc);
            Assert.AreEqual(1, usersDesc.Count);

            var admin = usersDesc.First();
            Assert.NotNull(admin);
            StringAssert.AreEqualIgnoringCase("admin", admin.UserName);
        }

        [Test]
        public async Task LoadPagedAsc()
        {
            var pagingDto = new PagingRequestDTO
            {
                PageNumber = 1,
                PageSize = 5,
                SortOrder = "asc"
            };

            var usersAsc = await _userManager.LoadPaged(pagingDto);
            Assert.NotNull(usersAsc);
            Assert.AreEqual(3, usersAsc.Count);

            var user1 = usersAsc[0];
            Assert.NotNull(user1);
            var user2 = usersAsc[1];
            Assert.NotNull(user2);
            var user3 = usersAsc[2];
            Assert.NotNull(user3);

            StringAssert.AreEqualIgnoringCase("user-id-susi", user3.Id);
            StringAssert.AreEqualIgnoringCase("user-id-franz", user2.Id);
            StringAssert.AreEqualIgnoringCase("user-id-admin", user1.Id);
        }

        [Test]
        public async Task LoadPagedAscFiltered()
        {
            var pagingDto = new PagingRequestDTO
            {
                PageNumber = 1,
                PageSize = 5,
                SortOrder = "asc",
                Filter = "ad"
            };

            var usersAsc = (await _userManager.LoadPaged(pagingDto))!;
            Assert.NotNull(usersAsc);
            Assert.AreEqual(1, usersAsc.Count);

            var admin = usersAsc.First();
            Assert.NotNull(admin);
            StringAssert.AreEqualIgnoringCase("admin", admin.UserName);
        }

        [Test]
        public async Task LoadPagedDescOrderBy()
        {
            var pagingDto = new PagingRequestDTO
            {
                PageNumber = 1,
                PageSize = 5,
                OrderBy = "Lastname",
                SortOrder = "desc"
            };

            var usersDesc = (await _userManager.LoadPaged(pagingDto))!;
            Assert.NotNull(usersDesc);
            Assert.AreEqual(3, usersDesc.Count);

            for (int i = 0; i < usersDesc.Count; i++)
            {
                if (i == 0)
                    StringAssert.AreEqualIgnoringCase("Supergau", usersDesc[i].LastName);
                else if (i == 1)
                    StringAssert.AreEqualIgnoringCase("Kaufgern", usersDesc[i].LastName);
                else if (i == 2)
                    StringAssert.AreEqualIgnoringCase("Istrator", usersDesc[i].LastName);
            }
        }

        [Test]
        public async Task LoadPagedAscOrderBy()
        {
            var pagingDto = new PagingRequestDTO
            {
                PageNumber = 1,
                PageSize = 5,
                OrderBy = "Lastname",
                SortOrder = "asc"
            };

            var usersAsc = (await _userManager.LoadPaged(pagingDto))!;
            Assert.NotNull(usersAsc);
            Assert.AreEqual(3, usersAsc.Count);

            for (int i = 0; i < usersAsc.Count; i++)
            {
                if (i == 0)
                    StringAssert.AreEqualIgnoringCase("Istrator", usersAsc[i].LastName);
                else if (i == 1)
                    StringAssert.AreEqualIgnoringCase("Kaufgern", usersAsc[i].LastName);
                else if (i == 2)
                    StringAssert.AreEqualIgnoringCase("Supergau", usersAsc[i].LastName);
            }
        }

        [Test]
        public async Task LoadPagedDescSizeOne()
        {
            var pagingDto = new PagingRequestDTO
            {
                PageNumber = 1,
                PageSize = 1,
                SortOrder = "desc"
            };

            var usersDesc = (await _userManager.LoadPaged(pagingDto))!;
            Assert.NotNull(usersDesc);
            Assert.AreEqual(1, usersDesc.Count);
            StringAssert.AreEqualIgnoringCase("susi", usersDesc.First().UserName);

            pagingDto.PageNumber = 2;
            usersDesc = (await _userManager.LoadPaged(pagingDto))!;
            Assert.NotNull(usersDesc);
            Assert.AreEqual(1, usersDesc.Count);
            StringAssert.AreEqualIgnoringCase("franz", usersDesc.First().UserName);

            pagingDto.PageNumber = 3;
            usersDesc = (await _userManager.LoadPaged(pagingDto))!;
            Assert.NotNull(usersDesc);
            Assert.AreEqual(1, usersDesc.Count);
            StringAssert.AreEqualIgnoringCase("admin", usersDesc.First().UserName);

            pagingDto.PageNumber = 4;
            usersDesc = (await _userManager.LoadPaged(pagingDto))!;
            Assert.NotNull(usersDesc);
            Assert.AreEqual(0, usersDesc.Count);
        }

        [Test]
        public async Task Count()
        {
            var numberOfUsers = await _userManager.Count();
            Assert.NotNull(numberOfUsers);
            Assert.AreEqual(3, numberOfUsers);
        }

        [Test]
        public async Task CountFiltered()
        {
            var numberOfUsersContainingAd = await _userManager.Count("ad");
            Assert.NotNull(numberOfUsersContainingAd);
            Assert.AreEqual(1, numberOfUsersContainingAd);

            var numberOfUsersContainingNothingToFind = await _userManager.Count("NothingToFind");
            Assert.NotNull(numberOfUsersContainingNothingToFind);
            Assert.AreEqual(0, numberOfUsersContainingNothingToFind);
        }

        [Test]
        public async Task AssignedProducts()
        {
            var adminUser = (await _userManager.Load("admin"))!;
            Assert.NotNull(adminUser);
            var produces = (await _userManager.Products(adminUser))!;
            Assert.NotNull(produces);
            Assert.AreEqual(3, produces.Count);
            var productIds = produces.Select(p => p.Id).ToList();
            CollectionAssert.Contains(productIds, "management");
            CollectionAssert.Contains(productIds, "product-test-id");
            CollectionAssert.Contains(productIds, "product-test-2-id");
        }

        [Test]
        public async Task AssignedProductsNotExistingUser()
        {
            var user = new User
            {
                UserName = "notExisting",
                FirstName = "Not",
                LastName = "Existing",
                NormalizedUserName = "NOTEXISTING"
            };

            var products = (await _userManager.Products(user))!;
            CollectionAssert.IsEmpty(products);
        }

        [Test]
        public async Task RemoveProducts()
        {
            var susi = (await _userManager.Load("susi"))!;
            Assert.NotNull(susi);
            var products = (await _userManager.Products(susi))!;
            Assert.NotNull(products);
            Assert.AreEqual(2, products.Count);

            var saved = await _userManager.RemoveProducts(susi);
            Assert.NotNull(saved);
            var productsAfterRemove = (await _userManager.Products(susi))!;
            Assert.NotNull(productsAfterRemove);
            CollectionAssert.IsEmpty(productsAfterRemove);
        }

        [Test]
        public async Task RemoveProductsNotExistingUser()
        {
            var user = new User
            {
                UserName = "notExisting",
                FirstName = "Not",
                LastName = "Existing",
                NormalizedUserName = "NOTEXISTING"
            };

            var saved = await _userManager.RemoveProducts(user);
            Assert.Null(saved);
        }

        [Test]
        [TestCase("DOMAIN\\WindowsIdentity", true)]
        [TestCase("DOmAIN\\ThisWindowsIdentityDoesNotExist", false)]
        public async Task ExistsByWindowsIdentity(string windowsIdentity, bool expectedResult)
        {
            var exists = await _userManager.ExistsByWindowsIdentity(windowsIdentity);
            Assert.AreEqual(exists, expectedResult);
        }
        
        [Test]
        public async Task ImportUsersFromActiveDirectory()
        {
            var usersCountBeforeImport = await _userManager.Count();
            Assert.AreEqual(3, usersCountBeforeImport);
            
            
            await _userManager.ImportUsersFromActiveDirectory(ActiveDirectoryTestCases.ImportSuccess);
            var usersCount = await _userManager.Count();
            Assert.AreEqual(5, usersCount);

            var user1 = (await _userManager.Load("not-existing-1"))!;
            Assert.NotNull(user1);
            Assert.IsFalse(string.IsNullOrEmpty(user1.Id));
            StringAssert.AreEqualIgnoringCase("not-existing-1", user1.UserName);
            StringAssert.AreEqualIgnoringCase("not 1", user1.FirstName);
            StringAssert.AreEqualIgnoringCase("Existing 1", user1.LastName);
            StringAssert.AreEqualIgnoringCase("not1@existing.com", user1.Email);
            StringAssert.AreEqualIgnoringCase("DOMAIN\\not1", user1.WindowsIdentity);
            CollectionAssert.IsEmpty(user1.Products);
            Assert.Null(user1.UpdateObjectUser);
            Assert.Null(user1.CreateObjectUser);
            Assert.NotNull(user1.UpdateObjectDateTime);
            Assert.NotNull(user1.CreateObjectDateTime);

            var user2 = (await _userManager.Load("not-existing-2"))!;
            Assert.NotNull(user2);
            Assert.IsFalse(string.IsNullOrEmpty(user2.Id));
            StringAssert.AreEqualIgnoringCase("not-existing-2", user2.UserName);
            StringAssert.AreEqualIgnoringCase("not 2", user2.FirstName);
            StringAssert.AreEqualIgnoringCase("Existing 2", user2.LastName);
            StringAssert.AreEqualIgnoringCase("not2@existing.com", user2.Email);
            StringAssert.AreEqualIgnoringCase("DOMAIN\\not2", user2.WindowsIdentity);
            CollectionAssert.IsEmpty(user2.Products);
            Assert.Null(user2.UpdateObjectUser);
            Assert.Null(user2.CreateObjectUser);
            Assert.NotNull(user2.UpdateObjectDateTime);
            Assert.NotNull(user2.CreateObjectDateTime);
            
            // check if the other 3 user also existing:
            Assert.IsTrue(await _userManager.Exists("admin"));
            Assert.IsTrue(await _userManager.Exists("susi"));
            Assert.IsTrue(await _userManager.Exists("franz"));
        }
        
        [Test]
        public async Task ImportUsersFromActiveDirectoryWithWindowsIdentityIsNull()
        {
            var usersCountBeforeImport = await _userManager.Count();
            Assert.AreEqual(3, usersCountBeforeImport);
            
            
            await _userManager.ImportUsersFromActiveDirectory(ActiveDirectoryTestCases.ImportWithWindowsIdentityIsNull);
            var usersCount = await _userManager.Count();
            Assert.AreEqual(4, usersCount);

            var user1 = (await _userManager.Load("not-existing-1"))!;
            Assert.NotNull(user1);
            Assert.IsFalse(string.IsNullOrEmpty(user1.Id));
            StringAssert.AreEqualIgnoringCase("not-existing-1", user1.UserName);
            StringAssert.AreEqualIgnoringCase("not 1", user1.FirstName);
            StringAssert.AreEqualIgnoringCase("Existing 1", user1.LastName);
            StringAssert.AreEqualIgnoringCase("not1@existing.com", user1.Email);
            StringAssert.AreEqualIgnoringCase("DOMAIN\\not1", user1.WindowsIdentity);
            CollectionAssert.IsEmpty(user1.Products);
            Assert.Null(user1.UpdateObjectUser);
            Assert.Null(user1.CreateObjectUser);
            Assert.NotNull(user1.UpdateObjectDateTime);
            Assert.NotNull(user1.CreateObjectDateTime);

            var user2 = (await _userManager.Load("not-existing-2"))!;
            Assert.IsNull(user2);
            Assert.IsFalse(await _userManager.Exists("not-existing-2"));

            // check if the other 3 user also existing:
            Assert.IsTrue(await _userManager.Exists("admin"));
            Assert.IsTrue(await _userManager.Exists("susi"));
            Assert.IsTrue(await _userManager.Exists("franz"));
        }
        
        [Test]
        public async Task ImportUsersFromActiveDirectoryWithExistingUser()
        {
            var usersCountBeforeImport = await _userManager.Count();
            Assert.AreEqual(3, usersCountBeforeImport);
            
            
            await _userManager.ImportUsersFromActiveDirectory(ActiveDirectoryTestCases.ImportWithExistingUsername);
            var usersCount = await _userManager.Count();
            Assert.AreEqual(4, usersCount);

            var user1 = (await _userManager.Load("not-existing-1"))!;
            Assert.NotNull(user1);
            Assert.IsFalse(string.IsNullOrEmpty(user1.Id));
            StringAssert.AreEqualIgnoringCase("not-existing-1", user1.UserName);
            StringAssert.AreEqualIgnoringCase("not 1", user1.FirstName);
            StringAssert.AreEqualIgnoringCase("Existing 1", user1.LastName);
            StringAssert.AreEqualIgnoringCase("not1@existing.com", user1.Email);
            StringAssert.AreEqualIgnoringCase("DOMAIN\\not1", user1.WindowsIdentity);
            CollectionAssert.IsEmpty(user1.Products);
            Assert.Null(user1.UpdateObjectUser);
            Assert.Null(user1.CreateObjectUser);
            Assert.NotNull(user1.UpdateObjectDateTime);
            Assert.NotNull(user1.CreateObjectDateTime);

            var user2 = (await _userManager.Load("not-existing-2"))!;
            Assert.IsNull(user2);
            Assert.IsFalse(await _userManager.Exists("not-existing-2"));

            // check if the other 3 user also existing:
            Assert.IsTrue(await _userManager.Exists("admin"));
            Assert.IsTrue(await _userManager.Exists("susi"));
            Assert.IsTrue(await _userManager.Exists("franz"));
        }

        [Test]
        public async Task ImportUsersFromActiveDirectoryWithExistingWindowsIdentity()
        {
            var usersCountBeforeImport = await _userManager.Count();
            Assert.AreEqual(3, usersCountBeforeImport);

            await _userManager.ImportUsersFromActiveDirectory(ActiveDirectoryTestCases.ImportWithExistingWindowsIdentity);
            var usersCount = await _userManager.Count();
            Assert.AreEqual(4, usersCount);

            var user1 = (await _userManager.Load("not-existing-1"))!;
            Assert.IsNull(user1);
            Assert.IsFalse(await _userManager.Exists("not-existing-1"));

            var user2 = (await _userManager.Load("not-existing-2"))!;
            Assert.NotNull(user2);
            Assert.IsFalse(string.IsNullOrEmpty(user2.Id));
            StringAssert.AreEqualIgnoringCase("not-existing-2", user2.UserName);
            StringAssert.AreEqualIgnoringCase("not 2", user2.FirstName);
            StringAssert.AreEqualIgnoringCase("Existing 2", user2.LastName);
            StringAssert.AreEqualIgnoringCase("not2@existing.com", user2.Email);
            StringAssert.AreEqualIgnoringCase("DOMAIN\\not2", user2.WindowsIdentity);
            CollectionAssert.IsEmpty(user2.Products);
            Assert.Null(user2.UpdateObjectUser);
            Assert.Null(user2.CreateObjectUser);
            Assert.NotNull(user2.UpdateObjectDateTime);
            Assert.NotNull(user2.CreateObjectDateTime);
            
            // check if the other 3 user also existing:
            Assert.IsTrue(await _userManager.Exists("admin"));
            Assert.IsTrue(await _userManager.Exists("susi"));
            Assert.IsTrue(await _userManager.Exists("franz"));
        }

        [Test]
        public async Task UpdateFromActiveDirectory()
        {
            var usersCountBeforeImport = await _userManager.Count();
            Assert.AreEqual(3, usersCountBeforeImport);

            await _userManager.UpdateUsersFromActiveDirectory(ActiveDirectoryTestCases.UpdateSuccess);
            var usersCount = await _userManager.Count();
            Assert.AreEqual(3, usersCount);

            var admin = (await _userManager.Load("admin"))!;
            Assert.NotNull(admin);
            Assert.IsFalse(string.IsNullOrEmpty(admin.Id));
            Assert.AreEqual("user-id-admin", admin.Id);
            StringAssert.AreEqualIgnoringCase("admin", admin.UserName);
            StringAssert.AreEqualIgnoringCase("new admin", admin.FirstName);
            StringAssert.AreEqualIgnoringCase("Theistrator", admin.LastName);
            StringAssert.AreEqualIgnoringCase("new-admin@theistrator.com", admin.Email);
            StringAssert.AreEqualIgnoringCase("DOMAIN\\WindowsIdentity", admin.WindowsIdentity);
            Assert.Null(admin.UpdateObjectUser);
        }
        
        [Test]
        public async Task UpdateFromActiveDirectoryNotExistingUsername()
        {
            var usersCountBeforeImport = await _userManager.Count();
            Assert.AreEqual(3, usersCountBeforeImport);

            await _userManager.UpdateUsersFromActiveDirectory(ActiveDirectoryTestCases.UpdateWithNotExistingUsername);
            var usersCount = await _userManager.Count();
            Assert.AreEqual(3, usersCount);

            var admin = (await _userManager.Load("admin"))!;
            Assert.NotNull(admin);
            Assert.IsFalse(string.IsNullOrEmpty(admin.Id));
            Assert.AreEqual("user-id-admin", admin.Id);
            StringAssert.AreEqualIgnoringCase("admin", admin.UserName);
            StringAssert.AreEqualIgnoringCase("new admin", admin.FirstName);
            StringAssert.AreEqualIgnoringCase("Theistrator", admin.LastName);
            StringAssert.AreEqualIgnoringCase("new-admin@theistrator.com", admin.Email);
            StringAssert.AreEqualIgnoringCase("DOMAIN\\WindowsIdentity", admin.WindowsIdentity);
            Assert.Null(admin.UpdateObjectUser);
            
            Assert.IsFalse(await _userManager.Exists("susi300"));
            Assert.IsTrue(await _userManager.Exists("susi"));
            Assert.IsTrue(await _userManager.Exists("franz"));
            
            var susi = (await _userManager.Load("susi"))!;
            Assert.AreEqual("user-id-susi", susi.Id);
            StringAssert.AreEqualIgnoringCase("susi", susi.UserName);
            StringAssert.AreEqualIgnoringCase("Susi", susi.FirstName);
            StringAssert.AreEqualIgnoringCase("Kaufgern", susi.LastName);
            StringAssert.AreEqualIgnoringCase("susi@example.com", susi.Email);
            Assert.IsNull(susi.WindowsIdentity);
            Assert.AreEqual(admin, susi.UpdateObjectUser);
            
            var franz = (await _userManager.Load("franz"))!;
            Assert.AreEqual("user-id-franz", franz.Id);
            StringAssert.AreEqualIgnoringCase("franz", franz.UserName);
            StringAssert.AreEqualIgnoringCase("Franz", franz.FirstName);
            StringAssert.AreEqualIgnoringCase("Supergau", franz.LastName);
            StringAssert.AreEqualIgnoringCase("franz@example.com", franz.Email);
            Assert.IsNull(franz.WindowsIdentity);
            Assert.AreEqual(admin, franz.UpdateObjectUser);
        }

        [Test]
        public async Task UpdateFromActiveDirectoryDbUserUpdateDateTimeGreater()
        {
            var usersCountBeforeImport = await _userManager.Count();
            Assert.AreEqual(3, usersCountBeforeImport);

            await _userManager.UpdateUsersFromActiveDirectory(ActiveDirectoryTestCases.UpdateWithUpdateDateTimeGreater);
            var usersCount = await _userManager.Count();
            Assert.AreEqual(3, usersCount);

            var admin = (await _userManager.Load("admin"))!;
            Assert.NotNull(admin);
            Assert.IsFalse(string.IsNullOrEmpty(admin.Id));
            Assert.AreEqual("user-id-admin", admin.Id);
            StringAssert.AreEqualIgnoringCase("admin", admin.UserName);
            StringAssert.AreEqualIgnoringCase("Admin", admin.FirstName);
            StringAssert.AreEqualIgnoringCase("Istrator", admin.LastName);
            StringAssert.AreEqualIgnoringCase("admin@example.com", admin.Email);
            StringAssert.AreEqualIgnoringCase("DOMAIN\\WindowsIdentity", admin.WindowsIdentity);
            Assert.Null(admin.UpdateObjectUser);
        }

        [Test]
        public async Task UpdateFromActiveDirectoryWindowsIdentityNotEqual()
        {
            var usersCountBeforeImport = await _userManager.Count();
            Assert.AreEqual(3, usersCountBeforeImport);

            await _userManager.UpdateUsersFromActiveDirectory(ActiveDirectoryTestCases.UpdateWithWindowsIdenityNotEqual);
            var usersCount = await _userManager.Count();
            Assert.AreEqual(3, usersCount);

            var admin = (await _userManager.Load("admin"))!;
            Assert.NotNull(admin);
            Assert.IsFalse(string.IsNullOrEmpty(admin.Id));
            Assert.AreEqual("user-id-admin", admin.Id);
            StringAssert.AreEqualIgnoringCase("admin", admin.UserName);
            StringAssert.AreEqualIgnoringCase("Admin", admin.FirstName);
            StringAssert.AreEqualIgnoringCase("Istrator", admin.LastName);
            StringAssert.AreEqualIgnoringCase("admin@example.com", admin.Email);
            StringAssert.AreEqualIgnoringCase("DOMAIN\\WindowsIdentity", admin.WindowsIdentity);
            Assert.Null(admin.UpdateObjectUser);
        }

        [Test]
        public async Task CurrentUser()
        {
            var claims = new List<Claim>() 
            { 
                new(OpenIddictConstants.Claims.Subject, "user-id-admin"),
            };
            
            var identity = new ClaimsIdentity(claims, "TestAuth");
            var claimsPrincipal = new ClaimsPrincipal(identity);

            var currentUser = (await _userManager.LoadCurrentUser(claimsPrincipal))!;
            Assert.NotNull(currentUser);
            Assert.AreEqual("user-id-admin", currentUser.Id);
            StringAssert.AreEqualIgnoringCase("admin", currentUser.UserName);
            StringAssert.AreEqualIgnoringCase("Admin", currentUser.FirstName);
            StringAssert.AreEqualIgnoringCase("Istrator", currentUser.LastName);
            StringAssert.AreEqualIgnoringCase("admin@example.com", currentUser.Email);
            StringAssert.AreEqualIgnoringCase("DOMAIN\\WindowsIdentity", currentUser.WindowsIdentity);
            Assert.Null(currentUser.UpdateObjectUser);
        }

        [Test]
        public async Task CurrentUserWithNotExistingUsername()
        {
            var claims = new List<Claim>() 
            { 
                new(OpenIddictConstants.Claims.Subject, "user-id-not-existing"),
            };
            
            var identity = new ClaimsIdentity(claims, "TestAuth");
            var claimsPrincipal = new ClaimsPrincipal(identity);

            var currentUser = await _userManager.LoadCurrentUser(claimsPrincipal);
            Assert.IsNull(currentUser);
        }

        [Test]
        public async Task CurrentUserNotContainingSubjectAttribute()
        {
            var identity = new ClaimsIdentity(new List<Claim>(), "TestAuth");
            var claimsPrincipal = new ClaimsPrincipal(identity);

            var currentUser = await _userManager.LoadCurrentUser(claimsPrincipal);
            Assert.IsNull(currentUser);
        }
    }

}