using System;
using System.Linq;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace Test.System.Pom
{
    public abstract class Pom
    {
        protected Pom(IWebDriver driver, string url)
        {
            var timeout = new TimeSpan(0, 0, 15);

            new WebDriverWait(driver, timeout)
                .Until(webDriver => webDriver.Url.StartsWith(url));
            
            new WebDriverWait(driver, timeout).Until(executor =>
                ((IJavaScriptExecutor) executor)
                .ExecuteScript("return document.readyState")
                .Equals("complete"));
        }

        protected static bool AllDisplayed(params IWebElement[] elements) => elements.All(e => e.Displayed);
    }
}