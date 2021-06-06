using System;
using System.IdentityModel.Tokens.Jwt;
using System.IO;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using Management;
using Management.Data;
using Management.Data.Manager;
using Microsoft.Extensions.DependencyInjection;
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Appium;
using OpenQA.Selenium.Appium.Windows;
using OpenQA.Selenium.Support.UI;

namespace Test.System.ExampleClients
{
    public abstract class AppiumTestBase
    {
        protected WindowsDriver<WindowsElement> _driver = null!;
        private ZaaDbContext _zaaDbContext = null!;
        private SeleniumWebApplicationFactory<Startup>? _managementFactory;
        private IServiceScope? _managementScope;
        private string _app;
        private IISExpressServer _iisExpressServer = new();

        private static readonly string[] wpfRelativePath =
            {"example-clients", "WpfClient", "Client", "bin", "Debug", "net5.0-windows", "WpfClient.exe"};

        private static readonly string[] winFormsRelativePath =
            {"example-clients", "WindowsFormsClient", "WinFormsClient", "bin", "Debug", "net5.0-windows", "WinFormsClient.exe"};

        protected AppiumTestBase(string app)
        {
            _app = app;
        }

        [SetUp]
        public void Setup()
        {
            SetupDatabase();
            SetupAppium();
        }

        [TearDown]
        public void TearDown()
        {
            _zaaDbContext.Database.EnsureDeleted();
            _driver.Close();
            _driver = null!; 
        }
        
        
        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            _iisExpressServer.Start();
            SetupFactoriesAndManagers();
            _zaaDbContext.Database.EnsureDeleted();
        }

        [OneTimeTearDown]
        public void OneTimeTearDown()
        {
            _iisExpressServer.Stop();
            DisposeFactories();
        }
        
        private void SetupFactoriesAndManagers()
        {
            // Auth
            _managementFactory = new SeleniumWebApplicationFactory<Startup>();
            _managementScope = _managementFactory.Services.CreateScope();
            _zaaDbContext = _managementScope.ServiceProvider.GetRequiredService<ZaaDbContext>();
        }

        private void DisposeFactories()
        {
            // Auth
            _managementScope?.Dispose();
            _managementScope = null;
            _managementFactory?.Dispose();
            _managementFactory = null;
        }

        private void SetupAppium()
        {
            var appiumOptions = new AppiumOptions();
            appiumOptions.AddAdditionalCapability("app", AppPath());
            appiumOptions.AddAdditionalCapability("deviceName", "WindowsPC");
            appiumOptions.AddAdditionalCapability("platformName", "Windows");
            _driver = new WindowsDriver<WindowsElement>(new Uri("http://127.0.0.1:4723/wd/hub"), appiumOptions);
            _driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(5);
        }

        private void SetupDatabase()
        {
            _zaaDbContext.Database.EnsureCreated();
            try
            {
                Utilities.InitializeDbForAppium(_zaaDbContext);
            }
            catch (Exception)
            {
                Console.Error.WriteLine("Failed to insert data for test");
                throw;
            }
        }
        
        /// <summary>
        /// Determines the absolute path to the executable that will be tested
        /// </summary>
        /// <returns>Absolute path to the executable</returns>
        /// <exception cref="FileNotFoundException">exebutable not found</exception>
        private string AppPath()
        {
            string[] relativeAppPath = _app == "wpfClient" ? wpfRelativePath : winFormsRelativePath;
            
            var currentDir = AppContext.BaseDirectory;
            var parentDir = Directory.GetParent(currentDir);
            while (parentDir != null && parentDir.Exists && parentDir.Name.ToLower() != "zaa")
            {
                parentDir = parentDir.Parent;
            }

            if (parentDir != null && parentDir.Name.ToLower() == "zaa")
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

        /// <summary>
        /// Waits until the textarea identitify by <paramref name="id"/> has a content. Timeout: 20s
        /// </summary>
        /// <param name="id">If hte textare to check</param>
        private void WaitUntilTextareaIsNotEmpty(string id)
        {
            new WebDriverWait(_driver, TimeSpan.FromSeconds(20)).Until(driver =>
            {
                var token = driver.FindElement(By.XPath($"//*[@AutomationId=\"{id}\"]")).Text;
                return !string.IsNullOrEmpty(token);
            });
        }
        
        /// <summary>
        /// Checks if the tokens which are stored in the textareas identified by <paramref name="accessTokenId"/> and <paramref name="idTokenId"/>
        /// are valid
        /// </summary>
        /// <param name="accessTokenId">id of textarea</param>
        /// <param name="idTokenId">id of textarea</param>
        protected void AssertTokensAfterSuccessLogin(string accessTokenId, string idTokenId)
        {
            WaitUntilTextareaIsNotEmpty(accessTokenId);
            var accessTokenEdit = _driver.FindElementByAccessibilityId(accessTokenId);
            var idTokenEdit = _driver.FindElementByAccessibilityId(idTokenId);
            
            Assert.NotNull(accessTokenEdit);
            Assert.NotNull(idTokenEdit);
            
            Assert.IsFalse(string.IsNullOrEmpty(accessTokenEdit.Text));
            Assert.IsFalse(string.IsNullOrEmpty(idTokenEdit.Text));
            
            var parsedIdToken = (JwtSecurityToken) new JwtSecurityTokenHandler().ReadToken(idTokenEdit.Text);
            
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
        
        /// <summary>
        /// Checks the content of the textareas <paramref name="accessTokenId"/> and <paramref name="idTokenId"/>
        /// contain the content to determine that login has failed.
        /// </summary>
        /// <param name="accessTokenId">id of textarea</param>
        /// <param name="idTokenId">id of textarea</param>
        protected void AssertTokensAfterFailedLogin(string accessTokenId, string idTokenId)
        {
            WaitUntilTextareaIsNotEmpty(accessTokenId);
            var accessTokenEdit = _driver.FindElementByAccessibilityId(accessTokenId);
            var idTokenEdit = _driver.FindElementByAccessibilityId(idTokenId);
            
            Assert.NotNull(accessTokenEdit);
            Assert.NotNull(idTokenEdit);
            
            Assert.IsFalse(string.IsNullOrEmpty(accessTokenEdit.Text));
            Assert.IsFalse(string.IsNullOrEmpty(idTokenEdit.Text));
            
            StringAssert.AreEqualIgnoringCase("login failed", accessTokenEdit.Text);
            StringAssert.AreEqualIgnoringCase("login failed", idTokenEdit.Text);
        }
        
        /// <summary>
        /// Actions which has to be done to successfully login when the webview2 with the login form is displayed
        /// </summary>
        protected void SuccessFormLoginFlow()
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
        /// Clears the windowsIdentity property of the admin user
        /// </summary>
        protected async Task RemoveWindowsIdentityOfAdmin()
        {
            var userManager = _managementScope!.ServiceProvider.GetRequiredService<UserManager>();
            var admin = (await userManager.Load("admin"))!;
            admin.WindowsIdentity = "";
            await userManager.Save(admin);
        }
    }
}