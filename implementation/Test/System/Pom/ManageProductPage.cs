using System;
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
        private readonly IWebDriver _driver;
        private IWebElement CreateButton => _driver.FindElement(By.Id("add-product"));

        public ManageProductPage(IWebDriver driver, string root) : base(driver, root, "/manage-products")
        {
            _driver = driver;
            _table = new ProductTable(_driver);
        }

        public IEnumerable<ProductTable.Entry> Entries => _table.Entries;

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

        private ReadOnlyCollection<IWebElement> RemoveUriButtons =>
            _dialog.FindElements(By.CssSelector(".uri-input button"));

        public ProductManageDialog(IWebDriver driver) =>
            _dialog = driver.FindElement(By.TagName("mat-dialog-container"));

        public void SetName(string name)
        {
            NameInput.SendKeys(Keys.Control + "a");
            NameInput.SendKeys(Keys.Delete);
            NameInput.SendKeys(name);
        }

        public void AddUri(string uri)
        {
            var lastUriInput = UriInputs.LastOrDefault();
            if (lastUriInput == null || !string.IsNullOrEmpty(lastUriInput?.GetAttribute("value")))
            {
                AddUriButton.Click();
                lastUriInput = UriInputs.Last();
            }

            lastUriInput!.SendKeys(uri);
        }

        public void Save() => SaveButton.Click();
        public bool Displayed => SaveButton.Displayed;
        public bool SaveEnabled => SaveButton.Enabled;
        public void RemoveUri(int index) => RemoveUriButtons[index].Click();
    }

    public class ProductTable
    {
        private readonly IWebDriver _driver;

        public ProductTable(IWebDriver driver)
        {
            _driver = driver;
            try
            {
                new WebDriverWait(driver, TimeSpan.FromSeconds(5)).Until(_ => Entries.Count() > 0);
            }
            catch (WebDriverTimeoutException) { }
        }

        public IEnumerable<Entry> Entries => _driver
            .FindElements(By.TagName("mat-row"))
            .Select(row => new Entry(_driver, row));

        public class Entry
        {
            private readonly IWebElement _clientId;
            private readonly IWebElement _name;
            private readonly IWebElement _assignButton;
            private readonly IWebElement _editButton;
            private readonly IWebElement _deleteButton;
            private IWebDriver _driver;

            public Entry(IWebDriver driver, IWebElement row)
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

            public ProductManageDialog OpenEditDialog()
            {
                _editButton.Click();
                return new ProductManageDialog(_driver);
            }

            public AssignUserDialog OpenAssignDialog()
            {
                _assignButton.Click();
                return new AssignUserDialog(_driver);
            }
        }
    }

    public class AssignUserDialog
    {
        public AssignUserDialog(IWebDriver driver) =>
            _dialog = driver.FindElement(By.TagName("mat-dialog-container"));

        private readonly IWebElement _dialog;
        IWebElement TotalCheckBox => _dialog.FindElement(By.CssSelector("thead mat-checkbox"));
        IWebElement SaveButton => _dialog.FindElement(By.Id("save-button"));
        IWebElement SearchField => _dialog.FindElement(By.Id("search"));

        public IEnumerable<Entry> Entries =>
            _dialog.FindElements(By.TagName("tbody tr")).Select(row => new Entry(row));

        public void Save() => SaveButton.Click();

        public void Search(string username)
        {
            SearchField.Clear();
            SearchField.SendKeys(username);
        }

        public class Entry
        {
            public Entry(IWebElement row) => _row = row;

            private readonly IWebElement _row;
            private IWebElement CheckBox => _row.FindElement(By.TagName("mat-checkbox"));
            public string UserName => _row.FindElements(By.CssSelector("td"))[1].Text;
            public string FullName => _row.FindElements(By.CssSelector("td"))[2].Text;
            
            private bool IsAssigned => CheckBox.FindElement(By.TagName("input")).GetProperty("checked").Equals("true", StringComparison.InvariantCultureIgnoreCase);

            public void Assign()
            {
                if (!IsAssigned) Toggle();
            }

            public void UnAssign()
            {
                if (IsAssigned) Toggle();
            }

            private void Toggle() => CheckBox.Click();
        }
    }
}