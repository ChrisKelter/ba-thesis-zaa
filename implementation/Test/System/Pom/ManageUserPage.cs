using System;
using System.Collections.Generic;
using System.Linq;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using static Test.System.SeleniumTestBase;

namespace Test.System.Pom
{
    public class ManageUserPage : SecuredPage
    {
        private readonly IWebDriver _driver;
        private readonly UserTable _table;
        private IWebElement CreateButton => _driver.FindElement(By.Id("add-user"));

        public ManageUserPage(IWebDriver driver, string root) : base(driver, root, "/manage-users")
        {
            _driver = driver;
            _table = new UserTable(_driver);
        }

        public IEnumerable<UserTable.Entry> Entries => _table.Entries;

        public void Delete(string userName) => _table.Entries
            .First(entry => entry.UserName == userName)
            .Delete();

        public UserManageDialog OpenCreateDialog()
        {
            CreateButton.Click();
            return new UserManageDialog(_driver);
        }

        public UserManageDialog OpenEditDialog(string username)
        {
            var found = Entries.First(entry => entry.UserName == username);
            return found.OpenEditDialog();
        }
    }

    public class UserManageDialog
    {
        private readonly IWebElement _dialog;
        private IWebElement UserNameInput => _dialog.FindElement(By.Id("username"));
        private IWebElement FirstNameInput => _dialog.FindElement(By.Id("firstName"));
        private IWebElement LastNameInput => _dialog.FindElement(By.Id("lastName"));
        private IWebElement EmailInput => _dialog.FindElement(By.Id("email"));
        private IWebElement PasswordInput => _dialog.FindElement(By.Id("password"));
        private IWebElement SaveButton => _dialog.FindElement(By.Id("save-button"));

        public UserManageDialog(IWebDriver driver) =>
            _dialog = driver.FindElement(By.TagName("mat-dialog-container"));

        private void SetText(IWebElement element, string text)
        {
            element.SendKeys(Keys.Control + "a");
            element.SendKeys(Keys.Delete);
            element.SendKeys(text);
        }

        public string UserName
        {
            set => SetText(UserNameInput, value);
            get => UserNameInput.Text;
        }

        public string FirstName
        {
            set => SetText(FirstNameInput, value);
            get => FirstNameInput.Text;
        }

        public string LastName
        {
            set => SetText(LastNameInput, value);
            get => LastNameInput.Text;
        }

        public string Email
        {
            set => SetText(EmailInput, value);
            get => EmailInput.Text;
        }

        public string Password
        {
            set => SetText(PasswordInput, value);
            get => PasswordInput.Text;
        }

        public void Save() => SaveButton.Click();
        public bool Displayed => SaveButton.Displayed;
        public bool SaveEnabled => SaveButton.Enabled;
    }


    public class UserTable
    {
        private readonly IWebDriver _driver;

        public UserTable(IWebDriver driver)
        {
            _driver = driver;
            try
            {
                new WebDriverWait(driver, DefaultTimeOut).Until(_ => Entries.Any());
            }
            catch (WebDriverTimeoutException) { }
        }

        public IEnumerable<Entry> Entries => _driver
            .FindElements(By.TagName("mat-row"))
            .Select(row => new Entry(_driver, row));

        public class Entry
        {
            private readonly IWebElement _userName;
            private readonly IWebElement _fullName;
            private readonly IWebElement _assignButton;
            private readonly IWebElement _editButton;
            private readonly IWebElement _deleteButton;
            private IWebDriver _driver;

            public Entry(IWebDriver driver, IWebElement row)
            {
                _driver = driver;
                var cells = row.FindElements(By.TagName("mat-cell"));
                _userName = cells[0];
                _fullName = cells[1];
                var buttons = cells[2].FindElements(By.TagName("button"));
                _assignButton = buttons[0];
                _editButton = buttons[1];
                _deleteButton = buttons[2];
            }

            public string FullName => _fullName.Text;
            public string UserName => _userName.Text;

            public void Delete()
            {
                _deleteButton.Click();
                _driver.FindElement(By.Id("confirm-button")).Click();
            }

            public UserManageDialog OpenEditDialog()
            {
                _editButton.Click();
                return new UserManageDialog(_driver);
            }

            public AssignProductDialog OpenAssignDialog()
            {
                _assignButton.Click();
                return new AssignProductDialog(_driver);
            }
        }
    }

    public class AssignProductDialog
    {
        private readonly IWebElement _dialog;

        public AssignProductDialog(IWebDriver driver)
        {
            _dialog = driver.FindElement(By.TagName("mat-dialog-container"));
            new WebDriverWait(driver, DefaultTimeOut).Until(_ => Entries.Any());
        }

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
            public string Name => _row.FindElements(By.CssSelector("td"))[1].Text;

            private bool IsAssigned => CheckBox.FindElement(By.TagName("input")).GetProperty("checked")
                .Equals("true", StringComparison.InvariantCultureIgnoreCase);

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