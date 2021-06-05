using System;
using System.Linq;
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Appium;
using OpenQA.Selenium.Appium.Windows;
using OpenQA.Selenium.Edge;
using OpenQA.Selenium.Support.UI;

namespace Test
{
    [TestFixture]
    public class Tests
    {
        private WindowsDriver<WindowsElement> _driver;
        //
        //private readonly string appLocation = "Microsoft.WindowsCalculator_8wekyb3d8bbwe!App";

        
        private readonly string appLocation =
            "C:/Users/chris/Documents/Studium/zaa/example-clients/WindowsFormsClient/WinFormsClient/bin/Debug/net5.0-windows/WinFormsClient.exe";

        /*private readonly string usernameInputXPath =
            "//*[@AutomationId=\"WebAuthentication\"][@Name=\"Logging In\"]/Pane[starts-with(@ClassName,\"WindowsForms10\")]/Pane[@ClassName=\"Chrome_WidgetWin_0\"]/Pane[@Name=\"ZAA Login\"][@ClassName=\"Chrome_WidgetWin_1\"]/Pane[@Name=\"ZAA Login - Microsoft Edge\"][@ClassName=\"BrowserRootView\"]/Pane[@Name=\"Microsoft Edge\"][@ClassName=\"NonClientView\"]/Pane[@ClassName=\"BrowserView\"]/Pane[@ClassName=\"View\"]/Pane[@ClassName=\"View\"]/Pane[@ClassName=\"View\"]/Document[@Name=\"ZAA Login\"]/Group/Edit[@AutomationId=\"username\"][@Name=\"User\"]";

        private readonly string passwordInputXPath =
            "//*[@AutomationId=\"WebAuthentication\"][@Name=\"Logging In\"]/Pane[starts-with(@ClassName,\"WindowsForms10\")]/Pane[@ClassName=\"Chrome_WidgetWin_0\"]/Pane[@Name=\"ZAA Login\"][@ClassName=\"Chrome_WidgetWin_1\"]/Pane[@Name=\"ZAA Login - Microsoft Edge\"][@ClassName=\"BrowserRootView\"]/Pane[@Name=\"Microsoft Edge\"][@ClassName=\"NonClientView\"]/Pane[@ClassName=\"BrowserView\"]/Pane[@ClassName=\"View\"]/Pane[@ClassName=\"View\"]/Pane[@ClassName=\"View\"]/Document[@Name=\"ZAA Login\"]/Group/Edit[@AutomationId=\"password\"][@Name=\"Password\"]";

        private readonly string loginButtonXPath =
            "//*[@AutomationId=\"WebAuthentication\"][@Name=\"Logging In\"]/Pane[starts-with(@ClassName,\"WindowsForms10\")]/Pane[@ClassName=\"Chrome_WidgetWin_0\"]/Pane[@Name=\"ZAA Login\"][@ClassName=\"Chrome_WidgetWin_1\"]/Pane[@Name=\"ZAA Login - Microsoft Edge\"][@ClassName=\"BrowserRootView\"]/Pane[@Name=\"Microsoft Edge\"][@ClassName=\"NonClientView\"]/Pane[@ClassName=\"BrowserView\"]/Pane[@ClassName=\"View\"]/Pane[@ClassName=\"View\"]/Pane[@ClassName=\"View\"]/Document[@Name=\"ZAA Login\"]/Group/Button[@AutomationId=\"login\"][@Name=\"Login\"]";
*/
        [OneTimeSetUp]
        public void Setup()
        {
            var appiumOptions = new AppiumOptions();
            appiumOptions.AddAdditionalCapability("app", appLocation);
            appiumOptions.AddAdditionalCapability("deviceName", "WindowsPC");
            appiumOptions.AddAdditionalCapability("platformName", "Windows");
            _driver = new WindowsDriver<WindowsElement>(new Uri("http://127.0.0.1:4723/wd/hub"), (AppiumOptions)appiumOptions);
            _driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(5);
        }

        [OneTimeTearDown]
        public void TearDown()
        {
            _driver.Dispose();
            _driver = null;
        }

        [Test]
        public void Test1()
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

            usernameInputs.SendKeys("admin");
            passwordInputs.SendKeys("Passwd1!");
            loginButtons.Click();
            
            new WebDriverWait(_driver, TimeSpan.FromSeconds(20)).Until(driver => driver.WindowHandles.Count == 1);
            _driver.SwitchTo().Window(_driver.WindowHandles[0]);

            new WebDriverWait(_driver, TimeSpan.FromSeconds(20));
            Assert.True(true);
        }
    }
}