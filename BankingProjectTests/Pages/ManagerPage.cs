using System;
using System.Collections.Generic;
using System.Linq;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace BankingProjectTests.Pages
{
    public class ManagerPage
    {
        private readonly IWebDriver _driver;
        private readonly WebDriverWait _wait;

        private readonly By _customersTabButton = By.CssSelector("button[ng-click='showCust()']");
        private readonly By _lastNameHeaderLink = By.CssSelector("a[ng-click*='lName']");
        private readonly By _lastNameCells = By.XPath("//table/tbody/tr/td[2]");

        public ManagerPage(IWebDriver driver)
        {
            _driver = driver;
            _wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(10));
        }

        public void OpenCustomersTab()
        {
            var tab = _wait.Until(d =>
            {
                var el = d.FindElement(_customersTabButton);
                return (el.Displayed && el.Enabled) ? el : null;
            });

            tab.Click();
            _wait.Until(d => d.FindElements(_lastNameCells).Count > 0);
        }

        public void SortByLastName()
        {
            var header = _wait.Until(d =>
            {
                var el = d.FindElement(_lastNameHeaderLink);
                return (el.Displayed && el.Enabled) ? el : null;
            });

            header.Click();
        }

        public List<string> GetLastNames()
        {
            var cells = _driver.FindElements(_lastNameCells);
            return cells.Select(c => c.Text.Trim()).ToList();
        }

        public bool IsLastNamesSorted()
        {
            var actual = GetLastNames();
            if (actual.Count < 2) return false;

            var ascending = actual.OrderBy(name => name, StringComparer.OrdinalIgnoreCase).ToList();
            var descending = actual.OrderByDescending(name => name, StringComparer.OrdinalIgnoreCase).ToList();

            // У AngularJS перший клік по Last Name сортує у зворотному порядку (Z-A), другий — за алфавітом (A-Z)
            return actual.SequenceEqual(ascending) || actual.SequenceEqual(descending);
        }
    }
}