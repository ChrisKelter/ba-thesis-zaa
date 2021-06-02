using System;
using System.Linq;
using NUnit.Framework;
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
    }
}