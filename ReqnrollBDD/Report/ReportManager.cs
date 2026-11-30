using AventStack.ExtentReports;
using AventStack.ExtentReports.Reporter;
using RaagasBDD.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReqnrollBDD.Report
{
    public sealed class ReportManager
    {
        private readonly ExtentReports report;

        public ReportManager(TestSettings settings, string scenarioName, string artifactId)
        {
            var reportDirectory = settings.ResultDirectory;
            Directory.CreateDirectory(reportDirectory);

            var safeScenarioName = SanitizeFileName(scenarioName);
            var reportPath = Path.Combine(
                reportDirectory,
                $"{safeScenarioName}_{DateTime.Now:yyyyMMdd_HHmmss_fff}_{artifactId}.html");
            var reporter = new ExtentSparkReporter(reportPath);

            report= new ExtentReports();
            report.AttachReporter(reporter);
            report.AddSystemInfo("Browser", settings.Browser);
            report.AddSystemInfo("Environment", settings.TestEnvironment);
            report.AddSystemInfo(
                "Operating System",
                Environment.OSVersion.ToString()
                );
            reporter.Config.ReportName = $"Test Report - {scenarioName}";
            reporter.Config.DocumentTitle = $"Test Report - Reqnroll BDD";

        }

        public ExtentTest CreateScenario(string scenarioName)
        {
            return report.CreateTest(scenarioName);
        }
        public void Flush()
        {
            report.Flush();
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
                ?"Unnamed"
                :sanitizedFileName;
        }
    }
}
