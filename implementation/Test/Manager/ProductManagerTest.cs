using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Threading.Tasks;
using Management;
using Management.Controllers.DTO;
using Management.Data.Manager;
using Management.Data.Model;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using NUnit.Framework;

namespace Test.Manager
{
    public class ProductManagerTest
    {
        private WebApplicationFactory<Startup>? _factory;
        private IServiceScope? _scope;

        private ProductManager _productManager = null!;
        private UserManager _userManager = null!;


        [SetUp]
        public void SetupTest()
        {
            _factory = new CustomWebApplicationFactory<Startup>();
            _scope = _factory.Services.CreateScope();

            _productManager = _scope.ServiceProvider.GetRequiredService<ProductManager>();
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
            var adminUser = (await _userManager.Load("admin"))!;
            var susiUser = (await _userManager.Load("susi"))!;
            Assert.NotNull(adminUser);
            Assert.NotNull(susiUser);
            
            var products = await _productManager.All();
            Assert.AreEqual(3, products.Count);
            
            //check values of 'management' product
            var managementProduct = (await _productManager.Load("management"))!;
            Assert.NotNull(managementProduct);
            StringAssert.AreEqualIgnoringCase("management", managementProduct.Id);
            StringAssert.AreEqualIgnoringCase("management-client-id", managementProduct.ClientId);
            StringAssert.AreEqualIgnoringCase("Product and user Management", managementProduct.DisplayName);
            Assert.AreEqual(1, managementProduct.RedirectUriStrings.Count);
            CollectionAssert.Contains(managementProduct.RedirectUriStrings, "https://management.example.com/login");
            Assert.AreEqual(1, managementProduct.Users.Count);
            CollectionAssert.Contains(managementProduct.Users, adminUser);
            Assert.NotNull(managementProduct.CreateObjectUser);
            Assert.NotNull(managementProduct.UpdateObjectUser);
            Assert.AreEqual(adminUser, managementProduct.CreateObjectUser);
            Assert.AreEqual(adminUser, managementProduct.UpdateObjectUser);
            Assert.NotNull(managementProduct.CreateObjectDateTime);
            Assert.NotNull(managementProduct.UpdateObjectDateTime);

            //check values of 'product-test-id' product
            var testProduct = (await _productManager.Load("product-test-id"))!;
            Assert.NotNull(testProduct);
            StringAssert.AreEqualIgnoringCase("product-test-id", testProduct.Id);
            StringAssert.AreEqualIgnoringCase("test-product-client-id", testProduct.ClientId);
            StringAssert.AreEqualIgnoringCase("testProduct", testProduct.DisplayName);
            Assert.AreEqual(1, testProduct.RedirectUriStrings.Count);
            CollectionAssert.Contains(testProduct.RedirectUriStrings, "https://example.com/login");
            Assert.AreEqual(2, testProduct.Users.Count);
            CollectionAssert.Contains(testProduct.Users, adminUser);
            CollectionAssert.Contains(testProduct.Users, susiUser);
            Assert.NotNull(testProduct.CreateObjectUser);
            Assert.NotNull(testProduct.UpdateObjectUser);
            Assert.AreEqual(adminUser, testProduct.CreateObjectUser);
            Assert.AreEqual(adminUser, testProduct.UpdateObjectUser);
            Assert.NotNull(testProduct.CreateObjectDateTime);
            Assert.NotNull(testProduct.UpdateObjectDateTime);
            
            //check values of 'product-test-id' product
            var testProduct2 = (await _productManager.Load("product-test-2-id"))!;
            Assert.NotNull(testProduct2);
            StringAssert.AreEqualIgnoringCase("product-test-2-id", testProduct2.Id);
            StringAssert.AreEqualIgnoringCase("test-product-2-client-id", testProduct2.ClientId);
            StringAssert.AreEqualIgnoringCase("testProduct2", testProduct2.DisplayName);
            Assert.AreEqual(2, testProduct2.RedirectUriStrings.Count);
            CollectionAssert.Contains(testProduct2.RedirectUriStrings, "https://example2.com/login");
            CollectionAssert.Contains(testProduct2.RedirectUriStrings, "http://example2.com/login");
            Assert.AreEqual(2, testProduct2.Users.Count);
            CollectionAssert.Contains(testProduct2.Users, adminUser);
            CollectionAssert.Contains(testProduct2.Users, susiUser);
            Assert.NotNull(testProduct2.CreateObjectUser);
            Assert.NotNull(testProduct2.UpdateObjectUser);
            Assert.AreEqual(adminUser, testProduct2.CreateObjectUser);
            Assert.AreEqual(adminUser, testProduct2.UpdateObjectUser);
            Assert.NotNull(testProduct2.CreateObjectDateTime);
            Assert.NotNull(testProduct2.UpdateObjectDateTime);
        }

