using System.Net;
using CartridgeIndex.Api.Features;
using Microsoft.AspNetCore.Mvc;
using Shouldly;

namespace CartridgeIndex.Api.Tests.Integration.Features;

[Collection(nameof(IntegrationTests))]
public sealed class CreateGameTests(CustomWebApplicationFactory factory)
{
    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task CreatingAGameReturnsItsDetailsAndLocation()
    {
        var createGameRequest = new CreateGameRequest("Dark Souls", "Challenging action RPG.");

        var createGameResponse = await _client.PostAsJsonAsync(
            "/games",
            createGameRequest,
            TestContext.Current.CancellationToken);

        createGameResponse.StatusCode.ShouldBe(HttpStatusCode.Created);

        var gameDto = await createGameResponse.Content.ReadFromJsonAsync<GameDto>(TestContext.Current.CancellationToken);
        gameDto.ShouldNotBeNull();
        gameDto.Title.ShouldBe(createGameRequest.Title);
        gameDto.Description.ShouldBe(createGameRequest.Description);

        createGameResponse.Headers.Location.ShouldNotBeNull();
        createGameResponse.Headers.Location.ToString().ShouldBe($"/games/{gameDto.Id}");
    }

    [Fact]
    public async Task CreatingAGameWithInvalidDataIsRejected()
    {
        var createGameRequest = new CreateGameRequest(string.Empty, "Challenging action RPG.");

        var createGameResponse = await _client.PostAsJsonAsync(
            "/games",
            createGameRequest,
            TestContext.Current.CancellationToken);

        createGameResponse.StatusCode.ShouldBe(HttpStatusCode.BadRequest);

        var validationProblemDetails = await createGameResponse.Content.ReadFromJsonAsync<ValidationProblemDetails>(TestContext.Current.CancellationToken);
        validationProblemDetails.ShouldNotBeNull();
        validationProblemDetails.Errors.ShouldContainKey("Title");
    }
}
