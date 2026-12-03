using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;

namespace CartridgeIndex.Api.Infrastructure.OpenApi;

public sealed class ApiInfoDocumentTransformer : IOpenApiDocumentTransformer
{
    public Task TransformAsync(OpenApiDocument document, OpenApiDocumentTransformerContext context, CancellationToken cancellationToken)
    {
        document.Info = new OpenApiInfo
        {
            Title = "Cartridge Index API",
            Version = "v1",
            Description = "Semantic search over a game catalog with .NET, Azure Cosmos DB and Azure OpenAI embeddings",
            Contact = new() { Name = "Gabriel Abreu", Url = new("https://grabreu.dev") }
        };
        document.Servers = [];

        return Task.CompletedTask;
    }
}
