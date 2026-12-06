using Microsoft.Playwright;
using PlaywrightSpecflow.Configuration;

namespace PlaywrightSpecflow.tests.API.HttpRequest;

public class HttpRequest
{
    private IPlaywright? _playwright;
    private IAPIRequestContext? _apiRequestContext;

    public async Task InitializePlaywright(TestSettings testSettings)
    {
        _playwright = await Playwright.CreateAsync();
        _apiRequestContext = await _playwright.APIRequest.NewContextAsync(new APIRequestNewContextOptions
        {
            BaseURL = testSettings.BaseUrl
        });
    }
}