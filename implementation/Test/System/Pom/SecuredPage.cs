using OpenQA.Selenium;

namespace Test.System.Pom
{
    public class SecuredPage : Pom
    {
        private readonly IWebElement _menuButton;
        private readonly IWebDriver _driver;

        public SecuredPage(IWebDriver driver, string root, string path = "") : base(driver, $"{root}/secured{path}")
        {
            _driver = driver;
            _menuButton = _driver.FindElement(By.Id("menu-button"));
        }

        public string MyName => _menuButton.Text.Replace(" more_vert", "");

        public void ToggleMenu() => _menuButton.Click();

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
    }
}