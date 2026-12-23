namespace Foreman.Tests;

public class ScaffoldTests
{
    [Fact(DisplayName = "NFR-13: solution builds and tests with dotnet alone")]
    public void App_assembly_loads_and_targets_net10()
    {
        var assembly = typeof(Foreman.Features.Inbox.IndexModel).Assembly;

        Assert.Equal("Foreman", assembly.GetName().Name);
        Assert.Equal(10, Environment.Version.Major);
    }
}
