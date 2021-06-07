using System;
using System.Linq;
using System.Threading.Tasks;
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.Extensions;
using Test.System.Pom;

namespace Test.System
{
    /// <summary>
    /// Contains all Tests with all test cases regarding the login
    /// </summary>
    public class LoginTest : SeleniumTestBase
    {
        /// <summary>
        /// Logging in the user with <paramref name="username"/> and <paramref name="password"/> and checks if the flow ends with the secured page
        /// containing the <paramref name="fullName"/>.
        /// </summary>
        /// <param name="username">of the user to authenticate</param>
        /// <param name="password">of the user to authenticate</param>
        /// <param name="fullName">of the user to authenticate</param>
        /// <param name="authType">default is form, if set to windows windows authentication will be tried before</param>
        /// <param name="remainSingedIn">default false, if true check can access secured page in new tab</param>
        [TestCase("admin", "Passwd1!", "Admin Istrator")]
        [TestCase("admin", "Passwd1!", "Admin Istrator", "form", true)]
        public void SuccessfulFormLogin(string username, string password, string fullName, string authType = "form", bool remainSingedIn = false)
        {
            _driver.Navigate().GoToUrl(_managementRoot);
            ManageLoginPage manageLoginPage = new(_driver, _managementRoot);
            Assert.IsTrue(manageLoginPage.AllDisplayed());

            if (authType == "form")
                manageLoginPage.ToggleWindowsAuth();
            
            if (remainSingedIn)
                manageLoginPage.ToggleRemember();
            
            manageLoginPage.StartLogin();

            FormAuthPage formAuthPage = new(_driver, _authRoot);
            Assert.IsTrue(formAuthPage.AllDisplayed());

            formAuthPage.Login(username, password);

            SecuredPage securedPage = new(_driver, _managementRoot);
            Assert.AreEqual(fullName, securedPage.MyName);
            
            if (remainSingedIn)
                AssertRemainSingedIn(fullName);
            else 
                AssertRemainNotSingedIn();
        }

        /// <summary>
        /// Try in the user with <paramref name="username"/> and <paramref name="password"/> but expect failing login
        /// and checks if navigation to login results in redirecting to login page. if the <paramref name="authType"/>
        /// is not set to 'form' windows authentication will be used.
        /// </summary>
        /// <param name="username">of the user to authenticate</param>
        /// <param name="password">of the user to authenticate</param>
        /// <param name="message">expected form failing login</param>
        /// <param name="authType">default is form, if set to windows windows authentication will be tried before</param>
        /// <param name="remainSingedIn">default false, if true flow starts with remember login</param>
        [TestCase("klaus", "Passwd1!", "invalid credentials")]
        [TestCase("admin", "1234", "invalid credentials")]
        [TestCase("franz", "Passwd1!", "not authorized for product")]
        [TestCase("", "", null)]
        [TestCase("admin", "", null)]
        [TestCase("", "Passwd1!", null)]
        [TestCase("admin", "1234", "invalid credentials", "form", true)]
        public void FailedFormLogin(string username, string password, string? message, string authType = "form", bool remainSingedIn = false)
        {
            _driver.Navigate().GoToUrl(_managementRoot);
            ManageLoginPage manageLoginPage = new(_driver, _managementRoot);
            Assert.IsTrue(manageLoginPage.AllDisplayed());
            
            if (authType == "form") manageLoginPage.ToggleWindowsAuth();
            if (remainSingedIn) manageLoginPage.ToggleRemember();
            
            
            manageLoginPage.StartLogin();
            
            FormAuthPage formAuthPage = new(_driver, _authRoot);
            Assert.IsTrue(formAuthPage.AllDisplayed());
            
            formAuthPage.Login(username, password);
            if (message is null)
            {
                Assert.IsTrue(formAuthPage.MessageNotDisplayed());
                Assert.IsTrue(formAuthPage.AllDisplayed());
            }

            else
            {
                Assert.IsTrue(formAuthPage.MessageDisplayed(message));
            }
            
            // check failed login
            AssertFailedLogin();
        }
        