        [Test]
        public async Task AddProduct()
        {
            var susi = (await _userManager.Load("susi"))!;
            Assert.NotNull(susi);
            
            var rawProduct = new Product()
            {
                Id = "product-test-2",
                DisplayName = "Product 2",
                ClientId = "new-client-id",
                RedirectUriStrings = ImmutableList.Create<string>("https://2.example.com/login"),
                Users = new HashSet<User> {susi},
                CreateObjectUser = susi,
                UpdateObjectUser = susi
            };

            var storedProduct = (await _productManager.Save(rawProduct))!;
            Assert.NotNull(storedProduct);
            StringAssert.AreEqualIgnoringCase("new-client-id", storedProduct.ClientId);
            StringAssert.AreEqualIgnoringCase("product-test-2", storedProduct.Id);
            StringAssert.AreEqualIgnoringCase("Product 2", storedProduct.DisplayName);
            Assert.AreEqual(1, storedProduct.RedirectUriStrings.Count);
            CollectionAssert.Contains(storedProduct.RedirectUriStrings, "https://2.example.com/login");
            Assert.AreEqual(1, storedProduct.Users.Count);
            CollectionAssert.Contains(storedProduct.Users, susi);
            Assert.NotNull(storedProduct.CreateObjectUser);
            Assert.NotNull(storedProduct.UpdateObjectUser);
            Assert.AreEqual(storedProduct.CreateObjectUser, susi);
            Assert.AreEqual(storedProduct.UpdateObjectUser, susi);
            Assert.NotNull(storedProduct.CreateObjectDateTime);
            Assert.NotNull(storedProduct.UpdateObjectDateTime);
        }

        [Test]
        public async Task UpdateProduct()
        {
            var adminUser = (await _userManager.Load("admin"))!;
            var susiUser = (await _userManager.Load("susi"))!;
            Assert.NotNull(adminUser);
            Assert.NotNull(susiUser);
            
            var product = (await _productManager.Load("product-test-id"))!;
            Assert.NotNull(product);
            product.DisplayName = "Product 33";
            product.Users.Remove(susiUser);
            product.RedirectUriStrings = product.RedirectUriStrings.Add("http://example.com/login");

            var stored = (await _productManager.Save(product))!;
            await _productManager.Reload(stored);
            
            Assert.NotNull(product);
            StringAssert.AreEqualIgnoringCase("Product 33", stored.DisplayName);
            Assert.AreEqual(2, stored.RedirectUriStrings.Count);
            CollectionAssert.Contains(stored.RedirectUriStrings, "https://example.com/login");
            CollectionAssert.Contains(stored.RedirectUriStrings, "http://example.com/login");
            Assert.AreEqual(1, stored.Users.Count);
            CollectionAssert.Contains(stored.Users, adminUser);
            CollectionAssert.DoesNotContain(stored.Users, susiUser);
            
            Assert.NotNull(stored.CreateObjectUser);
            Assert.NotNull(stored.UpdateObjectUser);
            Assert.AreEqual(adminUser, stored.CreateObjectUser);
            Assert.AreEqual(adminUser, stored.UpdateObjectUser);
            Assert.NotNull(stored.CreateObjectDateTime);
            Assert.NotNull(stored.UpdateObjectDateTime);
        }

        [Test]
        public async Task AddNotExistingUser()
        {
            var product = (await _productManager.Load("product-test-id"))!;
            Assert.NotNull(product);
            product.Users.Add(new User {UserName = "max"});
            
            Product stored = (await _productManager.Save(product))!;
            await _productManager.Reload(stored);
            
            Assert.NotNull(stored);
            Assert.AreEqual(2, stored.Users.Count);
            CollectionAssert.DoesNotContain(stored.Users.ToList(), new User{UserName = "max"});
        }

        [Test]
        public async Task AddUriToProduct()
        {
            var product = (await _productManager.Load("product-test-id"))!;
            Assert.NotNull(product);
            Assert.AreEqual(1, product.RedirectUriStrings.Count);
            CollectionAssert.Contains(product.RedirectUriStrings, "https://example.com/login");

            product.RedirectUriStrings = product.RedirectUriStrings.Add("https://example2.com/login");
            
            var stored = (await _productManager.Save(product))!;
            await _productManager.Reload(stored);
            
            Assert.NotNull(stored);
            Assert.AreEqual(2, product.RedirectUriStrings.Count);
            CollectionAssert.Contains(product.RedirectUriStrings, "https://example.com/login");
            CollectionAssert.Contains(product.RedirectUriStrings, "https://example2.com/login");
        }

