using System;
using NUnit.Framework;
using Test.System.Pom;

namespace Test.System
{
    /// <summary>
    /// Simple Login Test using Form based and windows authentication.
    /// </summary>
    public class LoginTest : SeleniumTestBase
    {
        /// <summary>
        /// Form based authentication that should be successful.
        /// </summary>
        /// <param name="username">of user to authenticate</param>
        /// <param name="password">of user to authenticate</param>
        /// <param name="fullName">of user to authenticate</param>
        [TestCase("susi", "Passwd1!", "Susi Kaufgern")]
        [TestCase("admin", "Passwd1!", "Admin Istrator")]
        public void SuccessfulFormLogin(string username, string password, string fullName)
        {
            _driver.Navigate().GoToUrl(_managementRoot);
            ManageLoginPage manageLoginPage = new(_driver, _managementRoot);
            Assert.IsTrue(manageLoginPage.AllDisplayed());

            manageLoginPage.ToggleWindowsAuth();
            manageLoginPage.StartLogin();

            FormAuthPage formAuthPage = new(_driver, _authRoot);
            Assert.IsTrue(formAuthPage.AllDisplayed());

            formAuthPage.Login(username, password);

            Console.Out.WriteLine(_driver.Url);

            SecuredPage securedPage = new(_driver, _managementRoot);

            Assert.AreEqual(fullName, securedPage.MyName);
        }
        
        /// <summary>
        /// Windows authentication that should be successful using the windows identity of the current logged in
        /// windows user.
        /// </summary>
        [Test]
        public void SuccessfulWindowsAuthLogin()
        {
            _driver.Navigate().GoToUrl(_managementRoot);
            ManageLoginPage manageLoginPage = new(_driver, _managementRoot);
            Assert.IsTrue(manageLoginPage.AllDisplayed());
            
            manageLoginPage.StartLogin();

            SecuredPage securedPage = new(_driver, _managementRoot);

            Assert.AreEqual("Admin Istrator", securedPage.MyName);
        }
    }
}