        /// <summary>
        /// Logging in using windows authentication and checks if the flow ends with the secured page
        /// containing the name "Admin Istrator". If <paramref name="remainSingedIn"/> the user will remain singed in.
        /// <param name="remainSingedIn">if true user will remain singed in</param>
        /// </summary>
        /// <param name="remainSingedIn">default false, if true flow starts with remember login</param>
        [TestCase(true)]
        [TestCase(false)]
        public void SuccessfulWindowsAuthLogin(bool remainSingedIn)
        {
            _driver.Navigate().GoToUrl(_managementRoot);
            ManageLoginPage manageLoginPage = new(_driver, _managementRoot);
            Assert.IsTrue(manageLoginPage.AllDisplayed());
            
            if (remainSingedIn) manageLoginPage.ToggleRemember();
            manageLoginPage.StartLogin();

            SecuredPage securedPage = new(_driver, _managementRoot);

            Assert.AreEqual("Admin Istrator", securedPage.MyName);
            if (remainSingedIn) AssertRemainSingedIn("Admin Istrator");
            else AssertRemainNotSingedIn();
        }

        /// <summary>
        /// Try to login using windows authentication. Before of the login the windowsIdentity property of the
        /// admin user will set to null so no user exists with the appropriate windowsIdentity and windows will fail.
        /// At the end the flow checks if navigation to login results in redirecting to login page.
        /// </summary>
        /// <param name="remainSingedIn">default false, if true flow starts with remember login</param>
        [TestCase(true)]
        [TestCase(false)]
        public async Task FailedWindowsAuthUserWithWindowsIdentityDoesNotExist(bool remainSingedIn)
        {
            await UpdateWindowsIdentity("admin", null);
            FailedWindowsAuth(remainSingedIn);
        }
        
        /// <summary>
        /// Try to login using windows authentication. Before of the login the windowsIdentity property of the
        /// admin user will set to null so no user exists with the appropriate windowsIdentity and windows auth will fail.
        /// The failed windowsAuth login leads to form login and logging in the user with <paramref name="username"/> and
        /// <paramref name="password"/> and checks if the flow ends with the secured page containing the <paramref name="name"/>.
        /// </summary>
        /// <param name="username">of user using form based authentication</param>
        /// <param name="password">of user using form based authentication</param>
        /// <param name="name">full name of the use rot authenticate</param>
        /// <param name="remainSingedIn">default false, if true flow starts with remember login</param>
        [TestCase("admin", "Passwd1!", "Admin Istrator")]
        [TestCase("admin", "Passwd1!", "Admin Istrator", true)]
        public async Task FailedWindowsAuthUserWithWindowsIdentityDoesNotExistAndSuccessfulFormLogin(string username, string password, string name, bool remainSingedIn = false)
        {
            await UpdateWindowsIdentity("admin", null);
            
            SuccessfulFormLogin(username, password, name, "windows", remainSingedIn);
        }

        /// <summary>
        /// Try to login using windows authentication. Before of the login the windowsIdentity property of the
        /// admin user will set to null so no user exists with the appropriate windowsIdentity and windows auth will fail.
        /// The failed windowsAuth login leads to form login and tries logging in the user with <paramref name="username"/> and
        /// <paramref name="password"/> and checks if the login failed at the end by navigating to the secured page
        /// which should lead to an redirect to the login page. 
        /// </summary>
        /// <param name="username">of the user to authenticate</param>
        /// <param name="password">of the user to authenticate</param>
        /// <param name="message">expected from failed form login</param>
        /// <param name="remainSingedIn">default false, if true flow starts with remember login</param>
        [TestCase("klaus", "Passwd1!", "invalid credentials")]
        [TestCase("admin", "1234", "invalid credentials")]
        [TestCase("franz", "Passwd1!", "not authorized for product")]
        [TestCase("", "", null)]
        [TestCase("admin", "", null)]
        [TestCase("", "Passwd1!", null)]
        [TestCase("admin", "1234", "invalid credentials", true)]
        public async Task FailedWindowsAuthUserWithWindowsIdentityDoesNotExistAndFailedFormLogin(string username, string password, string? message, bool remainSingedIn = false)
        {
            await UpdateWindowsIdentity("admin", null);
            
            FailedFormLogin(username, password, message, "windows", remainSingedIn);
        }
        
