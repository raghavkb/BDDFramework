using AventStack.ExtentReports;
using AventStack.ExtentReports.Gherkin.Model;
using NUnit.Framework;
using OpenQA.Selenium;
using RaagasBDD.Drivers;
using Reqnroll;
using ReqnrollBDD.Utilities;
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;

namespace RaagasBDD.Utilities
{
    [Binding]
    [Parallelizable(ParallelScope.Self)]
    public sealed class Hooks
    {
        private static ExtentReports _extent;

        private static readonly AsyncLocal<ExtentTest> _scenario = new();
        private static readonly Dictionary<string, ExtentTest> _featureMap = new();
        private static readonly object _featureLock = new();

        private readonly ScenarioContext _scenarioContext;
        private readonly FeatureContext _featureContext;

        public Hooks(
            ScenarioContext scenarioContext,
            FeatureContext featureContext)
        {
            _scenarioContext = scenarioContext;
            _featureContext = featureContext;
        }


        [BeforeTestRun]
        public static void BeforeTestRun()
        {
            _extent = ExtentReportManager.GetExtent();
        }

        [BeforeScenario]
        public void BeforeScenario()
        {
            DriverFactory.InitDriver();

            string featureName =
                _featureContext.FeatureInfo.Title;

            ExtentTest featureNode;
            lock (_featureLock)
            {
                if (!_featureMap.TryGetValue(featureName, out featureNode))
                {
                    featureNode = _extent.CreateTest<Feature>(featureName);
                    _featureMap[featureName] = featureNode;
                }
            }

            _scenario.Value = featureNode
                .CreateNode<Scenario>(_scenarioContext.ScenarioInfo.Title);
        }

        [AfterStep]
        public void AfterStep()
        {
            if (_scenario.Value == null)
                return;

            var stepInfo = _scenarioContext.StepContext.StepInfo;
            var stepText = stepInfo.Text;
            var stepType = stepInfo.StepDefinitionType.ToString();

            var stepNode = stepType switch
            {
                "Given" => _scenario.Value.CreateNode<Given>(stepText),
                "When" => _scenario.Value.CreateNode<When>(stepText),
                "Then" => _scenario.Value.CreateNode<Then>(stepText),
                _ => _scenario.Value.CreateNode<And>(stepText)
            };

            string screenshotPath = CaptureScreenshot(stepText);

            if (_scenarioContext.TestError == null)
                stepNode.Pass("Step passed")
                        .AddScreenCaptureFromPath(screenshotPath);
            else
                stepNode.Fail(_scenarioContext.TestError)
                        .AddScreenCaptureFromPath(screenshotPath);
        }

        [AfterScenario]
        public void AfterScenario()
        {
            if (_scenario.Value == null)
                return;

            if (_scenarioContext.TestError == null)
                _scenario.Value.Pass("Scenario Passed");
            else
                _scenario.Value.Fail(_scenarioContext.TestError);

            DriverFactory.QuitDriver();
        }

        [AfterTestRun]
        public static void AfterTestRun()
        {
            ExtentReportManager.Flush();
        }

        private string CaptureScreenshot(string stepName)
        {
            var driver = DriverFactory.Driver;

            string folderPath = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "TestResults",
                "Screenshots",
                _scenarioContext.ScenarioInfo.Title.Replace(" ", "_"));

            Directory.CreateDirectory(folderPath);

            string fileName = $"{stepName}_{DateTime.Now:HHmmssfff}.png"
                                .Replace(" ", "_");

            string fullPath = Path.Combine(folderPath, fileName);

            ((ITakesScreenshot)driver)
                .GetScreenshot()
                .SaveAsFile(fullPath);

            return fullPath;
        }
    }
}
