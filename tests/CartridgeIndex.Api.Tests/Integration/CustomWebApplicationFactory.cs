using CartridgeIndex.Api.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Azure.Cosmos;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Testcontainers.CosmosDb;

namespace CartridgeIndex.Api.Tests.Integration;

public sealed class CustomWebApplicationFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    private readonly CosmosDbContainer _container = new CosmosDbBuilder("mcr.microsoft.com/cosmosdb/linux/azure-cosmos-emulator:vnext-latest").Build();

    public async ValueTask InitializeAsync()
    {
        await _container.StartAsync();

        var options = Services.GetRequiredService<IOptions<CosmosOptions>>().Value;
        var client = Services.GetRequiredService<CosmosClient>();

        var response = await client.CreateDatabaseIfNotExistsAsync(options.DatabaseName);
        await response.Database.CreateContainerIfNotExistsAsync(options.GamesContainerName, "/id");
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseSetting("Cosmos:ConnectionString", _container.GetConnectionString());
    }

    public override async ValueTask DisposeAsync()
    {
        await base.DisposeAsync();
        await _container.DisposeAsync();
    }
}
