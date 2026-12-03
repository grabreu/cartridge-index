using System.Net;
using Shouldly;

namespace CartridgeIndex.Api.Tests.Integration.Infrastructure;

[Collection(nameof(IntegrationTests))]
public sealed class HealthTests(CustomWebApplicationFactory factory)
{
    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task ReadinessIsHealthyWhenTheDatabaseIsReachable()
    {
        var response = await _client.GetAsync("/health/ready", TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
    }
}
