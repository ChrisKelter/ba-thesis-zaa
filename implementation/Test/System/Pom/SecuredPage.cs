using OpenQA.Selenium;

namespace Test.System.Pom
{
    public class SecuredPage : Pom
    {
        private readonly IWebElement _menuButton;

        public SecuredPage(IWebDriver driver, string root, string path = "") : base(driver, $"{root}/secured{path}")
        {
            _menuButton = driver.FindElement(By.Id("menu-button"));
        }

        public string MyName => _menuButton.Text.Replace(" more_vert", "");

        public void ToggleMenu() => _menuButton.Click();
    }
}