        [Test]
        public async Task AddUserToProduct()
        {
            var admin = (await _userManager.FindByNameAsync("admin"))!;
            var susi = (await _userManager.FindByNameAsync("susi"))!;
            var franz = (await _userManager.FindByNameAsync("franz"))!;
            Assert.NotNull(admin);
            Assert.NotNull(susi);
            Assert.NotNull(franz);
            
            var product = (await _productManager.Load("product-test-id"))!;
            Assert.NotNull(product);
            Assert.AreEqual(2, product.Users.Count);
            CollectionAssert.Contains(product.Users, admin);
            CollectionAssert.Contains(product.Users, susi);

            product.Users.Add(franz);
            var stored = (await _productManager.Save(product))!;
            await _productManager.Reload(stored);
            
            Assert.AreEqual(3, stored.Users.Count);
            CollectionAssert.Contains(stored.Users, admin);
            CollectionAssert.Contains(stored.Users, susi);
            CollectionAssert.Contains(stored.Users, franz);
        }

        [Test]
        public async Task RemoveUriFromProduct()
        {
            var product = (await _productManager.Load("product-test-id"))!;
            Assert.NotNull(product);
            Assert.AreEqual(1, product.RedirectUriStrings.Count);
            CollectionAssert.Contains(product.RedirectUriStrings, "https://example.com/login");

            product.RedirectUriStrings = product.RedirectUriStrings.Remove("https://example.com/login");
            
            var stored = (await _productManager.Save(product))!;
            Assert.AreEqual(0, stored.RedirectUriStrings.Count);
            CollectionAssert.DoesNotContain(stored.RedirectUriStrings, "https://example.com/login");
        }
        
        [Test]
        public async Task RemoveUserFromProduct()
        {
            var adminUser = (await _userManager.Load("admin"))!;
            var susiUser = (await _userManager.Load("susi"))!;
            Assert.NotNull(adminUser);
            Assert.NotNull(susiUser);
            
            var product = (await _productManager.Load("product-test-id"))!;
            Assert.NotNull(product);
            Assert.AreEqual(2, product.Users.Count);
            CollectionAssert.Contains(product.Users, adminUser);
            CollectionAssert.Contains(product.Users, susiUser);

            product.Users.Remove(susiUser);
            var stored = (await _productManager.Save(product))!;
            await _productManager.Reload(stored);
            Assert.NotNull(stored);
            Assert.AreEqual(1, product.Users.Count);
            CollectionAssert.Contains(product.Users, adminUser);
            CollectionAssert.DoesNotContain(product.Users, susiUser);
        }

        [Test]
        public async Task RemoveProduct()
        {
            var products = await _productManager.All();
            var product = (await _productManager.Load("product-test-id"))!;
            Assert.NotNull(products);
            Assert.AreEqual(3, products.Count);
            Assert.NotNull(product);
            
            await _productManager.Remove(product);
            var deleted = await _productManager.Load("product-test-id");
            var afterDeletedProducts = await _productManager.All();
            
            Assert.Null(deleted);
            Assert.AreEqual(2, afterDeletedProducts.Count);
        }

