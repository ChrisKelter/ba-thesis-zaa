using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Management;
using Management.Controllers.DTO;
using Management.Data.Manager;
using Management.Data.Model;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using NUnit.Framework;

namespace Test.Manager
{
    public class ProductManagerTest
    {
        private IProductManager _productManager = null!;
        private UserManager<User> _userManager = null!;
        private WebApplicationFactory<Startup>? _factory;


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
        public async Task Initialisation()
        {
            var products = await _productManager.All();
            Assert.AreEqual(2, products.Count, "There should just be 1 product stored.");
            
            //check values of 'management' product
            var managementProduct = (await _productManager.Load("management"))!;
            Assert.NotNull(managementProduct, "Loaded Product with id 'management' should not be null");
            StringAssert.AreEqualIgnoringCase("management", managementProduct.ID);
            StringAssert.AreEqualIgnoringCase("management", managementProduct.Name, "The name of the product with id 'management' should be 'management'");
            Assert.AreEqual(1, managementProduct.RedirectUris.Count, "Product with id 'management' should just have 1 redirect url");
            Assert.Contains(new Uri("https://management.example.com/login"), managementProduct.RedirectUris, "The product with id 'management' should contain the 'https://management.example.com/login' URI");
            Assert.AreEqual(1, managementProduct.Users.Count, "Product with id 'management' should just have 1 user");
            Assert.Contains(new User(){UserName = "admin"}, managementProduct.Users.ToList(), "The product with id 'management' should contain the user with username 'admin'");
            
            //check values of 'product-test-id' product
            var testProduct = (await _productManager.Load("product-test-id"))!;
            Assert.NotNull(testProduct, "Loaded Product with id 'product-test-id' should not be null");
            StringAssert.AreEqualIgnoringCase("product-test-id", testProduct.ID);
            StringAssert.AreEqualIgnoringCase("testProduct", testProduct.Name, "The name of the product with id 'product-test-id' should be 'management'");
            Assert.AreEqual(1, testProduct.RedirectUris.Count, "Product with id 'product-test-id' should just have 2 redirect url");
            Assert.Contains(new Uri("https://example.com/login"), testProduct.RedirectUris, "The product with id 'product-test-id' should contain the 'https://example.com/login' URI");
            Assert.AreEqual(2, testProduct.Users.Count, "Product with id 'product-test-id' should just have 2 users");
            Assert.Contains(new User(){UserName = "admin"}, testProduct.Users.ToList(), "The product with id 'product-test-id' should contain the user with username 'admin'");
            Assert.Contains(new User(){UserName = "susi"}, testProduct.Users.ToList(), "The product with id 'product-test-id' should contain the user with username 'susi'");
        }

        [Test]
        public async Task AddProduct()
        {
            var susi = (await _userManager.FindByNameAsync("susi"))!;
            var rawProduct = new Product()
            {
                ID = "product-test-2",
                Name = "Product 2",
                RedirectUris = new List<Uri> {new("https://2.example.com/login")},
                Users = new HashSet<User> {susi}
            };

            var storedProduct = await _productManager.Save(rawProduct);
            Assert.NotNull(storedProduct, "The new stored product with id 'product-test-2' should not be null");
            StringAssert.AreEqualIgnoringCase("product-test-2", storedProduct?.ID, "The id of the new created product should be 'product-test-2'");
            StringAssert.AreEqualIgnoringCase("Product 2", storedProduct?.Name, "The name of the new created Product with the id 'product-test-2' should be 'Product 2'");
            if (storedProduct is not null)
            {
                Assert.AreEqual(1, storedProduct.RedirectUris.Count,
                    "The new created product with id 'product-test-2' should have 1 redirect uri");
                Assert.Contains(new Uri("https://2.example.com/login"), storedProduct.RedirectUris,
                    "The new created product with id 'product-test-2' should contain the uri 'https://2.example.com/login'");
                Assert.AreEqual(1, storedProduct.Users.Count,
                    "The new created product with id 'product-test-2' should be assigned to one user");
                Assert.Contains(susi, storedProduct.Users.ToList(),
                    "The new created product with id 'product-test-2' should be assigned to the user with username 'susi'");
            }
        }

