using System;
using System.IdentityModel.Tokens.Jwt;
using System.IO;
using System.Linq;
using System.Security.Claims;
using System.Text;
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Appium;
using OpenQA.Selenium.Appium.Windows;
using OpenQA.Selenium.Edge;
using OpenQA.Selenium.Support.UI;

namespace Test
{
    /// <summary>
    /// Contains the Appium System tests using the example WindowsForms Client to verify the correctness 
    /// the different types of authentication of the ZAA using WindowsForms Clients.
    /// </summary>
    [TestFixture]
    public class WinFormsTests
    {
        private WindowsDriver<WindowsElement> _driver;
        private static readonly string[] relativeAppPath = new[] {"WinFormsClient", "bin", "Debug", "net5.0-windows", "WinFormsClient.exe"};

        
        [SetUp]
        public void Setup()
        {
            var appiumOptions = new AppiumOptions();
            appiumOptions.AddAdditionalCapability("app", AppPath());
            appiumOptions.AddAdditionalCapability("deviceName", "WindowsPC");
            appiumOptions.AddAdditionalCapability("platformName", "Windows");
            _driver = new WindowsDriver<WindowsElement>(new Uri("http://127.0.0.1:4723/wd/hub"), appiumOptions);
            _driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(5);
        }

        [TearDown]
        public void TearDown()
        {
            _driver.Dispose();
            _driver = null;
        }

        private void AssertTokensAfterSuccessLogin()
        {
            WaitUntilTextareaIsNotEmpty("access_token");
            var accessTokenEdit = _driver.FindElementByAccessibilityId("access_token");
            var idTokenEdit = _driver.FindElementByAccessibilityId("id_token");
            
            Assert.NotNull(accessTokenEdit);
            Assert.NotNull(idTokenEdit);
            
            Assert.IsFalse(string.IsNullOrEmpty(accessTokenEdit.Text));
            Assert.IsFalse(string.IsNullOrEmpty(idTokenEdit.Text));
            
            var parsedAccessToken = (JwtSecurityToken) new JwtSecurityTokenHandler().ReadToken(accessTokenEdit.Text);
            var parsedIdToken = (JwtSecurityToken) new JwtSecurityTokenHandler().ReadToken(idTokenEdit.Text);
            
            CollectionAssert.Contains(parsedAccessToken.Audiences.ToList(), "native");
            var claimsList = parsedIdToken.Claims.Cast<Claim>().ToList();
            var nickNameClaim = claimsList.FirstOrDefault(c => c.Type == "nickname");
            var givenNameClaim = claimsList.FirstOrDefault(c => c.Type == "given_name");
            var familyNameClaim =claimsList.FirstOrDefault(c => c.Type == "family_name"); 
            
            Assert.NotNull(nickNameClaim);
            Assert.NotNull(givenNameClaim);
            Assert.NotNull(familyNameClaim);
            
            StringAssert.AreEqualIgnoringCase("admin", nickNameClaim.Value);
            StringAssert.AreEqualIgnoringCase("Admin", givenNameClaim.Value);
            StringAssert.AreEqualIgnoringCase("Istrator", familyNameClaim.Value);
        }

        private void AssertTokensAfterFailedLogin()
        {
            WaitUntilTextareaIsNotEmpty("access_token");
            var accessTokenEdit = _driver.FindElementByAccessibilityId("access_token");
            var idTokenEdit = _driver.FindElementByAccessibilityId("id_token");
            
            Assert.NotNull(accessTokenEdit);
            Assert.NotNull(idTokenEdit);
            
            Assert.IsFalse(string.IsNullOrEmpty(accessTokenEdit.Text));
            Assert.IsFalse(string.IsNullOrEmpty(idTokenEdit.Text));
            
            StringAssert.AreEqualIgnoringCase("login failed", accessTokenEdit.Text);
            StringAssert.AreEqualIgnoringCase("login failed", idTokenEdit.Text);
        }

