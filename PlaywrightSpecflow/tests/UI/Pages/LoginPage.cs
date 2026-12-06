using Microsoft.Playwright;

namespace PlaywrightSpecflow.tests.UI.Pages;

public class LoginPage
{
    private static IPage? _page;
    
    public LoginPage(IPage page) => _page = page;
    
    private static ILocator TxtUsername =>  _page!.Locator("#username");
    private static ILocator TxtPassword =>  _page!.Locator("#password");
    private static ILocator BtnSignIn =>  _page!.Locator("#login-button");
    private static ILocator TxtRequirements => _page!.Locator("text=Quality workspace / Requirements");

    public async Task FillUserNameAndPasswordAsync(string? username, string? password)
    {
        await TxtUsername.FillAsync(username!);
        await TxtPassword.FillAsync(password!);
    }
    public async Task ClickSignInAsync() => await BtnSignIn.ClickAsync();

    public async Task<bool> IsWorkSpaceVisibleAsync()
    {
        await TxtRequirements.WaitForAsync(
            new LocatorWaitForOptions
        {
            State = WaitForSelectorState.Visible
        });

        return await TxtRequirements.IsVisibleAsync();
    }
}