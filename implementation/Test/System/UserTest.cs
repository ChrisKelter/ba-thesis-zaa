using System;
using System.Linq;
using NUnit.Framework;
using OpenQA.Selenium.Support.UI;
using Test.System.Pom;

namespace Test.System
{
    public class UserTest : SeleniumTestBase
    {
        private ManageUserPage _manageUserPage = null!;

        [SetUp]
        public override void SetupTest()
        {
            base.SetupTest();
            var securedPage = FormLogin("admin", "Passwd1!");
            securedPage.OpenUsers();
            _manageUserPage = new ManageUserPage(_driver, _managementRoot);
        }

        private SecuredPage FormLogin(string username, string password)
        {
            _driver.Navigate().GoToUrl(_managementRoot);
            ManageLoginPage manageLoginPage = new(_driver, _managementRoot);
            manageLoginPage.ToggleWindowsAuth();
            manageLoginPage.StartLogin();
            FormAuthPage formAuthPage = new(_driver, _authRoot);
            formAuthPage.Login(username, password);
            return new SecuredPage(_driver, _managementRoot);
        }

        [Test]
        public void ViewUsers()
        {
            Assert.AreEqual(3, _manageUserPage.Entries.Count());
            Assert.IsTrue(_manageUserPage.Entries.Any(entry => entry.UserName.Equals("admin")));
            Assert.IsTrue(_manageUserPage.Entries.Any(entry => entry.UserName.Equals("franz")));
            Assert.IsTrue(_manageUserPage.Entries.Any(entry => entry.UserName.Equals("susi")));
        }

        [TestCase("franz")]
        [TestCase("susi")]
        public void DeleteUsers(string userName)
        {
            Assert.IsTrue(_manageUserPage.Entries.Any(entry => entry.UserName.Equals(userName)));
            _manageUserPage.Delete(userName);
            _manageUserPage.WaitForSnackBar();
            Assert.IsFalse(_manageUserPage.Entries.Any(entry => entry.UserName.Equals(userName)));
        }

        [Test]
        public void DeleteSelf()
        {
            const string userName = "admin";
            Assert.IsTrue(_manageUserPage.Entries.Any(entry => entry.UserName.Equals(userName)));
            _manageUserPage.Delete(userName);
            _manageUserPage.WaitForSnackBar();
            Assert.IsTrue(_manageUserPage.Entries.Any(entry => entry.UserName.Equals(userName)));
        }


        [Test, Pairwise]
        public void CreateUserValid(
            [Values("a", "bcd123", "x.y")]
            string username,
            [Values("a", "ümläute", "leer zeichen")]
            string firstname,
            [Values("a", "ümläute", "leer zeichen")]
            string lastname,
            [Values("a@b.c", "oskar.neuhuber@student.uibk.ac.at", "c3po+r2d2@example.com")]
            string email,
            [Values("1234+aA", "Passwd1!", "5Eg8@WG* Vjw@6BBu")]
            string password)
        {
            var countBefore = _manageUserPage.Entries.Count();
            Assert.IsFalse(_manageUserPage.Entries.Any(entry => entry.UserName.Equals(username)));
            var createDialog = _manageUserPage.OpenCreateDialog();

            createDialog.UserName = username;
            createDialog.FirstName = firstname;
            createDialog.LastName = lastname;
            createDialog.Email = email;
            createDialog.Password = password;
            createDialog.Save();

            _manageUserPage.WaitForSnackBar();

            Assert.AreEqual(countBefore + 1, _manageUserPage.Entries.Count());
            Assert.IsTrue(_manageUserPage.Entries.Any(entry => entry.UserName.Equals(username)));
        }

        [TestCase("a b", "a", "a", "a@b.c", "Passwd1!")] // space in username
        [TestCase("abü", "a", "a", "a@b.c", "Passwd1!")] // umlaut in username
        [TestCase("", "a", "a", "a@b.c", "Passwd1!")] // empty username
        [TestCase("a", "", "a", "a@b.c", "Passwd1!")] // empty firstname
        [TestCase("a", "a", "", "a@b.c", "Passwd1!")] // empty lastname
        [TestCase("a", "a", "a", "", "Passwd1!")] // empty email
        [TestCase("a", "a", "a", "x@", "Passwd1!")] // invalid email
        [TestCase("a", "a", "a", "a@b.c", "")] // empty password
        [TestCase("a", "a", "a", "a@b.c", "1aB!")] // short password
        [TestCase("a", "a", "a", "a@b.c", "aB1111111")] // no special char in pw
        [TestCase("a", "a", "a", "a@b.c", "a!11111111")] // no big char in pw
        [TestCase("a", "a", "a", "a@b.c", "B!11111111")] // no small char in pw
        public void CreateUserInvalid(string username, string firstname, string lastname, string email, string password)
        {
            var countBefore = _manageUserPage.Entries.Count();
            Assert.IsFalse(_manageUserPage.Entries.Any(entry => entry.UserName.Equals(username)));
            var createDialog = _manageUserPage.OpenCreateDialog();

            createDialog.UserName = username;
            createDialog.FirstName = firstname;
            createDialog.LastName = lastname;
            createDialog.Email = email;
            createDialog.Password = password;
            createDialog.Save();

            
            Assert.IsFalse(createDialog.SaveEnabled);

            Assert.AreEqual(countBefore, _manageUserPage.Entries.Count());
            Assert.IsFalse(_manageUserPage.Entries.Any(entry => entry.UserName.Equals(username)));
        }
        
        
        [TestCase("admin", "a", "a", "a@b.c", "Passwd1!")]
        [TestCase("susi", "a", "a", "a@b.c", "Passwd1!")]
        [TestCase("franz", "a", "a", "a@b.c", "Passwd1!")]
        public void CreateUserExisting(string username, string firstname, string lastname, string email, string password)
        {
            var countBefore = _manageUserPage.Entries.Count();
            Assert.IsTrue(_manageUserPage.Entries.Any(entry => entry.UserName.Equals(username)));
            var createDialog = _manageUserPage.OpenCreateDialog();

            createDialog.UserName = username;
            createDialog.FirstName = firstname;
            createDialog.LastName = lastname;
            createDialog.Email = email;
            createDialog.Password = password;
            createDialog.Save();

            
            Assert.IsFalse(createDialog.SaveEnabled);

            Assert.AreEqual(countBefore, _manageUserPage.Entries.Count());
            Assert.IsTrue(_manageUserPage.Entries.Any(entry => entry.UserName.Equals(username)));
        }
        
