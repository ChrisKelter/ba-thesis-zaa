using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using NotImplementedException = System.NotImplementedException;

namespace Test.System.Pom
{
    public class ManageProductPage : SecuredPage
    {
        private readonly ProductTable _table;
        private readonly IWebDriver _driver;
        private IWebElement CreateButton => _driver.FindElement(By.Id("add-product"));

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

        public ProductManageDialog OpenCreateDialog()
        {
            CreateButton.Click();
            return new ProductManageDialog(_driver);
        }
    }

    public class ProductManageDialog
    {
        private readonly IWebElement _dialog;
        private IWebElement NameInput => _dialog.FindElement(By.Id("product-name"));
        private IWebElement SaveButton => _dialog.FindElement(By.Id("save-button"));
        private IWebElement AddUriButton => _dialog.FindElement(By.Id("add-uri"));
        private ReadOnlyCollection<IWebElement> UriInputs => _dialog.FindElements(By.CssSelector(".uri-input input"));

        public ProductManageDialog(IWebDriver driver) =>
            _dialog = driver.FindElement(By.TagName("mat-dialog-container"));

        public void SetName(string name)
        {
            NameInput.Clear();
            NameInput.SendKeys(name);
        }

        public void AddUri(string uri)
        {
            IWebElement lastUriInput = UriInputs.Last();
            if (!string.IsNullOrEmpty(lastUriInput.GetAttribute("value")))
            {
                AddUriButton.Click();
                lastUriInput = UriInputs.Last();
            }
            lastUriInput.SendKeys(uri);
        }

        public void Save() => SaveButton.Click();
        public bool Displayed => SaveButton.Displayed;
        public bool SaveEnabled => SaveButton.Enabled;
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