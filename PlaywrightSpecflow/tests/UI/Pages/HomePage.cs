using Microsoft.Playwright;

namespace PlaywrightSpecflow.tests.UI.Pages;

public class HomePage
{
    private static IPage? _page;
    
    public HomePage(IPage page) => _page = page;

    private static ILocator StartWithRequirements => _page!.Locator("#finance-start");
    private static ILocator AddRequirements => _page!.Locator("#add-requirement-source");
    private static ILocator UploadDocument => _page!.Locator("#upload-copy");
    private static ILocator ProfileButton => _page!.Locator("#profile-toggle");
    private static ILocator Logout => _page!.Locator("#logout");
    
    public async Task ClickOnStartWithRequirementsButtonAsync() => await StartWithRequirements.ClickAsync();
    public async Task ClickOnAddRequirementsButtonAsync() => await AddRequirements.ClickAsync();
    public async Task ClickOnUploadDocumentButtonAsync() => await UploadDocument.ClickAsync();
    public async Task ClickOnProfileButtonAsync() => await ProfileButton.ClickAsync();
    public async Task ClickOnLogoutButtonAsync() => await Logout.ClickAsync();
}