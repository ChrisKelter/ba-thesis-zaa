using System;
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace Test.System.WindowsAuthentication
{
    public class WindowsAuthTests : AppiumWindowsAuthTestBase
    {
        [Test]
        public void Test()
        {
            var test = _driver.FindElementByClassName("Chrome_WidgetWin_1");
            test.SendKeys("https:");
            test.SendKeys(Keys.Alt + Keys.NumberPad4 + Keys.NumberPad7 + Keys.Alt);
            test.SendKeys(Keys.Alt + Keys.NumberPad4 + Keys.NumberPad7 + Keys.Alt);
            test.SendKeys("localhost:44346" + Keys.Enter);

            var testContex = _driver.Contexts;
            var testWindows = _driver.WindowHandles;


            new WebDriverWait(_driver, TimeSpan.FromSeconds(20)).Until(driver => driver.FindElements(By.XPath("//*[@AutomationId=\"login-button\"]")).Count > 0);
            _driver.FindElementByAccessibilityId("login-button").Click();
            new WebDriverWait(_driver, TimeSpan.FromSeconds(20)).Until(driver => driver.FindElements(By.XPath("//*[@AutomationId=\"username\"]")).Count > 0);
            Assert.True(true);
        }
    }
}