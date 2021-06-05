using System;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace Test.System.ExampleClients
{
    public class WpfClientTest : AppiumTestBase
    {
        private readonly string closeWebViewXPath =
            "//*[@AutomationId=\"WebAuthentication\"][@Name=\"Logging In\"]/TitleBar[@AutomationId=\"TitleBar\"]/Button[@Name=\"Schließen\"]";

        
        public WpfClientTest() : base("wpfClient")
        {
        }
        
        private void AssertTokensAfterSuccessLogin()
        {
            var accessTokenEdit = _driver.FindElementByAccessibilityId("accessToken");
            var idTokenEdit = _driver.FindElementByAccessibilityId("idToken");
            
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
            
            StringAssert.AreEqualIgnoringCase("admin", nickNameClaim?.Value);
            StringAssert.AreEqualIgnoringCase("Admin", givenNameClaim?.Value);
            StringAssert.AreEqualIgnoringCase("Istrator", familyNameClaim?.Value);
        }

        private void AssertTokensAfterFailedLogin()
        {
            var accessTokenEdit = _driver.FindElementByAccessibilityId("accessToken");
            var idTokenEdit = _driver.FindElementByAccessibilityId("idToken");
            
            Assert.NotNull(accessTokenEdit);
            Assert.NotNull(idTokenEdit);
            
            Assert.IsTrue(string.IsNullOrEmpty(accessTokenEdit.Text));
            Assert.IsTrue(string.IsNullOrEmpty(idTokenEdit.Text));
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
            new WebDriverWait(_driver, TimeSpan.FromSeconds(20)).Until(driver =>
                driver.FindElements(By.XPath("//*[@AutomationId=\"FormLoginButton\"]")).Count > 0);
            var formLoginButton = _driver.FindElementByAccessibilityId("FormLoginButton");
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
            var formLoginButton = _driver.FindElementByAccessibilityId("WinAuthLoginButton");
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
            var formLoginButton = _driver.FindElementByAccessibilityId("WinAuthLoginButton");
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

            var closeWebViewButton = _driver.FindElementsByXPath(this.closeWebViewXPath).FirstOrDefault();
            Assert.NotNull(closeWebViewButton);
            
            closeWebViewButton?.Click();

            new WebDriverWait(_driver, TimeSpan.FromSeconds(20)).Until(driver => driver.WindowHandles.Count == 1);
            _driver.SwitchTo().Window(_driver.WindowHandles[0]);
            
            AssertTokensAfterFailedLogin();
        }

        private void WaitUntilTokensAreInsertedIntoTextForms()
        {
            new WebDriverWait(_driver, TimeSpan.FromSeconds(20)).Until(driver =>
            {
                var token = driver.FindElement(By.XPath("//*[@AutomationId=\"accessToken\"]")).Text;
                return !astring.IsNullOrEmpty(token);
            });
        }
    }
}