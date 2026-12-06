using NUnit.Framework;
using PlaywrightSpecflow.Configuration;
using PlaywrightSpecflow.tests.UI.Drivers;
using PlaywrightSpecflow.tests.UI.Pages;
using Reqnroll;

namespace PlaywrightSpecflow.tests.UI.Steps;

[Binding]
public sealed class QualityAiTestSteps
{
    private readonly Driver _driver;
    private readonly TestSettings _testSettings;
    private readonly LoginPage _loginPage;
    private readonly HomePage _homePage;
    
    public QualityAiTestSteps(Driver driver, TestSettings testSettings)
    {
        _driver = driver;
        _testSettings = testSettings;
        _loginPage = new LoginPage(_driver.Page);
        _homePage = new HomePage(_driver.Page);
    }
    
    [Given("I navigate to the application")]
    public async Task GivenINavigateToTheApplication()
    {
        await _driver.Page.GotoAsync(_testSettings.BaseUrl!);
    }

    [Given("I enter login credentials")]
    public async Task GivenIEnterLoginCredentials()
    {
        //dynamic data = table.CreateDynamicInstance();
        await _loginPage.FillUserNameAndPasswordAsync(_testSettings.UserName, _testSettings.Password);
        await _loginPage.ClickSignInAsync();
    }

    [Then("Login is successful")]
    public async Task ThenLoginIsSuccessful()
    {
        var isWorkSpaceVisible = await _loginPage.IsWorkSpaceVisibleAsync();
        Assert.IsTrue(isWorkSpaceVisible, "Workspace is not visible");
    }

    [Then("Upload the BRD document")]
    public async Task ThenUploadTheBrdDocument()
    {
        await _homePage.ClickOnStartWithRequirementsButtonAsync();
        await _homePage.ClickOnAddRequirementsButtonAsync();
        await _homePage.ClickOnProfileButtonAsync();
        await _homePage.ClickOnLogoutButtonAsync();
    }
}