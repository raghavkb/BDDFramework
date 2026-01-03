using NUnit.Framework.Legacy;
using OpenQA.Selenium;
using RaagasBDD.Configuration;
using RaagasBDD.Drivers;
using Reqnroll;

namespace RaagasBDD.StepDefinitions
{
    [Binding]
    public class LoginintoApplication
    {
        private IWebDriver driver;
        public LoginintoApplication()
        {
            driver = DriverFactory.Driver;
        }


        [Given("Open the application URL in the browser")]
        public void GivenOpenTheApplicationURLInTheBrowser()
        {
            //driver = new ChromeDriver();
            //driver.Manage().Window.Maximize();
            //driver.Navigate().GoToUrl("https://demoqa.com/");
            //_driver.Navigate().GoToUrl(TestSettings.BaseUrl);
        }

        [When("login with {string} credentials")]
        public void WhenLoginWithCredentials(string raagas)
        {
            throw new PendingStepException();
        }

        [Then("I shoukld be logged in successfully")]
        public void ThenIShoukldBeLoggedInSuccessfully()
        {
            throw new PendingStepException();
        }

        [Then("Verify the Title of the application")]
        public void ThenVerifyTheTitleOfTheApplication()
        {
            string title = driver.Title;
            ClassicAssert.AreEqual("DEMOQA", title, "The title is not as expected");
        }

    }
}
