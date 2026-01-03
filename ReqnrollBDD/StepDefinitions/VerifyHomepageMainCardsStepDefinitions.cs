using NUnit.Framework;
using OpenQA.Selenium;
using RaagasBDD.Drivers;
using Reqnroll;
using ReqnrollBDD.PagaObjectElements;
using System;

namespace ReqnrollBDD.StepDefinitions
{
    [Binding]
    public class VerifyHomepageMainCardsStepDefinitions
    {
        private IWebDriver driver;
        public VerifyHomepageMainCardsStepDefinitions()
        {
            driver = DriverFactory.Driver;
        }
        [Given("Verify DemoQA Home Page Loads")]
        public void GivenVerifyDemoQAHomePageLoads()
        {
            Assert.That(driver.Title, Is.Not.Empty);
        }

        [When("User launches the DemoQA application")]
        public void WhenUserLaunchesTheDemoQAApplication()
        {
            Assert.That(driver.Title, Does.Contain("DEMOQA"));
        }

        [Then("The home page is displayed")]
        public void ThenTheHomePageIsDisplayed()
        {
            var banner = driver.FindElement(HomePage.banner);
            Assert.That(banner.Displayed, Is.True);
        }

        [Then("All main cards should be visible")]
        public void ThenAllMainCardsShouldBeVisible()
        {
            var cards = driver.FindElements(HomePage.cards);
            foreach (var card in cards)
            {
                Assert.That(card.Displayed, Is.True);
            }
        }
    }
}
