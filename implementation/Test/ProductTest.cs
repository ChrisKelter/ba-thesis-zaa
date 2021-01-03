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
        private ProductRep _productRep;
        private ZaaDbContext _zaaDbContext;
        
        [SetUp]
        public void Setup()
        {
            CreateAndInitDbTestContext();
        }

        [TearDown]
        public async Task TearDown()
        {
            await _zaaDbContext.Database.EnsureDeletedAsync();
            await _zaaDbContext.Database.EnsureCreatedAsync();
            CreateAndInitDbTestContext();
        }

        private void CreateAndInitDbTestContext()
        {
            var options = new DbContextOptionsBuilder<ZaaDbContext>()
                .UseInMemoryDatabase(databaseName: "ZAA_TESTDB")
                .Options;
            
            _zaaDbContext = new ZaaDbContext(options);
            _productRep = new ProductRep(_zaaDbContext);
            
            // Insert seed data into the database using one instance of the context
            var managementProduct = new Product
            {
                Name = "management",
                Id = "management",
                RedirectUris = new List<Uri> {new("https://localhost:5001/login")},
            };
            _zaaDbContext.Products.Add(managementProduct);
            _zaaDbContext.SaveChanges();
        }

        [Test]
        public async Task CheckInitialisation()
        {
            var products = await _productRep.GetAll();
            Assert.IsTrue(products.Count == 1);
        }

        [Test]
        public async Task TestAddProduct()
        {
            var newProduct = new Product()
            {
                Id = "TEST 30000000",
                Name = "Test 2.0"
            };
            var saved = await _productRep.Add(newProduct);
            Assert.NotNull(saved);
            Assert.IsTrue(saved.Name.Equals("Test 2.0"));
            var loaded = await _productRep.Get(saved.Id);
            Assert.NotNull(loaded);
        }
    }
}