        [Test]
        public async Task UpdateProduct()
        {
            var product = (await _productManager.Load("product-test-id"))!;
            Assert.NotNull(product, "The product with id 'product-test-id' to change should not be null!");
            product.Name = "Product 33";
            product.Users.Remove(new User() {UserName = "susi"});
            product.RedirectUris.Add(new Uri("http://example.com/login"));
            var stored = (await _productManager.Save(product))!;
            Assert.NotNull(product, "The updated product with id 'product-test-id' should not be null!");
            StringAssert.AreEqualIgnoringCase("Product 33", stored.Name,
                "The updated product with id 'product-test-id' should have the new name 'Product 33'");
            Assert.AreEqual(2, stored.RedirectUris.Count,
                "The updated product with id 'product-test-id' should now have 2 uris");
            Assert.Contains(new Uri("https://example.com/login"), stored.RedirectUris, "The updated product with id 'product-test-id' should have the old uri 'https://example.com/login'");
            Assert.Contains(new Uri("http://example.com/login"), stored.RedirectUris, "The updated product with id 'product-test-id' should have the new uri 'http://example.com/login'");
            Assert.AreEqual(1, stored.Users.Count, "The updated product with id 'product-test-id' should now have just 1 user");
            Assert.Contains(new User(){UserName = "admin"}, stored.Users.ToList(), "The updated product with the id 'product-test-id' should contain the user with username 'admin'");
            CollectionAssert.DoesNotContain(stored.Users.ToList(), new User(){UserName = "susi"}, "The updated product with id 'product-test-id' should not be assigned to the user with username 'susi'");
        }

        [Test]
        public async Task AddNotExistingUser()
        {
            var product = (await _productManager.Load("product-test-id"))!;
            Assert.NotNull(product, "The product with id 'product-test-id' to change should not be null!");
            product.Users.Add(new User() {UserName = "max"});
            Product stored = (await _productManager.Save(product))!;
            Assert.AreEqual(2, stored.Users.Count, "The updated product 'test-product-id' should have the old 2 users");
            CollectionAssert.DoesNotContain(stored.Users.ToList(), new User(){UserName = "max"}, "the updated test product 'test-product-id' should not have the not existing user 'max'");
        }

        [Test]
        public async Task AddUriToProduct()
        {
            var product = (await _productManager.Load("product-test-id"))!;
            Assert.NotNull(product, "The product with id 'product-test-id' to change should not be null!");
            Assert.AreEqual(1, product.RedirectUris.Count, "The number of Redirect urls of product 'product-test-id' should be 1");
            Assert.Contains(new Uri("https://example.com/login"), product.RedirectUris, "The product 'product-test-id' should contain the uri 'https://example.com/login'");
            product.RedirectUris.Add(new Uri("http://example.com/login"));
            var stored = await _productManager.Save(product);
            Assert.AreEqual(2, product.RedirectUris.Count, "The number of Redirect urls of product 'product-test-id' should be 2");
            Assert.Contains(new Uri("https://example.com/login"), product.RedirectUris, "The product 'product-test-id' should contain the uri 'https://example.com/login'");
            Assert.Contains(new Uri("http://example.com/login"), product.RedirectUris, "The product 'product-test-id' should contain the uri 'http://example.com/login'");
        }

        [Test]
        public async Task AddUserToProduct()
        {
            var admin = (await _userManager.FindByNameAsync("admin"))!;
            var susi = (await _userManager.FindByNameAsync("susi"))!;
            var franz = (await _userManager.FindByNameAsync("franz"))!;
            
            var product = (await _productManager.Load("product-test-id"))!;
            Assert.NotNull(product, "The product with id 'product-test-id' to change should not be null!");
            Assert.AreEqual(2, product.Users.Count, "The product 'project-test-id' should be assigned to 2 users");
            Assert.Contains(admin, product.Users.ToList(), "The product 'product-test-id' should be assigned to user 'admin'");
            Assert.Contains(susi, product.Users.ToList(), "The product 'product-test-id' should be assigned to user 'susi'");
            product.Users.Add(franz);
            var stored = (await _productManager.Save(product))!;
            Assert.AreEqual(3, product.Users.Count, "The product 'project-test-id' should be assigned to 3 users");
            Assert.Contains(admin, stored.Users.ToList(), "The product 'product-test-id' should be assigned to user 'admin'");
            Assert.Contains(susi, stored.Users.ToList(), "The product 'product-test-id' should be assigned to user 'susi'");
            Assert.Contains(franz, stored.Users.ToList(), "The product 'product-test-id' should be assigned to user 'franz'");
        }

