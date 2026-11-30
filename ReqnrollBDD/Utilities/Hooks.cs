using AventStack.ExtentReports;
using NUnit.Framework;
using OpenQA.Selenium;
using RaagasBDD.Configuration;
using RaagasBDD.Drivers;
using Reqnroll.BoDi;
using ReqnrollBDD.Report;

namespace RaagasBDD.Utilities
{
    [Binding]
    [Parallelizable(ParallelScope.Self)]
    public sealed class Hooks
    {

        private readonly IObjectContainer container;
        private readonly TestSettings settings;
        private readonly ScreenshotService screenshotservice;
        private ReportManager? reportManager;

        public Hooks(IObjectContainer container)
        {
            this.container = container;
            settings = TestSettings.Load();
            screenshotservice = new ScreenshotService(settings);
            container.RegisterInstanceAs(settings);
            container.RegisterInstanceAs(screenshotservice);
        }


        [BeforeScenario(Order = 1)]
        public void StartScenario(ScenarioContext scenarioContext)
        {

            var artifactId = Guid.NewGuid().ToString("N");
            scenarioContext["ArtifactId"] = artifactId;
            reportManager = new ReportManager(
                settings,
                scenarioContext.ScenarioInfo.Title,
                artifactId
                );

            container.RegisterInstanceAs(reportManager);
            var driver = new BrowserDriverFactory(settings).Create();
            container.RegisterInstanceAs<IWebDriver>(driver);

            driver.Navigate().GoToUrl(settings.BaseUrl);

            var scenarioReport = reportManager.CreateScenario(scenarioContext.ScenarioInfo.Title);
            scenarioContext["ScenarioReport"] = scenarioReport;

        }


        [AfterScenario (Order = 100)]
        public void StopScenario(ScenarioContext scenarioContext)
        {
            IWebDriver? driver = null;
            try
            {
                if(container.IsRegistered<IWebDriver>())
                {
                    driver = container.Resolve<IWebDriver>();
                }
                var testError = scenarioContext.TestError;
                if(testError != null &&
                    scenarioContext.TryGetValue(
                        "ScenarioReport", out ExtentTest? scenarioReport))
                {
                    try
                    {
                        if(driver is null)
                        {
                            scenarioReport.Fail(testError);
                        }
                        else
                        {
                            var screenshotPath = screenshotservice.CaptureScreenshot(
                                driver,
                                scenarioContext,
                                "Failed");
                            scenarioReport.Fail(testError,
                                MediaEntityBuilder
                                .CreateScreenCaptureFromPath(screenshotPath)
                                .Build());
                        }
                    }
                    catch (Exception evidenceError)
                    {
                        try
                        {
                            scenarioReport.Fail(testError);
                            scenarioReport.Warning(
                                $"Failed to capture screenshot: {evidenceError.Message}");
                        }
                        catch
                        {
                            //Cleanup
                        }
                    }
                }




            }
            finally
            {
                try
                {
                    reportManager?.Flush();
                }
                finally
                {
                    if (driver != null)
                    {

                        try
                        {
                            driver.Quit();
                        }
                        finally
                        {
                            driver.Dispose();
                        }
                    }

                }
            }
        }
        [BeforeTestRun]
        public static void BeforeTestRun()
        {
            // Initialize ExtentReports
        }


        [AfterTestRun]
        public static void EndTestRun()
        {
            // Cleanup or finalize ExtentReports if needed
        }
        [BeforeStep]
        public void StartStep(ScenarioContext scenarioContext)
        {
            // Capture screenshot before each step
            if (!scenarioContext.TryGetValue(
                "ScenarioReport",
                out ExtentTest? scenarioReport))
            {
                return;
            }
            var stepText = scenarioContext
                .StepContext
                .StepInfo
                .Text;
            var stepReport = scenarioReport.CreateNode(stepText);
            scenarioContext["CurrentStepReport"] = stepReport;
        }
        [AfterStep]
        public void FinishStep(ScenarioContext scenarioContext)
        {
            // Capture screenshot after each step
            if(!scenarioContext.TryGetValue(
                "CurrentStepReport",
                out ExtentTest? stepReport))
            {
                return;
            }
            var testError = scenarioContext.TestError;

            if (testError is null)
            {
                stepReport.Pass("Step passed");
                return;
            }
            try
            {
                if(container.IsRegistered<IWebDriver>())
                {
                    var driver = container.Resolve<IWebDriver>();
                    var screenshotPath = screenshotservice.CaptureScreenshot(
                        driver,
                        scenarioContext,
                        "FailedStep");
                    stepReport.Fail(
                        testError,
                        MediaEntityBuilder
                        .CreateScreenCaptureFromPath(screenshotPath)
                        .Build());
                    return;
                }
                stepReport.Fail(testError);
            }
            catch(Exception evidenceError)
            {
                try
                {
                    stepReport.Fail(testError);
                    stepReport.Warning(
                        $"Failed to capture screenshot: {evidenceError.Message}");
                }
                catch
                {
                    //Cleanup
                }
            }
        }

    }
}
