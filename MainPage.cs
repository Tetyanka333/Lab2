using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;

namespace lab2.Pages
{
    public class MainPage
    {
        private readonly IWebDriver _driver;
        private readonly WebDriverWait _wait;
        public MainPage(IWebDriver driver)
        {
            _driver = driver;
            _wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(20));
        }

        private By BankManagerLoginButton => By.XPath("//button[text()='Bank Manager Login']");

        public void OpenPage()
        {
            _driver.Navigate().GoToUrl("https://www.globalsqa.com/angularJs-protractor/BankingProject/#/login");
        }

        public void ClickBankManagerLogin()
        {
            IWebElement button = _wait.Until(d =>
            {
                var element = d.FindElement(BankManagerLoginButton);
                return (element.Displayed && element.Enabled) ? element : null;
            });
            button.Click();
        }
    }
}