        [Test, Pairwise]
        public void UpdateUserValid(
            [Values("a", "bcd123", "x.y")]
            string username,
            [Values("a", "ümläute", "leer zeichen")]
            string firstname,
            [Values("a", "ümläute", "leer zeichen")]
            string lastname,
            [Values("a@b.c", "oskar.neuhuber@student.uibk.ac.at", "c3po+r2d2@example.com")]
            string email,
            [Values("1234+aA", "Passwd1!", "5Eg8@WG* Vjw@6BBu")]
            string password)
        {
            var countBefore = _manageUserPage.Entries.Count();
            Assert.IsFalse(_manageUserPage.Entries.Any(entry => entry.UserName.Equals(username)));
            var editDialog = _manageUserPage.OpenEditDialog("admin");
            
            editDialog.UserName = username;
            editDialog.FirstName = firstname;
            editDialog.LastName = lastname;
            editDialog.Email = email;
            editDialog.Password = password;
            editDialog.Save();

            _manageUserPage.WaitForSnackBar();

            Assert.AreEqual(countBefore, _manageUserPage.Entries.Count());
            Assert.IsTrue(_manageUserPage.Entries.Any(entry => entry.UserName.Equals(username)));
        }
        
        [TestCase("a b", "a", "a", "a@b.c", "")] // space in username
        [TestCase("abü", "a", "a", "a@b.c", "")] // umlaut in username
        [TestCase("", "a", "a", "a@b.c", "")] // empty username
        [TestCase("a", "", "a", "a@b.c", "")] // empty firstname
        [TestCase("a", "a", "", "a@b.c", "")] // empty lastname
        [TestCase("a", "a", "a", "", "")] // empty email
        [TestCase("a", "a", "a", "x@", "")] // invalid email
        [TestCase("a", "a", "a", "a@b.c", "1aB!")] // short password
        [TestCase("a", "a", "a", "a@b.c", "aB1111111")] // no special char in pw
        [TestCase("a", "a", "a", "a@b.c", "a!11111111")] // no big char in pw
        [TestCase("a", "a", "a", "a@b.c", "B!11111111")] // no small char in pw
        public void UpdateUserInvalid(string username, string firstname, string lastname, string email, string password)
        {
            var countBefore = _manageUserPage.Entries.Count();
            Assert.IsFalse(_manageUserPage.Entries.Any(entry => entry.UserName.Equals(username)));

            var editDialog = _manageUserPage.OpenEditDialog("admin");
            
            editDialog.UserName = username;
            editDialog.FirstName = firstname;
            editDialog.LastName = lastname;
            editDialog.Email = email;
            editDialog.Password = password;
            editDialog.Save();
            
            Assert.IsFalse(editDialog.SaveEnabled);

            Assert.AreEqual(countBefore, _manageUserPage.Entries.Count());
            Assert.IsFalse(_manageUserPage.Entries.Any(entry => entry.UserName.Equals(username)));
        }
        /*

        [TestCase("franz","Franz Supergau")]
        [TestCase("susi","Susi Kaufgern")]
        public void AssignUserToManagementAndLogin(string username, string fullName)
        {
            const string clientId = "management";
            var entries = _manageUserPage.Entries;
            var dialog = entries.First(entry => entry.ClientId.Equals(clientId)).OpenAssignDialog();
            
        
            dialog.Search(username);
            var found = dialog.Entries.First( entry =>entry.UserName == username );
            Assert.IsNotNull(found);
            found.Assign();
            dialog.Save();
            new WebDriverWait(_driver, TimeSpan.FromSeconds(5)).Until(_ => _manageUserPage.SnackBarDisplayed);

            _manageUserPage.Logout();
            var manageLoginPage = new ManageLoginPage(_driver, _managementRoot);
            manageLoginPage.ToggleWindowsAuth();
            manageLoginPage.StartLogin();
            var formAuthPage = new FormAuthPage(_driver, _authRoot);
            formAuthPage.Login(username, "Passwd1!");
            var securedPage = new SecuredPage(_driver, _managementRoot);
            Assert.AreEqual(fullName, securedPage.MyName);
        }*/
    }
}