using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using lab2.Pages;
using TechTalk.SpecFlow;
using System;
using System.Collections.Generic;
using System.Linq;

namespace lab2.Steps
{
    [Binding]
    public class SortFirstNameSteps
    {
        private IWebDriver _driver = null!;
        private MainPage _mainPage = null!;
        private CustomersPage _customersPage = null!;

        [BeforeScenario]
        public void Setup()
        {
            _driver = new ChromeDriver();
            _driver.Manage().Window.Maximize();

            _mainPage = new MainPage(_driver);
            _customersPage = new CustomersPage(_driver);
        }

        [Given(@"I navigate to the Banking Project main page")]
        public void GivenINavigateToTheBankingProjectMainPage()
        {
            _mainPage.OpenPage();
        }

        [When(@"I click on ""Bank Manager Login"" button")]
        public void WhenIClickOnBankManagerLoginButton()
        {
            _mainPage.ClickBankManagerLogin();
        }

        [When(@"I navigate to the ""Customers"" tab")]
        public void WhenINavigateToTheTab()
        {
            _customersPage.ClickCustomersTab();
        }


        [When(@"I click on the ""First Name"" column header to sort")]
        [When(@"I click on the ""First Name"" column header to sort again")]
        public void WhenIClickOnTheColumnHeaderToSort()
        {
            _customersPage.ClickSortFirstName();
        }

        [Then(@"the customers list should be sorted by ""First Name"" in descending order")]
        public void ThenTheCustomersListShouldBeSortedByFirstNameInDescendingOrder()
        {
            List<string> actualList = _customersPage.GetFirstNamesList();
            List<string> expectedList = actualList.OrderByDescending(x => x).ToList();
            Assert.That(actualList, Is.EqualTo(expectedList), "Список не відсортований за спаданням!");
        }

        [Then(@"the customers list should be sorted by ""First Name"" in ascending order")]
        public void ThenTheCustomersListShouldBeSortedByFirstNameInAscendingOrder()
        {
            List<string> actualList = _customersPage.GetFirstNamesList();
            List<string> expectedList = actualList.OrderBy(x => x).ToList();
            Assert.That(actualList, Is.EqualTo(expectedList), "Список не відсортований за зростанням!");
        }

        [AfterScenario]
        public void TearDown()
        {
           // _driver?.Quit();
        }
    }
}