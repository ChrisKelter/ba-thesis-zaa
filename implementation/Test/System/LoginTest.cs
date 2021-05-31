using System;
using NUnit.Framework;
using Test.System.Pom;

namespace Test.System
{
    public class LoginTest : SeleniumTestBase
    {
        
        [TestCase("susi", "Passwd1!", "Susi Kaufgern")]
        [TestCase("admin", "Passwd1!", "Admin Istrator")]
        public void SuccessfulFormLogin(string username, string password, string fullName)
        {
            _driver.Navigate().GoToUrl(_managementRoot);
            ManageLoginPage manageLoginPage = new(_driver, _managementRoot);
            Assert.IsTrue(manageLoginPage.AllDisplayed());

            manageLoginPage.ToggleWindowsAuth();
            manageLoginPage.StartLogin();

            AuthLoginPage authLoginPage = new(_driver, _authRoot);
            Assert.IsTrue(authLoginPage.AllDisplayed());

            authLoginPage.Login(username, password);

            Console.Out.WriteLine(_driver.Url);

            SecuredPage securedPage = new(_driver, _managementRoot);

            Assert.AreEqual(fullName, securedPage.MyName);
        }
    }
}