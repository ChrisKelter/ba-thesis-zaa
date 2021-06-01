using OpenQA.Selenium;

namespace Test.System.Pom
{
    public class ManageProductPage : SecuredPage
    {
        public ManageProductPage(IWebDriver driver, string root) : base(driver, root, "/product") { }
    }
}