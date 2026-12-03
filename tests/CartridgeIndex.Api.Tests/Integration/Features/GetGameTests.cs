using System.Net;
using CartridgeIndex.Api.Features;
using CartridgeIndex.Api.Infrastructure.Authentication;
using Microsoft.AspNetCore.Mvc;
using Shouldly;

namespace CartridgeIndex.Api.Tests.Integration.Features;

[Collection(nameof(IntegrationTests))]
public sealed class GetGameTests(CustomWebApplicationFactory factory)
{
    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task GettingAGameReturnsItsDetails()
    {
        var createGameRequest = new CreateGameRequest("Dark Souls", "Challenging action RPG.");

        var createGameResponse = await _client.PostAsJsonAsync(
            "/games",
            createGameRequest,
            TestContext.Current.CancellationToken);

        createGameResponse.StatusCode.ShouldBe(HttpStatusCode.Created);
        createGameResponse.Headers.Location.ShouldNotBeNull();

        var gameDto = await _client.GetFromJsonAsync<GameDto>(
            createGameResponse.Headers.Location,
            TestContext.Current.CancellationToken);

        gameDto.ShouldNotBeNull();
        gameDto.Title.ShouldBe(createGameRequest.Title);
        gameDto.Description.ShouldBe(createGameRequest.Description);
    }

    [Fact]
    public async Task GettingAGameWithoutAnApiKeyIsRejected()
    {
        _client.DefaultRequestHeaders.Remove(ApiKeyAuthenticationDefaults.HeaderName);

        var getGameResponse = await _client.GetAsync(
            $"/games/{Guid.CreateVersion7()}",
            TestContext.Current.CancellationToken);

        getGameResponse.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task GettingAGameWithAnEmptyGameIdIsRejected()
    {
        var getGameResponse = await _client.GetAsync(
            $"/games/{Guid.Empty}",
            TestContext.Current.CancellationToken);

        getGameResponse.StatusCode.ShouldBe(HttpStatusCode.BadRequest);

        var validationProblemDetails = await getGameResponse.Content.ReadFromJsonAsync<ValidationProblemDetails>(TestContext.Current.CancellationToken);
        validationProblemDetails.ShouldNotBeNull();
        validationProblemDetails.Errors.ShouldContainKey("GameId");
    }

    [Fact]
    public async Task GettingAGameThatDoesNotExistReturnsNotFound()
    {
        var getGameResponse = await _client.GetAsync(
            $"/games/{Guid.CreateVersion7()}",
            TestContext.Current.CancellationToken);

        getGameResponse.StatusCode.ShouldBe(HttpStatusCode.NotFound);
    }
}
