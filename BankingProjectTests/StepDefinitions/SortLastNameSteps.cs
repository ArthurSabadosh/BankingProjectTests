using System;
using System.Threading;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using Reqnroll;
using BankingProjectTests.Pages;

namespace BankingProjectTests.StepDefinitions
{
    [Binding]
    public class SortLastNameSteps
    {
        private IWebDriver _driver;
        private LoginPage _loginPage;
        private ManagerPage _managerPage;

        [BeforeScenario]
        public void Setup()
        {
            _driver = new ChromeDriver();
            _driver.Manage().Window.Maximize();
            _driver.Manage().Timeouts().PageLoad = TimeSpan.FromSeconds(30);
        }

        [AfterStep]
        public void PauseAfterEachStep()
        {
            Thread.Sleep(2000);
        }

        [AfterScenario]
        public void TearDown()
        {
            _driver?.Quit();
        }

        [Given(@"I am on the Banking Project login page")]
        public void GivenIAmOnTheBankingProjectLoginPage()
        {
            _loginPage = new LoginPage(_driver);
            _loginPage.Open();
        }

        [When(@"I log in as Bank Manager")]
        public void WhenILogInAsBankManager()
        {
            _managerPage = _loginPage.ClickBankManagerLogin();
        }

        [When(@"I open the Customers tab")]
        public void WhenIOpenTheCustomersTab()
        {
            _managerPage.OpenCustomersTab();
        }

        [When(@"I sort the customers table by Last Name")]
        public void WhenISortTheCustomersTableByLastName()
        {
            _managerPage.SortByLastName();
        }

        [Then(@"the customers list should be sorted by Last Name")]
        public void ThenTheCustomersListShouldBeSortedByLastName()
        {
            var lastNames = _managerPage.GetLastNames();
            Console.WriteLine("Відсортовані прізвища: " + string.Join(", ", lastNames));

            Assert.IsTrue(
                _managerPage.IsLastNamesSorted(),
                "Таблиця клієнтів не відсортована за стовпцем Last Name."
            );
        }
    }
}