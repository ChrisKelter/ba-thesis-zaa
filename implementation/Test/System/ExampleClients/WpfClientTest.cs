using System;
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace Test.System.ExampleClients
{
    public class WpfClientTest : AppiumTestBase
    {
        public WpfClientTest() : base("wpfClient")
        {
        }

        /// <summary>
        /// The admin user will be authenticated with using form based authentication.
        /// it will be checked if he id token contains information about the admin user and
        /// if the access token has native as audience.
        /// </summary>
        [Test]
        public void SuccessFormLogin()
        {
            _driver.Manage().Window.Maximize();
            new WebDriverWait(_driver, TimeSpan.FromSeconds(20)).Until(driver =>
                driver.FindElements(By.XPath("//*[@AutomationId=\"FormLoginButton\"]")).Count > 0);
            var formLoginButton = _driver.FindElementByAccessibilityId("FormLoginButton");
            formLoginButton.Click();

            SuccessFormLoginFlow();
            
            AssertTokensAfterSuccessLogin("accessToken", "idToken");
        }

        /// <summary>
        /// Starts the windows authentication and authenticates the admin.
        /// Checks if the id token contains information about the admin user and if
        /// the access token has native as audience.
        /// </summary>
        [Test]
        public void SuccessWindowsAuth()
        {
            _driver.Manage().Window.Maximize();
            var formLoginButton = _driver.FindElementByAccessibilityId("WinAuthLoginButton");
            formLoginButton.Click();

            new WebDriverWait(_driver, TimeSpan.FromSeconds(15)).Until(driver => formLoginButton.Enabled);

            AssertTokensAfterSuccessLogin("accessToken", "idToken");
        }

        /// <summary>
        /// Thrives the windows authentication but no user with the required windows identity exists and so
        /// the form based authentication will be displayed.
        /// The admin will be authenticated and it will be checked if he id token contains
        /// information about the admin user and if the access token has native as audience.
        /// </summary>
        [Test]
        public void FailedWindowsAuthAndContinueWithFormAuth()
        {
            RemoveWindowsIdentityOfAdmin();
            _driver.Manage().Window.Maximize();
            
            var formLoginButton = _driver.FindElementByAccessibilityId("WinAuthLoginButton");
            formLoginButton.Click();

            // wait until form for login will display because no user is not logged in
            SuccessFormLoginFlow();

            AssertTokensAfterSuccessLogin("accessToken", "idToken");
        }

        /// <summary>
        /// Starts the form based authentication and uses wrong credentials. After getting an
        /// failed login message the webview with the authentication form will be closes and the authentication
        /// has been canceled. 
        /// </summary>
        [Test]
        public void CloseWebViewBeforeSuccessFullyLoggedIn()
        {
            _driver.Manage().Window.Maximize();
            var formLoginButton = _driver.FindElementByAccessibilityId("FormLoginButton");
            formLoginButton.Click();

            new WebDriverWait(_driver, TimeSpan.FromSeconds(20)).Until(driver => driver.WindowHandles.Count > 1);

            var webViewWindow = _driver.WindowHandles[0];
            _driver.SwitchTo().Window(webViewWindow);
            new WebDriverWait(_driver, TimeSpan.FromSeconds(20)).Until(driver => driver.FindElements(By.XPath("//*[@AutomationId=\"login\"]")).Count > 0);

            var usernameInputs = _driver.FindElementByAccessibilityId("username");
            var passwordInputs = _driver.FindElementByAccessibilityId("password");
            var loginButtons = _driver.FindElementByAccessibilityId("login");
            
            Assert.NotNull(usernameInputs);
            Assert.NotNull(passwordInputs);
            Assert.NotNull(loginButtons);

            usernameInputs.SendKeys("franz");
            passwordInputs.SendKeys("1234");
            loginButtons.Click();
            
            new WebDriverWait(_driver, TimeSpan.FromSeconds(20)).Until(driver => driver.FindElements(By.XPath("//*[@ClassName=\"View\"]/Document[@Name=\"ZAA Login\"]/Group/Text[@Name=\"invalid credentials\"]")).Count > 0);
            
            // close webview
            _driver.FindElementByAccessibilityId("WebAuthentication").SendKeys(Keys.Alt + Keys.F4);

            new WebDriverWait(_driver, TimeSpan.FromSeconds(20)).Until(driver => driver.WindowHandles.Count == 1);
            _driver.SwitchTo().Window(_driver.WindowHandles[0]);
            
            AssertTokensAfterFailedLogin("accessToken", "idToken");
        }
    }
}