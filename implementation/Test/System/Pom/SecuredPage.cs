using System;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace Test.System.Pom
{
    public class SecuredPage : Pom
    {
        private IWebElement MenuButton => _driver.FindElement(By.Id("menu-button"));

        private IWebElement? SnackBar
        {
            get
            {
                try
                {
                    return _driver.FindElement(By.TagName("simple-snack-bar"));
                }
                catch (NoSuchElementException)
                {
                    return null;
                }
            }
        }

        private readonly IWebDriver _driver;

        public SecuredPage(IWebDriver driver, string root, string path = "") : base(driver, $"{root}/secured{path}")
        {
            _driver = driver;
        }

        public string MyName => MenuButton.Text.Replace(" more_vert", "");

        public void ToggleMenu() => MenuButton.Click();

        public void OpenProducts()
        {
            ToggleMenu();
            _driver.FindElement(By.Id("menu-item-products")).Click();
        }

        public void OpenUsers()
        {
            ToggleMenu();
            _driver.FindElement(By.Id("menu-item-users")).Click();
        }


        public void Logout()
        {
            ToggleMenu();
            _driver.FindElement(By.Id("menu-item-logout")).Click();
        }

        public bool SnackBarDisplayed => SnackBar?.Displayed ?? false;

        public void WaitForSnackBar() => new WebDriverWait(_driver, Timeout).Until(_ => SnackBarDisplayed);
    }
}