using System.Net;
using Microsoft.AspNetCore.Mvc.Testing;

namespace Foreman.IntegrationTests;

public class InboxPageTests(WebApplicationFactory<Program> factory) : IClassFixture<WebApplicationFactory<Program>>
{
    [Fact(DisplayName = "TEST-01: Inbox returns 200 through WebApplicationFactory with no network")]
    public async Task Inbox_returns_200_with_empty_state()
    {
        using var client = factory.CreateClient();

        using var response = await client.GetAsync("/Inbox");
        var html = await response.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("rhx-callout", html);
        Assert.Contains("Nothing needs you.", html);
    }
}
