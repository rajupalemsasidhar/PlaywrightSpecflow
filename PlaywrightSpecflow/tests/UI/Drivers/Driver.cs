using Microsoft.Playwright;
using PlaywrightSpecflow.Configuration;

namespace PlaywrightSpecflow.tests.UI.Drivers;

public class Driver
{
    private IPlaywright? _playwright;
    private IBrowser? _browser;
    private IBrowserContext? _browserContext;
    private IPage? _page;
    
    public IPage Page => _page ?? throw new InvalidOperationException("Browser is not initialized");

    public async Task InitializePlaywright(TestSettings? testSettings)
    {
        // playwright
        _playwright = await Playwright.CreateAsync();

        // select browser
        _browser = await SelectTheBrowserAsync(testSettings);
        
        // browser
        _browserContext = await _browser!.NewContextAsync();
        
        // page
        _page = await _browserContext.NewPageAsync();
    }

    public async Task CloseBrowser()
    {
        try
        {
            if(_browserContext != null)
                await _browserContext.CloseAsync();
        }
        finally
        {
            try
            {
                if(_browser != null)
                    await _browser.CloseAsync();
            }
            finally
            {
               _playwright?.Dispose();
            }
        }
    }
    
    private async Task<IBrowser> SelectTheBrowserAsync(TestSettings? testSettings)
    {
        var options = new BrowserTypeLaunchOptions
        {
            Headless = false
            // Args = ["--start-maximized"]
        };
        
        return testSettings!.Browser!.Trim().ToLowerInvariant() switch
        {
            "chrome" or "chromium" => await _playwright!.Chromium.LaunchAsync(options),
            "firefox" => await _playwright!.Firefox.LaunchAsync(options),
            "webkit" or "safari" => await _playwright!.Webkit.LaunchAsync(options),
            _ => throw new ArgumentOutOfRangeException($"{testSettings.Browser} Browser is not configured.")
        };
    }
}