        [Test]
        public async Task RemoveUriFromProduct()
        {
            var product = (await _productManager.Load("product-test-id"))!;
            Assert.NotNull(product, "The product with id 'product-test-id' to change should not be null!");
            Assert.AreEqual(1, product.RedirectUris.Count, "The number of Redirect urls of product 'product-test-id' should be 1");
            Assert.Contains(new Uri("https://example.com/login"), product.RedirectUris, "The product 'product-test-id' should contain the uri 'https://example.com/login'");
            product.RedirectUris.Remove(new Uri("https://example.com/login"));
            var stored = await _productManager.Save(product);
            Assert.AreEqual(0, product.RedirectUris.Count, "The number of Redirect urls of product 'product-test-id' should be 0");
            CollectionAssert.DoesNotContain(product.RedirectUris, new Uri("https://example.com/login"), "The product 'product-test-id' should not contain the uri 'https://example.com/login'");
        }
        
        [Test]
        public async Task RemoveUserFromProduct()
        {
            var product = (await _productManager.Load("product-test-id"))!;
            Assert.NotNull(product, "The product with id 'product-test-id' to change should not be null!");
            Assert.AreEqual(2, product.Users.Count, "The product 'project-test-id' should be assigned to 2 users");
            Assert.Contains(new User(){UserName = "admin"}, product.Users.ToList(), "The product 'product-test-id' should be assigned to user 'admin'");
            Assert.Contains(new User(){UserName = "susi"}, product.Users.ToList(), "The product 'product-test-id' should be assigned to user 'susi'");
            product.Users.Remove(new User() {UserName = "susi"});
            var stored = await _productManager.Save(product);
            Assert.AreEqual(1, product.Users.Count, "The product 'project-test-id' should be assigned to 1 users");
            Assert.Contains(new User(){UserName = "admin"}, product.Users.ToList(), "The product 'product-test-id' should be assigned to user 'admin'");
            CollectionAssert.DoesNotContain(product.Users.ToList(), new User(){UserName = "susi"}, "The product 'product-test-id' should be assigned to user 'susi'");
        }

        [Test]
        public async Task RemoveProduct()
        {
            var products = await _productManager.All();
            var product = (await _productManager.Load("product-test-id"))!;
            Assert.NotNull(product, "The product with id 'product-test-id' to change should not be null!");
            Assert.AreEqual(2, products.Count, "The total number of products should be 2");
            await _productManager.Remove(product);
            var deleted = await _productManager.Load("product-test-id");
            var afterDeletedProducts = await _productManager.All();
            Assert.IsNull(deleted, "The loaded product with id 'product-test-id' should be null because it is not existent");
            Assert.AreEqual(1, afterDeletedProducts.Count, "The total number of products should be 1");
        }

        [Test]
        public async Task HasUser()
        {
            var product = (await _productManager.Load("product-test-id"))!;
            Assert.NotNull(product, "The product with id 'product-test-id' to change should not be null!");
            bool hasProduct = await _productManager.HasUser(product, new User() {UserName = "admin"});
            bool hasNotProduct = await _productManager.HasUser(product, new User() {UserName = "franz"});
            Assert.IsTrue(hasProduct, "The product 'product-test-id' should be assigned to the user 'admin'");
            Assert.IsFalse(hasNotProduct, "The product 'product-test-id' should not be assigned to the user 'admin'");
        }

        [Test]
        public async Task LoadPaged()
        {
            var pagingDto = new PagingRequestDTO {PageSize = 1};
            var productPageOne = (await _productManager.LoadPaged(pagingDto))!;
            Assert.AreEqual(1, productPageOne.Count);
            StringAssert.AreEqualIgnoringCase("management", productPageOne.First().Name);

            pagingDto.PageNumber = 2;
            var productPageTwo = (await _productManager.LoadPaged(pagingDto))!;
            Assert.AreEqual(1, productPageTwo.Count);
            StringAssert.AreEqualIgnoringCase("testProduct", productPageTwo.First().Name);

            pagingDto.PageSize = 2;
            pagingDto.PageNumber = 1;
            var productsPageSize2 = (await _productManager.LoadPaged(pagingDto))!;
            Assert.AreEqual(2, productsPageSize2.Count);

            pagingDto.PageNumber = 2;
            var productsPageSize2Empty = (await _productManager.LoadPaged(pagingDto))!;
            CollectionAssert.IsEmpty(productsPageSize2Empty);
        }

