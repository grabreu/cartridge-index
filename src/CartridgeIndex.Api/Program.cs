using System.Reflection;
using System.Text.Json;
using Azure.Identity;
using CartridgeIndex.Api;
using CartridgeIndex.Api.Data;
using CartridgeIndex.Api.Features;
using FluentValidation;
using HealthChecks.CosmosDb;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.Azure.Cosmos;
using Microsoft.Extensions.Options;
using Microsoft.OpenApi;
using Scalar.AspNetCore;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

builder.Host.UseSerilog((context, services, configuration) =>
{
    configuration.ReadFrom.Configuration(context.Configuration)
        .ReadFrom.Services(services)
        .Enrich.FromLogContext();
});

builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

builder.Services.AddHealthChecks()
    .AddAzureCosmosDB(
        optionsFactory: sp =>
        {
            var options = sp.GetRequiredService<IOptions<CosmosOptions>>().Value;
            return new AzureCosmosDbHealthCheckOptions
            {
                DatabaseId = options.DatabaseName,
                ContainerIds = [options.GamesContainerName]
            };
        },
        tags: ["ready"]);

builder.Services.AddOpenApi(options =>
{
    options.AddDocumentTransformer((document, _, _) =>
    {
        document.Info = new OpenApiInfo
        {
            Title = "Cartridge Index API",
            Version = "v1",
            Description = "Semantic search over a game catalog with .NET, Azure Cosmos DB and Azure OpenAI embeddings",
            Contact = new()
            {
                Name = "Gabriel Abreu",
                Url = new("https://grabreu.dev")
            }
        };
        document.Servers = [];
        return Task.CompletedTask;
    });
});

builder.Services.AddOptions<CosmosOptions>()
    .BindConfiguration(CosmosOptions.SectionName)
    .ValidateDataAnnotations()
    .Validate(
        options => options.HasConnection,
        "Set Cosmos:ConnectionString (emulator) or Cosmos:Endpoint (Azure)")
    .ValidateOnStart();

builder.Services.AddSingleton(sp =>
{
    var options = sp.GetRequiredService<IOptions<CosmosOptions>>().Value;
    var hasConnectionString = !string.IsNullOrWhiteSpace(options.ConnectionString);

    var clientOptions = new CosmosClientOptions
    {
        UseSystemTextJsonSerializerWithOptions = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        },
        ConnectionMode = hasConnectionString ? ConnectionMode.Gateway : ConnectionMode.Direct
    };

    return hasConnectionString
        ? new CosmosClient(options.ConnectionString, clientOptions)
        : new CosmosClient(options.Endpoint, new DefaultAzureCredential(), clientOptions);
});
builder.Services.AddSingleton<CosmosContainers>();

builder.Services.AddMediator(options =>
{
    options.ServiceLifetime = ServiceLifetime.Scoped;
    options.PipelineBehaviors =
    [
        typeof(ValidationBehavior<,>)
    ];
});
builder.Services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());

var app = builder.Build();

app.UseSerilogRequestLogging();
app.UseExceptionHandler();

app.MapHealthChecks("/health/live", new HealthCheckOptions
{
    Predicate = _ => false
});

app.MapHealthChecks("/health/ready", new HealthCheckOptions
{
    Predicate = check => check.Tags.Contains("ready")
});

app.MapCreateGameEndpoint();
app.MapGetGameEndpoint();

app.MapOpenApi();
app.MapScalarApiReference();
app.MapGet("/", () => Results.Redirect("/scalar")).ExcludeFromDescription();

await app.RunAsync();
