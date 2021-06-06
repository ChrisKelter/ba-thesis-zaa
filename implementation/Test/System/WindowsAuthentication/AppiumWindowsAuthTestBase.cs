using System;
using System.Diagnostics;
using System.IdentityModel.Tokens.Jwt;
using System.IO;
using System.Linq;
using System.Security.Claims;
using System.Text;
using Management;
using Management.Data;
using Microsoft.Extensions.DependencyInjection;
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Appium;
using OpenQA.Selenium.Appium.Windows;
using OpenQA.Selenium.Support.UI;

namespace Test.System.WindowsAuthentication
{
    public abstract class AppiumWindowsAuthTestBase
    {
        protected WindowsDriver<WindowsElement> _driver = null!;
        private ZaaDbContext _zaaDbContext = null!;
        
        private SeleniumWebApplicationFactory<Startup>? _managementFactory;
        private IServiceScope? _managementScope;
        private SeleniumWebApplicationFactory<Auth.Startup>? _authFactory;
        private IServiceScope? _authScope;

        private IISExpressServer _iisExpressServer = new IISExpressServer();

        [SetUp]
        public void Setup()
        {
            SetupDatabase();
            SetupChromeAppium();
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
            SetupFactoriesAndManagers();
            _zaaDbContext.Database.EnsureDeleted();
            _iisExpressServer.Start();
        }

        [OneTimeTearDown]
        public void OneTimeTearDown()
        {
            DisposeFactories();
            _iisExpressServer.Stop();
        }
        
        private void SetupFactoriesAndManagers()
        {
            // Management
            _managementFactory = new SeleniumWebApplicationFactory<Startup>();
            _managementScope = _managementFactory.Services.CreateScope();
            _zaaDbContext = _managementScope.ServiceProvider.GetRequiredService<ZaaDbContext>();

            // Auth
            /*_authFactory = new SeleniumWebApplicationFactory<Auth.Startup>();
            _authScope = _authFactory.Services.CreateScope();
            _zaaDbContext = _authScope.ServiceProvider.GetRequiredService<ZaaDbContext>();*/
        }

        private void DisposeFactories()
        {
            // Management
            _managementScope?.Dispose();
            _managementScope = null;
            _managementFactory?.Dispose();
            _managementFactory = null;
            
            // Auth
            /*_authScope?.Dispose();
            _authScope = null;
            _authFactory?.Dispose();
            _authFactory = null;*/
        }

        private void SetupChromeAppium()
        {
            var appiumOptions = new AppiumOptions();
            appiumOptions.AddAdditionalCapability("app", "C:/Program Files (x86)/Google/Chrome/Application/chrome.exe");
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
    }
}