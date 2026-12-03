using System.Net;
using CartridgeIndex.Api.Data;
using CartridgeIndex.Api.Data.Entities;
using Desfecho;
using FluentValidation;
using Mediator;
using Microsoft.Azure.Cosmos;

namespace CartridgeIndex.Api.Features;

public sealed record DeleteGameCommand(Guid GameId) : ICommand<Result>;

public sealed class DeleteGameValidator : AbstractValidator<DeleteGameCommand>
{
    public DeleteGameValidator()
    {
        RuleFor(x => x.GameId)
            .NotEmpty();
    }
}

public sealed class DeleteGameHandler(CosmosContainers containers) : ICommandHandler<DeleteGameCommand, Result>
{
    public async ValueTask<Result> Handle(DeleteGameCommand command, CancellationToken cancellationToken)
    {
        var id = command.GameId.ToString();

        try
        {
            await containers.Games.DeleteItemAsync<Game>(
                id,
                new PartitionKey(id),
                cancellationToken: cancellationToken);

            return Result.Success();
        }
        catch (CosmosException ex) when (ex.StatusCode == HttpStatusCode.NotFound)
        {
            return Result.NotFound("Game not found.");
        }
    }
}

public static class DeleteGameEndpoint
{
    public static RouteHandlerBuilder MapDeleteGameEndpoint(this IEndpointRouteBuilder endpoints)
    {
        return endpoints
            .MapDelete("/games/{gameId:guid}", HandleAsync)
            .WithTags("Games")
            .WithName("DeleteGame")
            .WithSummary("Delete Game")
            .WithDescription("Deletes a game from the catalog by its unique identifier.")
            .Produces(StatusCodes.Status204NoContent)
            .ProducesValidationProblem()
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .RequireAuthorization();
    }

    private static ValueTask<IResult> HandleAsync(Guid gameId, ISender sender, CancellationToken cancellationToken)
    {
        var command = new DeleteGameCommand(gameId);
        return sender.Send(command, cancellationToken).ToNoContent();
    }
}
