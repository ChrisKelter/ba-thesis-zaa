using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace Test.System.Pom
{
    public class ManageProductPage : SecuredPage
    {
        private readonly ProductTable _table;
        private IWebDriver _driver;

        public ManageProductPage(IWebDriver driver, string root) : base(driver, root, "/manage-products")
        {
            _driver = driver;
            _table = new ProductTable(_driver);
        }

        public IEnumerable<ProductTableEntry> Entries => _table.Entries;

        public void Delete(string clientId)
        {
            var countBefore = _table.Entries.Count();
            _table.Entries.First(entry => entry.ClientId == clientId).Delete();
            new WebDriverWait(_driver, Timeout).Until(_ =>
                _table.Entries.Count() < countBefore
            );
        }
    }

    public class ProductTable
    {
        private readonly IWebDriver _driver;
        public ProductTable(IWebDriver driver) => _driver = driver;
        private ReadOnlyCollection<IWebElement> Rows => _driver.FindElements(By.TagName("mat-row"));
        public IEnumerable<ProductTableEntry> Entries => Rows.Select(row => new ProductTableEntry(_driver, row));
    }

    public class ProductTableEntry
    {
        private readonly IWebElement _clientId;
        private readonly IWebElement _name;
        private readonly IWebElement _assignButton;
        private readonly IWebElement _editButton;
        private readonly IWebElement _deleteButton;
        private IWebDriver _driver;

        public ProductTableEntry(IWebDriver driver, IWebElement row)
        {
            _driver = driver;
            var cells = row.FindElements(By.TagName("mat-cell"));
            _clientId = cells[0];
            _name = cells[1];
            var buttons = cells[2].FindElements(By.TagName("button"));
            _assignButton = buttons[0];
            _editButton = buttons[1];
            _deleteButton = buttons[2];
        }

        public string Name => _name.Text;
        public string ClientId => _clientId.Text;

        public void Delete()
        {
            _deleteButton.Click();
            _driver.FindElement(By.Id("confirm-button")).Click();
        }
    }
}