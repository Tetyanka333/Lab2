using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Linq;

namespace lab2.Pages
{
    public class CustomersPage
    {
        private readonly IWebDriver _driver;
        private readonly WebDriverWait _wait;

        public CustomersPage(IWebDriver driver)
        {
            _driver = driver;
            _wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(10));
        }

        private By CustomersTab => By.XPath("//button[contains(text(),'Customers')]");
        private By FirstNameHeader => By.XPath("//a[contains(text(),'First Name')]");
        private By CustomerFirstNames => By.XPath("//tbody/tr/td[1]");

        public void ClickCustomersTab()
        {
            IWebElement tab = _wait.Until(d =>
            {
                var element = d.FindElement(CustomersTab);
                return (element.Displayed && element.Enabled) ? element : null;
            });
            tab.Click();
        }

        public void ClickSortFirstName()
        {
            IWebElement header = _wait.Until(d =>
            {
                var element = d.FindElement(FirstNameHeader);
                return (element.Displayed && element.Enabled) ? element : null;
            });
            header.Click();
        }

        public List<string> GetFirstNamesList()
        {
            var elements = _wait.Until(d =>
            {
                var list = d.FindElements(CustomerFirstNames);
                return list.Count > 0 ? list : null;
            });
            return elements.Select(e => e.Text.Trim()).ToList();
        }
    }
}