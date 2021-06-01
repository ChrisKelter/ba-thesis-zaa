using OpenQA.Selenium;

namespace Test.System.Pom
{
    public class ManageLoginPage : Pom
    {
        public readonly IWebElement LoginButton;
        public readonly IWebElement RememberToggle;
        public readonly IWebElement WindowsAuthToggle;

        public ManageLoginPage(IWebDriver driver, string baseurl) : base(driver, baseurl + "/login")
        {
            LoginButton = driver.FindElement(By.Id("login-button"));
            RememberToggle = driver.FindElement(By.Id("login-remember"));
            WindowsAuthToggle = driver.FindElement(By.Id("login-tryWindows"));
        }

        public void ToggleRemember() => RememberToggle.Click();
        public void ToggleWindowsAuth() => WindowsAuthToggle.Click();
        public void StartLogin() => LoginButton.Click();
        public bool AllDisplayed() => AllDisplayed(LoginButton, RememberToggle, WindowsAuthToggle);
    }
}