        /// <summary>
        /// Try to login using windows authentication. Before of the login the windowsIdentity property of the
        /// admin user will set to null and the windowsIdentity of the user 'franz' will be set which does not have
        /// the permission to access the management service, so the login will fail. Checks at the end if the login failed
        /// by navigating to the secured page which should lead to an redirect to the login page. 
        /// </summary>
        /// <param name="remainSingedIn">default false, if true flow starts with remember login</param>
        [TestCase(true)]
        [TestCase(false)]
        public async Task FailedWindowsAuthUserNoPermissionToAccessManagement(bool remainSingedIn)
        {
            await UpdateWindowsIdentity("admin", null);
            await UpdateWindowsIdentity("franz",
                $"{Environment.GetEnvironmentVariable("UserDomain")}\\{Environment.GetEnvironmentVariable("UserName")}");
            
            FailedWindowsAuth(remainSingedIn);
        }

        /// <summary>
        /// Try to login using windows authentication. Before of the login the windowsIdentity property of the
        /// admin user will set to null and the windowsIdentity of the user 'franz' will be set which does not have
        /// the permission to access the management service, so the login will fail. 
        /// The failed windowsAuth login leads to form login and logging in the user with <paramref name="username"/> and
        /// <paramref name="password"/> and checks if the flow ends with the secured page containing the <paramref name="name"/>.
        /// </summary>
        /// <param name="username">of the user to authenticate</param>
        /// <param name="password">of the user to authenticate</param>
        /// <param name="name">full name of the user to authenticate</param>
        /// <param name="remainSingedIn">default false, if true flow starts with remember login</param>
        /// <returns></returns>
        [TestCase("admin", "Passwd1!", "Admin Istrator")]
        [TestCase("admin", "Passwd1!", "Admin Istrator", true)]
        public async Task FailedWindowsAuthUserNoPermissionToAccessManagementAndSuccessfulFormLogin(string username, string password, string name, bool remainSingedIn = false)
        {
            await UpdateWindowsIdentity("admin", null);
            await UpdateWindowsIdentity("franz",
                $"{Environment.GetEnvironmentVariable("UserDomain")}\\{Environment.GetEnvironmentVariable("UserName")}");

            SuccessfulFormLogin(username, password, name, "windows", remainSingedIn);
        }
        
        /// <summary>
        /// Try to login using windows authentication. Before of the login the windowsIdentity property of the
        /// admin user will set to null and the windowsIdentity of the user 'franz' will be set which does not have
        /// the permission to access the management service, so the login will fail.
        /// The failed windowsAuth login leads to form login and tries logging in the user with <paramref name="username"/> and
        /// <paramref name="password"/> and checks if the login failed at the end by navigating to the secured page
        /// which should lead to an redirect to the login page. 
        /// </summary>
        /// <param name="username">of the user to authenticate</param>
        /// <param name="password">of the user to authenticate</param>
        /// <param name="message">expected form failing login</param>
        /// <param name="remainSingedIn">default false, if true flow starts with remember login</param>
        /// <returns></returns>
        [TestCase("klaus", "Passwd1!", "invalid credentials")]
        [TestCase("admin", "1234", "invalid credentials")]
        [TestCase("franz", "Passwd1!", "not authorized for product")]
        [TestCase("", "", null)]
        [TestCase("admin", "", null)]
        [TestCase("", "Passwd1!", null)]
        [TestCase("admin", "1234", "invalid credentials", true)]
        public async Task FailedWindowsAuthUserNoPermissionToAccessManagementAndFailedFormLogin(string username,
            string password, string? message, bool remainSingedIn = true)
        {
            await UpdateWindowsIdentity("admin", null);
            await UpdateWindowsIdentity("franz",
                $"{Environment.GetEnvironmentVariable("UserDomain")}\\{Environment.GetEnvironmentVariable("UserName")}");
            
            FailedFormLogin(username, password, message, "windows", remainSingedIn);
        }
        
        
        // ++++++++++++++++++++++++ Helper Methods ++++++++++++++++++++++++++++++
        
