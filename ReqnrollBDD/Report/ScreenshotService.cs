using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RaagasBDD.Configuration;
using OpenQA.Selenium;

namespace ReqnrollBDD.Report
{
    public sealed class ScreenshotService
    {
        private readonly TestSettings settings;
        
        public ScreenshotService(TestSettings settings)
        {
            this.settings = settings;
        }
        public string CaptureScreenshot(
            IWebDriver driver, 
            ScenarioContext scenarioContext, 
            string stepName)
        {
            var screenshotName = SanitizeFileName(stepName);
            if (driver is not ITakesScreenshot screenshotDriver)
            {
                throw new InvalidOperationException(
                    "The WebDriver does not support taking screenshots.");
            }

            var scenarioName = SanitizeFileName(scenarioContext.ScenarioInfo.Title);
            if (!scenarioContext.TryGetValue("ArtifactId", out string? artifactId))
            {
                artifactId = Guid.NewGuid().ToString("N");
            }

            var scenarioDirectory = Path.Combine(
                settings.ResultDirectory,
                "Screenshots",
                $"{scenarioName}_{artifactId}");
            Directory.CreateDirectory(scenarioDirectory);

            var fileName =
                $"{scenarioName}_{screenshotName}_{DateTime.UtcNow:yyyyMMdd_HHmmss_fff}_{Guid.NewGuid():N}.png";

            var screenshotPath = Path.Combine(scenarioDirectory, fileName);


            return screenshotPath;

        }

        private static string SanitizeFileName(string fileName)
        {

            var sanitizedFileName = fileName.Trim();

            foreach (var invalidCharacter in
                Path.GetInvalidFileNameChars())
            {
                sanitizedFileName = sanitizedFileName.Replace(
                    invalidCharacter, 
                    '_');
            }
            return string.IsNullOrWhiteSpace(sanitizedFileName)
                ?"UnnamedStep"
                : sanitizedFileName;
        }
    }
}
