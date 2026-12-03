using Microsoft.Azure.Cosmos;
using Testcontainers.CosmosDb;

namespace CartridgeIndex.Api.Tests;

public sealed class VectorQueryTests : IAsyncLifetime
{
    private const int Dimensions = 1536;

    private readonly CosmosDbContainer _container =
        new CosmosDbBuilder("mcr.microsoft.com/cosmosdb/linux/azure-cosmos-emulator:vnext-latest").Build();

    public async ValueTask InitializeAsync()
    {
        await _container.StartAsync(TestContext.Current.CancellationToken);
    }

    public ValueTask DisposeAsync()
    {
        return _container.DisposeAsync();
    }

    [Fact]
    public async Task VectorQueryReturnsMostSimilarFirst()
    {
        var cancellationToken = TestContext.Current.CancellationToken;

        using var client = new CosmosClient(_container.GetConnectionString(), new CosmosClientOptions
        {
            ConnectionMode = ConnectionMode.Gateway
        });

        var database = await client.CreateDatabaseIfNotExistsAsync(
            "cartridge-index",
            cancellationToken: cancellationToken);

        // The emulator rejects quantizedFlat indexes and excluding the vector path from indexing,
        // so the production indexing policy cannot be reproduced here.
        var properties = new ContainerProperties("games", "/id")
        {
            VectorEmbeddingPolicy = new(
            [
                new Embedding
                {
                    Path = "/embedding",
                    DataType = VectorDataType.Float32,
                    Dimensions = Dimensions,
                    DistanceFunction = DistanceFunction.Cosine
                }
            ])
        };

        var response = await database.Database.CreateContainerIfNotExistsAsync(
            properties,
            cancellationToken: cancellationToken);
        var games = response.Container;

        // Inserted out of order, so the expected result cannot come from insertion order.
        await CreateGameAsync(games, "unrelated", CreateEmbedding(0f, 1f), cancellationToken);
        await CreateGameAsync(games, "identical", CreateEmbedding(1f, 0f), cancellationToken);
        await CreateGameAsync(games, "similar", CreateEmbedding(0.7f, 0.7f), cancellationToken);

        var query = new QueryDefinition("SELECT TOP 3 VALUE c.id FROM c ORDER BY VectorDistance(c.embedding, @vector)")
            .WithParameter("@vector", CreateEmbedding(1f, 0f));

        var ids = new List<string>();
        using var iterator = games.GetItemQueryIterator<string>(query);

        while (iterator.HasMoreResults)
        {
            ids.AddRange(await iterator.ReadNextAsync(cancellationToken));
        }

        Assert.Equal(["identical", "similar", "unrelated"], ids);
    }

    private static async Task CreateGameAsync(
        Container container,
        string id,
        float[] embedding,
        CancellationToken cancellationToken)
    {
        await container.CreateItemAsync(
            new { id, embedding },
            new PartitionKey(id),
            cancellationToken: cancellationToken);
    }

    private static float[] CreateEmbedding(float first, float second)
    {
        var embedding = new float[Dimensions];
        embedding[0] = first;
        embedding[1] = second;
        return embedding;
    }
}
