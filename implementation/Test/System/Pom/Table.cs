using System.Collections.Generic;
using System.Linq;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using static Test.System.SeleniumTestBase;

namespace Test.System.Pom
{
    public abstract class Table<TE> where TE : TableEntry, new()
    {
        private readonly IWebDriver _driver;

        protected Table(IWebDriver driver)
        {
            _driver = driver;
            try
            {
                new WebDriverWait(driver, DefaultTimeOut).Until(_ => Entries.Any());
            }
            catch (WebDriverTimeoutException) { }
            
        }
        
        public IEnumerable<TE> Entries => _driver
            .FindElements(By.TagName("mat-row"))
            .Select(row => CreateEntry(_driver, row));

        public abstract TE CreateEntry(IWebDriver driver, IWebElement element);


    }

    public abstract class TableEntry
    {
        protected TableEntry() { }
    }
}