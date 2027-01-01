using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

public class RegistrationApiTests(WebApplicationFactory<Program> factory)
    : IClassFixture<WebApplicationFactory<Program>>
{
    [Fact]
    public async Task ValidRequest_Returns201()
    {
        using var client = factory.CreateClient();
        var response = await client.PostAsJsonAsync("/api/registrations",
            new { name = "Hari", email = "success@example.test", password = "StrongPass123!" });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var body = await response.Content.ReadAsStringAsync();
        Assert.Contains("Hari", body);
        Assert.DoesNotContain("password", body, StringComparison.OrdinalIgnoreCase);
    }

    [Theory]
    [InlineData("", "valid@example.test", "StrongPass123!")]
    [InlineData("Hari", "bad-email", "StrongPass123!")]
    [InlineData("Hari", "valid@example.test", "short")]
    [InlineData("   ", "valid@example.test", "StrongPass123!")]
    public async Task InvalidRequest_Returns400(string name, string email, string password)
    {
        using var client = factory.CreateClient();
        var response = await client.PostAsJsonAsync("/api/registrations", new { name, email, password });
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Contains("errors", await response.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task DuplicateRequest_Returns409()
    {
        using var client = factory.CreateClient();
        var first = await client.PostAsJsonAsync("/api/registrations",
            new { name = "Hari", email = "duplicate@example.test", password = "StrongPass123!" });
        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        var replay = await client.PostAsJsonAsync("/api/registrations",
            new { name = "Hari", email = "DUPLICATE@example.test", password = "StrongPass123!" });
        Assert.Equal(HttpStatusCode.Conflict, replay.StatusCode);
    }

    [Fact]
    public async Task LandingPage_ReturnsHtml()
    {
        using var client = factory.CreateClient();
        var response = await client.GetAsync("/");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("Create your account", await response.Content.ReadAsStringAsync());
    }
}
