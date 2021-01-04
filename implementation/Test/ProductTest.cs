using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AuthenticationService.Data;
using AuthenticationService.Data.Model;
using AuthenticationService.Data.Repository;
using Microsoft.EntityFrameworkCore;
using NUnit.Framework;

namespace Test
{
    public class ProductTest
    {
        private ProductRepository _productRepository;
        private ZaaDbContext _zaaDbContext;

        [SetUp]
        public async Task Setup()
        {
            // initialize test db context and repository 
            var options = new DbContextOptionsBuilder<ZaaDbContext>()
                .UseInMemoryDatabase(databaseName: "ZAA_TESTDB")
                .Options;
            
            _zaaDbContext = new ZaaDbContext(options);
            _productRepository = new ProductRepository(_zaaDbContext);
            
            // Insert test data
            var managementProduct = new Product
            {
                Name = "management",
                Id = "management",
                RedirectUris = new List<Uri> {new("https://localhost:5001/login")},
            };
            await _zaaDbContext.Products.AddAsync(managementProduct);
            await _zaaDbContext.SaveChangesAsync();
        }

        [TearDown]
        public async Task TearDown()
        {
            // delete database after running each test method
            await _zaaDbContext.Database.EnsureDeletedAsync();
            await _zaaDbContext.DisposeAsync();
        }

        [Test]
        public async Task CheckInitialisation()
        {
            var products = await _productRepository.GetAll();
            Assert.AreEqual(1, products.Count, "There should just be 1 product stored.");
        }

        [Test]
        public async Task TestAddProduct()
        {
            var newProduct = new Product()
            {
                Id = "TEST 30000000",
                Name = "Test 2.0"
            };
            var saved = await _productRepository.Add(newProduct);
            Assert.NotNull(saved, "The saved product should not be null");
            Assert.AreEqual(2, _productRepository.GetAll().Result.Count, "The number of products should be 2");
            StringAssert.AreEqualIgnoringCase("Test 2.0", saved.Name, "The name of the stored Product should be 'Test 2.0'", null);
            Assert.IsTrue(saved.Name.Equals("Test 2.0"));
            var loaded = await _productRepository.Get(saved.Id);
            Assert.NotNull(loaded, "The loaded product should not be null");
        }
    }
}