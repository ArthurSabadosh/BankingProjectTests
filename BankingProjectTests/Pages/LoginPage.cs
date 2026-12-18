using System;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace BankingProjectTests.Pages
{
    public class LoginPage
    {
        private readonly IWebDriver _driver;
        private readonly WebDriverWait _wait;

        private const string PageUrl = "https://www.globalsqa.com/angularJs-protractor/BankingProject/#/login";
        private readonly By _bankManagerLoginButton = By.CssSelector("button[ng-click='manager()']");

        public LoginPage(IWebDriver driver)
        {
            _driver = driver;
            _wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(10));
        }

        public void Open()
        {
            _driver.Navigate().GoToUrl(PageUrl);
        }

        public ManagerPage ClickBankManagerLogin()
        {
            var button = _wait.Until(d =>
            {
                var el = d.FindElement(_bankManagerLoginButton);
                return (el.Displayed && el.Enabled) ? el : null;
            });

            button.Click();
            return new ManagerPage(_driver);
        }
    }
}