        private void SuccessFormLoginFlow()
        {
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

            usernameInputs.SendKeys("admin");
            passwordInputs.SendKeys("Passwd1!");
            loginButtons.Click();
            
            new WebDriverWait(_driver, TimeSpan.FromSeconds(20)).Until(driver => driver.WindowHandles.Count == 1);
            _driver.SwitchTo().Window(_driver.WindowHandles[0]);
        }

        /// <summary>
        /// The admin user will be authenticated with using form based authentication.
        /// it will be checked if he id token contains information about the admin user and
        /// if the access token has native as audience.
        /// </summary>
        [Test]
        public void SuccessFormLogin()
        {
            var formLoginButton = _driver.FindElementByAccessibilityId("formLoginButton");
            formLoginButton.Click();

            SuccessFormLoginFlow();
            
            AssertTokensAfterSuccessLogin();
        }

        /// <summary>
        /// Starts the windows authentication and authenticates the admin.
        /// Checks if the id token contains information about the admin user and if
        /// the access token has native as audience.
        /// </summary>
        [Test]
        public void SuccessWindowsAuth()
        {
            var formLoginButton = _driver.FindElementByAccessibilityId("winAuthLoginButton");
            formLoginButton.Click();

            new WebDriverWait(_driver, TimeSpan.FromSeconds(15)).Until(driver => formLoginButton.Enabled);

            AssertTokensAfterSuccessLogin();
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
            var formLoginButton = _driver.FindElementByAccessibilityId("winAuthLoginButton");
            formLoginButton.Click();

            // wait until form for login will display because no user is not logged in
            SuccessFormLoginFlow();

            AssertTokensAfterSuccessLogin();
        }

        /// <summary>
        /// Starts the form based authentication and uses wrong credentials. After getting an
        /// failed login message the webview with the authentication form will be closes and the authentication
        /// has been canceled. 
        /// </summary>
        [Test]
        public void CloseWebViewBeforeSuccessFullyLoggedIn()
        {
            var formLoginButton = _driver.FindElementByAccessibilityId("formLoginButton");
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
            
            // close webview2 with form login
            _driver.FindElementByAccessibilityId("WebAuthentication").SendKeys(Keys.Alt + Keys.F4);
            
            // wait until just 1 window is remaining
            new WebDriverWait(_driver, TimeSpan.FromSeconds(20)).Until(driver => driver.WindowHandles.Count == 1);
            _driver.SwitchTo().Window(_driver.WindowHandles[0]);
            
            AssertTokensAfterFailedLogin();
        }
        
        /// <summary>
        /// Determines the absolute path to the executable that should be tested with Appium
        /// </summary>
        /// <returns>Absolute path</returns>
        /// <exception cref="FileNotFoundException">If the path could not be obtained or the executable does not exist</exception>
        private static string AppPath()
        {
            var currentDir = AppContext.BaseDirectory;
            var parentDir = Directory.GetParent(currentDir);
            while (parentDir != null && parentDir.Exists && parentDir.Name.ToLower() != "windowsformsclient")
            {
                parentDir = parentDir.Parent;
            }

            if (parentDir != null && parentDir.Name.ToLower() == "windowsformsclient")
            {
                StringBuilder stringBuilder = new StringBuilder();
                stringBuilder.Append(parentDir.FullName);
                foreach (var pathPart in relativeAppPath)
                {
                    stringBuilder.Append(Path.DirectorySeparatorChar);
                    stringBuilder.Append(pathPart);
                }

                if (File.Exists(stringBuilder.ToString()))
                    return stringBuilder.ToString();
                
                throw new FileNotFoundException("executable does not exist");
            }

            throw new FileNotFoundException("failed to step backward to get absolute path to executable");
        }
        
        private void WaitUntilTextareaIsNotEmpty(string id)
        {
            new WebDriverWait(_driver, TimeSpan.FromSeconds(20)).Until(driver =>
            {
                var token = driver.FindElement(By.XPath($"//*[@AutomationId=\"{id}\"]")).Text;
                return !string.IsNullOrEmpty(token);
            });
        }
    }
}