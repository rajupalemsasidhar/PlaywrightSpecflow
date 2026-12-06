using Microsoft.Extensions.Configuration;
using PlaywrightSpecflow.Configuration;
using PlaywrightSpecflow.Reporting;
using PlaywrightSpecflow.tests.UI.Drivers;
using Reqnroll;
using Reqnroll.BoDi;

namespace PlaywrightSpecflow.Hooks;

[Binding]
public class Hooks(Driver driver, IObjectContainer objectContainer, ScenarioContext scenarioContext)
{
    private static TestSettings? _testSettings;

    [BeforeTestRun]
    public static void BeforeTestRun()
    {
        BuildTestConfig();
        AllureReporting.WriteEnvironmentInfo(_testSettings!.Browser, _testSettings.BaseUrl, _testSettings.HeadlessMode);
    }

    [BeforeScenario]
    public async Task BeforeScenario()
    {
        objectContainer.RegisterInstanceAs(_testSettings!);
        await driver.InitializePlaywright(_testSettings);
    }

    [AfterScenario]
    public async Task AfterScenario()
    {
        try
        {
            if (scenarioContext.TestError != null)
            {
                if (!driver.Page.IsClosed)
                {
                    await AllureReporting.AttachScreenshotAsync(driver.Page);
                    AllureReporting.AttachText("Current URL", driver.Page.Url);
                   // await AllureReporting.GenerateHtmlReportAsync();
                }
            }
        }
        catch (Exception e)
        {
            Console.WriteLine($"Unable to capture failure evidence: {e.Message}");
        }
        finally
        {
            await driver.CloseBrowser();
        }
    }

    [AfterTestRun]
    public static async Task AfterTestRun()
    {
        //await AllureReporting.GenerateHtmlReportAsync();
    }

    private static void BuildTestConfig()
    {
        IConfiguration configuration = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
            .AddJsonFile("appsettings.Local.json", optional: false, reloadOnChange: true)
            .Build();

        _testSettings = configuration.GetRequiredSection(TestSettings.SectionName).Get<TestSettings>() ??
                        throw new InvalidOperationException("Unable to load appsettings.json.");
    }
}