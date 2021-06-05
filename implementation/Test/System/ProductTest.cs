using System;
using System.Linq;
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using Test.System.Pom;

namespace Test.System
{
    public class ProductTest : SeleniumTestBase
    {
        private ManageProductPage _manageProductPage = null!;

        [SetUp]
        public override void SetupTest()
        {
            base.SetupTest();
            LoginAsAdmin();
            SecuredPage securedPage = new(_driver, _managementRoot);
            securedPage.OpenProducts();
            _manageProductPage = new ManageProductPage(_driver, _managementRoot);
        }

        private void LoginAsAdmin()
        {
            _driver.Navigate().GoToUrl(_managementRoot);
            ManageLoginPage manageLoginPage = new(_driver, _managementRoot);
            manageLoginPage.ToggleWindowsAuth();
            manageLoginPage.StartLogin();
            FormAuthPage formAuthPage = new(_driver, _authRoot);
            formAuthPage.Login("admin", "Passwd1!");
        }

        [Test]
        public void ViewProducts()
        {
            Assert.IsTrue(_manageProductPage.Entries.Any(entry => entry.Name.Equals("Product and user Management")));
            Assert.IsTrue(_manageProductPage.Entries.Any(entry => entry.Name.Equals("testProduct")));
            Assert.IsTrue(_manageProductPage.Entries.Any(entry => entry.Name.Equals("testProduct2")));
        }
        
        [TestCase("test-product-client-id")]
        [TestCase("test-product-2-client-id")]
        [TestCase("management")]
        public void DeleteProducts(string clientId)
        {
            Assert.IsTrue(_manageProductPage.Entries.Any(entry => entry.ClientId.Equals(clientId)));
            _manageProductPage.Delete(clientId);
            Assert.IsFalse(_manageProductPage.Entries.Any(entry => entry.ClientId.Equals(clientId)));
        }
        
        [TestCase("Valid Product Name","https://redirect.com/valid")]
        [TestCase("Valid Product with multiple redirect uris","https://redirect.com/valid", "https://redirect.com/valid2")]
        [TestCase("Valid Product with native redirect uri","custom.schema://redirect")]
        public void CreateProductValidInput(string productName, params string[] redirectUris)
        {
            var countBefore = _manageProductPage.Entries.Count();
            Assert.IsFalse(_manageProductPage.Entries.Any(entry => entry.Name.Equals(productName)));
            
            var createDialog = _manageProductPage.OpenCreateDialog();
            createDialog.SetName(productName);
            foreach (var uri in redirectUris)
            {
                createDialog.AddUri(uri);
            }
            createDialog.Save();
            
            new WebDriverWait(_driver, TimeSpan.FromSeconds(5)).Until(_ =>
                _manageProductPage.Entries.Count() > countBefore
            );
            Assert.IsTrue(_manageProductPage.Entries.Any(entry => entry.Name.Equals(productName)));
        }   
        
        [TestCase("Product with empty uri", "https://valid.uri.com", " ")]
        [TestCase("", "https://empty.name/")]
        [TestCase("Product with insecure redirect uri", "http://example.com/")]
        public void CreateProductInvalidInput(string productName, params string[] redirectUris)
        {
            var countBefore = _manageProductPage.Entries.Count();
            Assert.IsFalse(_manageProductPage.Entries.Any(entry => entry.Name.Equals(productName)));
            
            var createDialog = _manageProductPage.OpenCreateDialog();
            createDialog.SetName(productName);
            foreach (var uri in redirectUris)
            {
                createDialog.AddUri(uri);
            }
            
            Assert.IsFalse(createDialog.SaveEnabled);
            Assert.IsTrue(createDialog.Displayed);
            Assert.AreEqual(countBefore, _manageProductPage.Entries.Count());
        }

        [TestCase("Updated name", null, null)]
        public void UpdateProductValidInput(string? newName, string addUri, int? removeUri)
        {
            var countBefore = _manageProductPage.Entries.Count();
            Assert.IsFalse(_manageProductPage.Entries.Any(entry => entry.Name.Equals(newName)));

            var createDialog = _manageProductPage.OpenCreateDialog();
            if (newName != null) createDialog.SetName(newName);
            
            createDialog.Save();
        }
        public void UpdateProductInvalidInput(){}
        public void AssignUserToProduct(){}
    }
}