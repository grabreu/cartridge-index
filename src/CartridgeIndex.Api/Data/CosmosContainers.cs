using Microsoft.Azure.Cosmos;

namespace CartridgeIndex.Api.Data;

public sealed class CosmosContainers(CosmosClient client)
{
    public const string DatabaseName = "cartridge-index";
    public const string GamesContainerName = "games";

    public Container Games => client.GetContainer(DatabaseName, GamesContainerName);
}

