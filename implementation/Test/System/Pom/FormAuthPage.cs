using OpenQA.Selenium;

namespace Test.System.Pom
{
    public class AuthLoginPage : Pom
    {
        private readonly IWebElement _username;
        private readonly IWebElement _password;
        private readonly IWebElement _submit;

        public AuthLoginPage(IWebDriver driver, string baseUrl) : base(driver, baseUrl + "/connect/form-authorize")
        {
            _username = driver.FindElement(By.Id("username"));
            _password = driver.FindElement(By.Id("password"));
            _submit = driver.FindElement(By.Id("login"));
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
    }
}