        [Test]
        public void PagedDto()
        {
            var pagingDTO = new PagingRequestDTO();
            Assert.NotNull(pagingDTO);
            Assert.AreEqual(1, pagingDTO.PageNumber);
            Assert.AreEqual(5, pagingDTO.PageSize);
            StringAssert.AreEqualIgnoringCase("asc", pagingDTO.SortOrder);
            Assert.Null(pagingDTO.OrderBy);
            Assert.Null(pagingDTO.Filter);

            pagingDTO.PageNumber = 2;
            Assert.AreEqual(2, pagingDTO.PageNumber);
            pagingDTO.PageSize = 0;
            Assert.AreEqual(1, pagingDTO.PageSize);
            pagingDTO.PageSize = 101;
            Assert.AreEqual(100, pagingDTO.PageSize);
            pagingDTO.Filter = "TEST";
            Assert.NotNull(pagingDTO.Filter);
            StringAssert.AreEqualIgnoringCase("TEST", pagingDTO.Filter);
            pagingDTO.OrderBy = "name";
            StringAssert.AreEqualIgnoringCase("name", pagingDTO.OrderBy);
        }

        [Test]
        public async Task LoadPagedFilter()
        {
            var pagingDto = new PagingRequestDTO
            {
                PageNumber = 1,
                PageSize = 5,
                Filter = "nothingToFind"
            };

            var productsEmpty = (await _productManager.LoadPaged(pagingDto))!;
            Assert.NotNull(productsEmpty);
            CollectionAssert.IsEmpty(productsEmpty);

            pagingDto.Filter = "man";
            var products = (await _productManager.LoadPaged(pagingDto))!;
            Assert.NotNull(products);
            Assert.AreEqual(1, products.Count);
            StringAssert.AreEqualIgnoringCase("management", products.First().Name);
        }

        [Test]
        public async Task LoadPagedOrderDesc()
        {
            var pagingDto = new PagingRequestDTO
            {
                PageNumber = 1,
                PageSize = 5,
                SortOrder = "desc"
            };

            var productsDesc = (await _productManager.LoadPaged(pagingDto))!;
            Assert.NotNull(productsDesc);
            Assert.AreEqual(2, productsDesc.Count);

            var product1 = productsDesc[0];
            Assert.NotNull(product1);
            var product2 = productsDesc[1];
            Assert.NotNull(product2);
            
            StringAssert.AreEqualIgnoringCase("product-test-id", product1.ID);
            StringAssert.AreEqualIgnoringCase("management", product2.ID);
        }

        [Test]
        public async Task LoadPagedOrderBy()
        {
            var pagingDto = new PagingRequestDTO
            {
                PageNumber = 1,
                PageSize = 5,
                OrderBy = "Name"
            };

            var productsAsc = (await _productManager.LoadPaged(pagingDto))!;
            Assert.NotNull(productsAsc);
            Assert.AreEqual(2, productsAsc.Count);
            var product1 = productsAsc[0];
            Assert.NotNull(product1);
            var product2 = productsAsc[1];
            Assert.NotNull(product2);
            
            StringAssert.AreEqualIgnoringCase("management", product1.ID);
            StringAssert.AreEqualIgnoringCase("management", product1.Name);
            StringAssert.AreEqualIgnoringCase("product-test-id", product2.ID);
            StringAssert.AreEqualIgnoringCase("testProduct", product2.Name);
        }
        
        [Test]
        public async Task LoadPagedOrderByDesc()
        {
            var pagingDto = new PagingRequestDTO
            {
                PageNumber = 1,
                PageSize = 5,
                SortOrder = "desc",
                OrderBy = "Name"
            };

            var productsAsc = (await _productManager.LoadPaged(pagingDto))!;
            Assert.NotNull(productsAsc);
            Assert.AreEqual(2, productsAsc.Count);
            var product1 = productsAsc[0];
            Assert.NotNull(product1);
            var product2 = productsAsc[1];
            Assert.NotNull(product2);
            
            StringAssert.AreEqualIgnoringCase("product-test-id", product1.ID);
            StringAssert.AreEqualIgnoringCase("testProduct", product1.Name);
            StringAssert.AreEqualIgnoringCase("management", product2.ID);
            StringAssert.AreEqualIgnoringCase("management", product2.Name);
        }
    }
}