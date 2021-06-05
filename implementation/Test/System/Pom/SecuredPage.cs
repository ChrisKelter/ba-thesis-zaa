using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using static Test.System.SeleniumTestBase;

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

// TODO: fix flaky tests
// exception:  element click intercepted: Element <button _ngcontent-cbf-c175="" mat-menu-item="" id="menu-item-products" class="mat-focus-indicator mat-menu-item ng-tns-c172-0 cdk-focused cdk-mouse-focused" tabindex="0" ng-reflect-router-link="manage-products" role="menuitem" aria-disabled="false">...</button> is not clickable at point (1411, 82). Other element would receive the click: <div id="cdk-overlay-0" class="cdk-overlay-pane" style="position: static;">...</div> (Session info: chrome=91.0.4472.77)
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

        public void WaitForSnackBar() => new WebDriverWait(_driver, DefaultTimeOut).Until(_ => SnackBarDisplayed);
    }
}