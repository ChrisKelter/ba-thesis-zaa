using System;
using System.IO;
using System.Text;
using Auth.Manager;
using Management;
using Management.Data;
using Management.Data.Manager;
using Microsoft.Extensions.DependencyInjection;
using NUnit.Framework;
using OpenQA.Selenium.Appium;
using OpenQA.Selenium.Appium.Windows;

namespace Test.System.ExampleClients
{
    public abstract class AppiumTestBase
    {
        protected WindowsDriver<WindowsElement> _driver = null!;
        private ZaaDbContext _zaaDbContext = null!;
        private SeleniumWebApplicationFactory<Startup>? _managementFactory;
        private IServiceScope? _managementScope;
        private SeleniumWebApplicationFactory<Auth.Startup>? _authFactory;
        private IServiceScope? _authScope;
        private string _app;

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
            _driver.Dispose();
            _driver = null!; 
        }
        
        
        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            SetupFactoriesAndManagers();
            _zaaDbContext.Database.EnsureDeleted();
        }

        [OneTimeTearDown]
        public void OneTimeTearDown()
        {
            DisposeFactories();
        }
        
        private void SetupFactoriesAndManagers()
        {
            // Management
            _managementFactory = new SeleniumWebApplicationFactory<Startup>();
            _managementScope = _managementFactory.Services.CreateScope();
            _zaaDbContext = _managementScope.ServiceProvider.GetRequiredService<ZaaDbContext>();

            // Auth
            _authFactory = new SeleniumWebApplicationFactory<Auth.Startup>();
            _authScope = _authFactory.Services.CreateScope();
        }

        private void DisposeFactories()
        {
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
    }
}