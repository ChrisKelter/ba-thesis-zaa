using System;
using System.Linq;
using NUnit.Framework;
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
            Assert.AreEqual(3, _manageProductPage.Entries.Count());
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

        [TestCase("Valid Product Name", "https://redirect.com/valid")]
        [TestCase("Valid Product with multiple redirect uris", "https://redirect.com/valid",
            "https://redirect.com/valid2")]
        [TestCase("Valid Product with native redirect uri", "custom.schema://redirect")]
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

            new WebDriverWait(_driver, TimeSpan.FromSeconds(5)).Until(_ => _manageProductPage.SnackBarDisplayed);
            Assert.AreEqual(countBefore + 1, _manageProductPage.Entries.Count());
            new WebDriverWait(_driver, TimeSpan.FromSeconds(5)).Until(_ =>
                _manageProductPage.Entries.Count() > countBefore
            );
            Assert.IsTrue(_manageProductPage.Entries.Any(entry => entry.Name.Equals(productName)));
        }

        [TestCase("Product with empty uri", "https://valid.uri.com", " ")]
        [TestCase("", "https://empty.name/")]
        [TestCase("Product with insecure redirect uri", "http://example.com/")]
        [TestCase("Redirect uri with no schema", "example.com/")]
        public void CreateProductInvalidInput(string productName, params string[] redirectUris)
        {
            var countBefore = _manageProductPage.Entries.Count();
            Assert.IsFalse(_manageProductPage.Entries.Any(entry => entry.Name.Equals(productName)));

            var dialog = _manageProductPage.OpenCreateDialog();
            dialog.SetName(productName);
            foreach (var uri in redirectUris)
            {
                dialog.AddUri(uri);
            }

            Assert.IsFalse(dialog.SaveEnabled);
            Assert.IsTrue(dialog.Displayed);
            Assert.AreEqual(countBefore, _manageProductPage.Entries.Count());
        }

        [TestCase("test-product-2-client-id", "Updated name", null, null)]
        [TestCase("test-product-2-client-id", null, "https://new.redirect.uri", null)]
        [TestCase("test-product-2-client-id", null, null, 1)]
        [TestCase("test-product-client-id", null, "https://new.redirect.uri", 0)]
        public void UpdateProductValidInput(string toEdit, string? newName, string? addUri, int? removeUri)
        {
            var countBefore = _manageProductPage.Entries.Count();
            Assert.IsFalse(_manageProductPage.Entries.Any(entry => entry.Name.Equals(newName)));

            var dialog = _manageProductPage.Entries.First(entry => entry.ClientId.Equals(toEdit)).OpenEditDialog();

            if (newName != null) dialog.SetName(newName);
            if (removeUri != null) dialog.RemoveUri(removeUri.Value);
            if (addUri != null) dialog.AddUri(addUri);
            dialog.Save();

            new WebDriverWait(_driver, TimeSpan.FromSeconds(5)).Until(_ => _manageProductPage.SnackBarDisplayed);

            Assert.AreEqual(countBefore, _manageProductPage.Entries.Count());
            if (newName != null) Assert.IsTrue(_manageProductPage.Entries.Any(entry => entry.Name.Equals(newName)));
        }

        [TestCase("test-product-client-id", "", null, null)]
        [TestCase("test-product-client-id", null, null, 0)]
        [TestCase("test-product-client-id", null, "http://new.redirect.uri", null)]
        [TestCase("test-product-client-id", null, "new.redirect.uri", null)]
        public void UpdateProductInvalidInput(string toEdit, string? newName, string? addUri, int? removeUri)
        {
            var countBefore = _manageProductPage.Entries.Count();

            ProductManageDialog dialog = _manageProductPage.Entries.First(entry => entry.ClientId.Equals(toEdit)).OpenEditDialog();

            if (newName != null) dialog.SetName(newName);
            if (removeUri != null) dialog.RemoveUri(removeUri.Value);
            if (addUri != null) dialog.AddUri(addUri);
            dialog.Save();

            Assert.IsTrue(dialog.Displayed);
            Assert.IsFalse(dialog.SaveEnabled);
            Assert.AreEqual(countBefore, _manageProductPage.Entries.Count());
        }

        [TestCase("test-product-client-id", "admin")]
        [TestCase("test-product-client-id", "franz")]
        [TestCase("test-product-client-id", "susi")]
        [TestCase("test-product-client-id", "admin", "franz", "susi")]
        [TestCase("test-product-client-id")]

        public void AssignUserToProduct(string clientId, params string[] usernames)
        {
            var entries = _manageProductPage.Entries;
            var dialog = entries.First(entry => entry.ClientId.Equals(clientId)).OpenAssignDialog();
            foreach (var username in usernames)
            {
                dialog.Search(username);
                var found = dialog.Entries.First( entry =>entry.UserName == username );
                Assert.IsNotNull(found);
                found.Assign();
            }
            dialog.Save();
            new WebDriverWait(_driver, TimeSpan.FromSeconds(5)).Until(_ => _manageProductPage.SnackBarDisplayed);
        }
        
        [TestCase("franz","Franz Supergau")]
        [TestCase("susi","Susi Kaufgern")]
        public void AssignUserToManagementAndLogin(string username, string fullName)
        {
            const string clientId = "management";
            var entries = _manageProductPage.Entries;
            var dialog = entries.First(entry => entry.ClientId.Equals(clientId)).OpenAssignDialog();
            
        
            dialog.Search(username);
            var found = dialog.Entries.First( entry =>entry.UserName == username );
            Assert.IsNotNull(found);
            found.Assign();
            dialog.Save();
            new WebDriverWait(_driver, TimeSpan.FromSeconds(5)).Until(_ => _manageProductPage.SnackBarDisplayed);

            _manageProductPage.Logout();
            var manageLoginPage = new ManageLoginPage(_driver, _managementRoot);
            manageLoginPage.ToggleWindowsAuth();
            manageLoginPage.StartLogin();
            var formAuthPage = new FormAuthPage(_driver, _authRoot);
            formAuthPage.Login(username, "Passwd1!");
            var securedPage = new SecuredPage(_driver, _managementRoot);
            Assert.AreEqual(fullName, securedPage.MyName);
        }
    }
}