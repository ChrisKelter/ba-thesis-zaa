using System;
using System.Net.Http;
using Auth.Manager;
using Management;
using Management.Data.Manager;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Firefox;
using OpenQA.Selenium.Remote;
using OpenQA.Selenium.Support.UI;

namespace Test.System
{
    public class SeleniumTest
    {
        // Management
        private SeleniumWebApplicationFactory<Startup>? _managementFactory;
        private IServiceScope? _managementScope;
        private ProductManager _productManager = null!;
        private UserManager _userManager = null!;

        // Auth
        private SeleniumWebApplicationFactory<Auth.Startup>? _authFactory;
        private IServiceScope? _authScope;
        private AuthManager _authManager = null!;
        
        [SetUp]
        public void SetupTest()
        {
            // Management
            _managementFactory = new SeleniumWebApplicationFactory<Startup>();
            _managementScope = _managementFactory.Services.CreateScope();
            _productManager = _managementScope.ServiceProvider.GetRequiredService<ProductManager>();
            _userManager = _managementScope.ServiceProvider.GetRequiredService<UserManager>();
            
            // Auth
            /*_authFactory = new SeleniumWebApplicationFactory<Auth.Startup>();
            _authScope = _authFactory.Services.CreateScope();
            _authManager = _authScope.ServiceProvider.GetRequiredService<AuthManager>();*/
        }

        [TearDown]
        public void TearDownTest()
        {
            //_managementFactory?.Server.Host.Dispose();
            //_authFactory?.Server.Host.Dispose();
            
            // Management
            _managementScope?.Dispose();
            _managementScope = null;
            _managementFactory?.Dispose();
            _managementFactory = null;
            
            // Auth
            _authScope?.Dispose();
            _authScope = null;
            _authFactory?.Dispose();
            _authFactory = null;
        }
        
        [Test]
        public void TestWithFirefoxDriver()
        {
            HttpClient? client = _managementFactory?.CreateClient();
            HttpClient? authClient = _authFactory?.CreateClient();
            
            FirefoxProfile profile = new FirefoxProfile();
            profile.AcceptUntrustedCertificates = true;
            profile.AssumeUntrustedCertificateIssuer = false;
            FirefoxOptions options = new FirefoxOptions();
            options.Profile = profile;
            options.AddArgument("--ignore-certificate-errors");
            
            var ffOptions = new FirefoxOptions();
            ffOptions.AcceptInsecureCertificates = true;

            using (var driver = new FirefoxDriver(ffOptions))
            {
                driver.Navigate().GoToUrl(_managementFactory?.RootUri);
                var link = driver.FindElement(By.PartialLinkText("TFS Test API"));
                var jsToBeExecuted = $"window.scroll(0, {link.Location.Y});";
                ((IJavaScriptExecutor)driver).ExecuteScript(jsToBeExecuted);
                var wait = new WebDriverWait(driver, TimeSpan.FromMinutes(1));
                var clickableElement = wait.Until(ExpectedConditions.ElementToBeClickable(By.PartialLinkText("TFS Test API")));
                clickableElement.Click();
            }
        }
    }
}