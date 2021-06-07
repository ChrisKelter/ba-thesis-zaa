using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace Test.System.Pom
{
    public class FormAuthPage : Pom
    {
        private readonly IWebElement _username;
        private readonly IWebElement _password;
        private readonly IWebElement _submit;
        private IWebDriver _driver;

        public FormAuthPage(IWebDriver driver, string baseUrl) : base(driver, baseUrl + "/connect/form-authorize")
        {
            _username = driver.FindElement(By.Id("username"));
            _password = driver.FindElement(By.Id("password"));
            _submit = driver.FindElement(By.Id("login"));
            _driver = driver;
        }

        public void SetUsername(string username) => _username.SendKeys(username);
        public void SetPassword(string password) => _password.SendKeys(password);
        public void Submit() => _submit.Click();

        public void Login(string username, string password)
        {
            SetUsername(username);
            SetPassword(password);
            Submit();
        }

        public bool AllDisplayed() => AllDisplayed(_username, _password, _submit);

        public bool MessageDisplayed(string message)
        {
            new WebDriverWait(_driver, SeleniumTestBase.DefaultTimeOut).Until(executor =>
                ((IJavaScriptExecutor) executor)
                .ExecuteScript("return document.readyState")
                .Equals("complete"));

            return _driver.FindElement(By.Id("message")).Text == message;
        }

        public bool MessageNotDisplayed()
        {
            new WebDriverWait(_driver, SeleniumTestBase.DefaultTimeOut).Until(executor =>
                ((IJavaScriptExecutor) executor)
                .ExecuteScript("return document.readyState")
                .Equals("complete"));

            return _driver.FindElements(By.Id("message")).Count == 0;
        }
    }
}