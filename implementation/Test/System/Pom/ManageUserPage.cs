using OpenQA.Selenium;

namespace Test.System.Pom
{
    public class ManageUserPage : SecuredPage
    {
        public ManageUserPage(IWebDriver driver, string root) : base(driver, root, "/users") { }
    }
}