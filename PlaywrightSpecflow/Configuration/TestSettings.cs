namespace PlaywrightSpecflow.Configuration;

public class TestSettings
{
    public const string SectionName = "TestSettings";
    
    public string? BaseUrl { get; init; }
    public string? Browser { get; init; }
    public bool HeadlessMode { get; init; }
    public string? UserName { get; init; }
    public string? Password { get; init; }
}