        [Test]
        public async Task HasUser()
        {
            var adminUser = (await _userManager.Load("admin"))!;
            var franzUser = (await _userManager.Load("franz"))!;
            
            var product = (await _productManager.Load("product-test-id"))!;
            Assert.NotNull(product);

            bool hasProduct = await _productManager.HasUser(product, adminUser);
            bool hasNotProduct = await _productManager.HasUser(product, franzUser);
            
            Assert.IsTrue(hasProduct);
            Assert.IsFalse(hasNotProduct);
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
        public async Task LoadPaged()
        {
            var pagingDto = new PagingRequestDTO {PageSize = 1};
            var productPageOne = await _productManager.LoadPaged(pagingDto);
            Assert.AreEqual(3, productPageOne.Count);
            Assert.AreEqual(1, productPageOne.Elements.Count);
            StringAssert.AreEqualIgnoringCase("Product and user Management", productPageOne.Elements.First().DisplayName);

            pagingDto.PageNumber = 2;
            var productPageTwo = await _productManager.LoadPaged(pagingDto);
            Assert.AreEqual(3, productPageTwo.Count);
            Assert.AreEqual(1, productPageTwo.Elements.Count);
            StringAssert.AreEqualIgnoringCase("testProduct2", productPageTwo.Elements.First().DisplayName);

            pagingDto.PageSize = 3;
            pagingDto.PageNumber = 1;
            var productsPageSize2 = await _productManager.LoadPaged(pagingDto);
            Assert.AreEqual(3, productsPageSize2.Count);
            Assert.AreEqual(3, productsPageSize2.Elements.Count);

            pagingDto.PageNumber = 2;
            var productsPageSize2Empty = await _productManager.LoadPaged(pagingDto);
            Assert.AreEqual(3,productsPageSize2Empty.Count);
            CollectionAssert.IsEmpty(productsPageSize2Empty.Elements);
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
            CollectionAssert.IsEmpty(productsEmpty.Elements);

            pagingDto.Filter = "Man";
            var products = (await _productManager.LoadPaged(pagingDto))!;
            Assert.NotNull(products);
            Assert.AreEqual(1, products.Count);
            StringAssert.AreEqualIgnoringCase("Product and user Management", products.Elements.First().DisplayName);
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
            Assert.AreEqual(3, productsDesc.Count);

            var product1 = productsDesc.Elements[0];
            Assert.NotNull(product1);
            var product2 = productsDesc.Elements[1];
            Assert.NotNull(product2);
            var product3 = productsDesc.Elements[2];
            Assert.NotNull(product3);
            
            StringAssert.AreEqualIgnoringCase("product-test-id", product1.Id);
            StringAssert.AreEqualIgnoringCase("product-test-2-id", product2.Id);
            StringAssert.AreEqualIgnoringCase("management", product3.Id);
        }

        [Test]
        public async Task LoadPagedOrderBy()
        {
            var pagingDto = new PagingRequestDTO
            {
                PageNumber = 1,
                PageSize = 5,
                OrderBy = "DisplayName"
            };

            var productsAsc = (await _productManager.LoadPaged(pagingDto))!;
            Assert.NotNull(productsAsc);
            Assert.AreEqual(3, productsAsc.Count);
            var product1 = productsAsc.Elements[0];
            Assert.NotNull(product1);
            var product2 = productsAsc.Elements[1];
            Assert.NotNull(product2);
            var product3 = productsAsc.Elements[2];
            Assert.NotNull(product3);
            
            StringAssert.AreEqualIgnoringCase("management", product1.Id);
            StringAssert.AreEqualIgnoringCase("Product and user Management", product1.DisplayName);
            StringAssert.AreEqualIgnoringCase("product-test-id", product2.Id);
            StringAssert.AreEqualIgnoringCase("testProduct", product2.DisplayName);
            StringAssert.AreEqualIgnoringCase("product-test-2-id", product3.Id);
            StringAssert.AreEqualIgnoringCase("testProduct2", product3.DisplayName);
        }
        
        [Test]
        public async Task LoadPagedOrderByDesc()
        {
            var pagingDto = new PagingRequestDTO
            {
                PageNumber = 1,
                PageSize = 5,
                SortOrder = "desc",
                OrderBy = "DisplayName"
            };

            var productsAsc = (await _productManager.LoadPaged(pagingDto))!;
            Assert.NotNull(productsAsc);
            Assert.AreEqual(3, productsAsc.Count);
            var product1 = productsAsc.Elements[0];
            Assert.NotNull(product1);
            var product2 = productsAsc.Elements[1];
            Assert.NotNull(product2);
            var product3 = productsAsc.Elements[2];
            Assert.NotNull(product3);
            
            StringAssert.AreEqualIgnoringCase("product-test-2-id", product1.Id);
            StringAssert.AreEqualIgnoringCase("testProduct2", product1.DisplayName);
            StringAssert.AreEqualIgnoringCase("product-test-id", product2.Id);
            StringAssert.AreEqualIgnoringCase("testProduct", product2.DisplayName);
            StringAssert.AreEqualIgnoringCase("management", product3.Id);
            StringAssert.AreEqualIgnoringCase("Product and user Management", product3.DisplayName);
        }

        [Test]
        public async Task Count()
        {
            var numberOfProducts = await _productManager.Count();
            Assert.NotNull(numberOfProducts);
            Assert.AreEqual(3, numberOfProducts);
        }

        [Test]
        public async Task CountFiltered()
        {
            var numberOfProductsContainingMan = await _productManager.Count("Man");
            Assert.NotNull(numberOfProductsContainingMan);
            Assert.AreEqual(1, numberOfProductsContainingMan);

            var numberOfProductsContainingNothingToFind = await _productManager.Count("NothingToFind");
            Assert.NotNull(numberOfProductsContainingNothingToFind);
            Assert.AreEqual(0, numberOfProductsContainingNothingToFind);
        }
    }
}