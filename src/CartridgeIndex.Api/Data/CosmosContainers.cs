using Microsoft.Azure.Cosmos;
using Microsoft.Extensions.Options;

namespace CartridgeIndex.Api.Data;

public sealed class CosmosContainers(CosmosClient client, IOptions<CosmosOptions> options)
{
    private readonly CosmosOptions _options = options.Value;

    public Container Games => client.GetContainer(_options.DatabaseName, _options.GamesContainerName);
}