        /// <summary>
        /// Updates the windowsIdentity of the user with the <paramref name="userName"/> with the value of <paramref name="windowsIdentity"/>
        /// </summary>
        /// <param name="userName">of the user</param>
        /// <param name="windowsIdentity">for the user</param>
        /// <exception cref="NotFoundException">if user with <paramref name="userName"/> not found</exception>
        private async Task UpdateWindowsIdentity(string userName, string? windowsIdentity)
        {
            var user = await _userManager.Load(userName);
            if (user is not null)
            {
                user.WindowsIdentity = windowsIdentity;
                await _userManager.Save(user);
            }

            else
            {
                throw new NotFoundException($"There exists no user with username '{userName}'");
            }
        }

        /// <summary>
        /// Checks if the navigation to the managementRoot page the page is redirecting to the login page and
        /// not to the secured management page
        /// </summary>
        private void AssertFailedLogin()
        {
            _driver.Navigate().GoToUrl(_managementRoot);
            ManageLoginPage manageLoginPageAfterFailedLogin = new(_driver, _managementRoot);
            Assert.IsTrue(manageLoginPageAfterFailedLogin.AllDisplayed());
        }
        
        /// <summary>
        /// Contains the failed WindowsAuth login flow with the check that login has failed.
        /// </summary>
        private void FailedWindowsAuth(bool remainSingedIn = false)
        {
            _driver.Navigate().GoToUrl(_managementRoot);
            ManageLoginPage manageLoginPage = new(_driver, _managementRoot);
            Assert.IsTrue(manageLoginPage.AllDisplayed());
            
            if (remainSingedIn) manageLoginPage.ToggleRemember();
            
            manageLoginPage.StartLogin();

            FormAuthPage formAuthPage = new(_driver, _authRoot);
            Assert.IsTrue(formAuthPage.AllDisplayed());

            // check failed login
            AssertFailedLogin();
        }

        /// <summary>
        /// Checks when accessing the start page of the management service in a new browser tab
        /// an redirect to the login page will be performed and displayed.
        /// </summary>
        private void AssertRemainNotSingedIn()
        {
            OpenNewTab();
            ManageLoginPage manageLoginPage = new(_driver, _managementRoot);
            Assert.IsTrue(manageLoginPage.AllDisplayed());
        }

        /// <summary>
        /// Checks if in the start page of the management service which will be opened in a new tab
        /// contains the <paramref name="fullName"/> of the authenticated user.
        /// </summary>
        /// <param name="fullName">of the authenticated user</param>
        private void AssertRemainSingedIn(string fullName)
        {
            OpenNewTab();
            SecuredPage securedPage = new(_driver, _managementRoot);
            Assert.AreEqual(fullName, securedPage.MyName);
        } 
        
        [Test]
        public void SuccessfulWindowsAuth()
        {
            _driver.Navigate().GoToUrl(_managementRoot);
            ManageLoginPage manageLoginPage = new(_driver, _managementRoot);
            Assert.IsTrue(manageLoginPage.AllDisplayed());
            manageLoginPage.StartLogin();

            SecuredPage securedPage = new(_driver, _managementRoot);

            Assert.AreEqual("Admin Istrator", securedPage.MyName);
        }

        /// <summary>
        /// Opens management service in new browser tab
        /// </summary>
        private void OpenNewTab()
        {
            // hacky way to open new tab without a new session (window.open copies session storage to new tab)
            _driver.ExecuteJavaScript($"let a= document.createElement('a'); a.target= '_blank'; a.href= '{_managementRoot}'; a.click();");
            var tabs = _driver.WindowHandles.ToList();
            _driver.SwitchTo().Window(tabs[1]);
        }
    }
}