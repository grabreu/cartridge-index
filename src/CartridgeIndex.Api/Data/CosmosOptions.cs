using System.ComponentModel.DataAnnotations;

namespace CartridgeIndex.Api.Data;

public sealed class CosmosOptions
{
    public const string SectionName = "Cosmos";

    [Required] public string DatabaseName { get; init; } = string.Empty;
    [Required] public string GamesContainerName { get; init; } = string.Empty;

    public string? ConnectionString { get; init; } = string.Empty;
    public string? Endpoint { get; init; } = string.Empty;

    public bool HasConnection => !string.IsNullOrWhiteSpace(ConnectionString) || !string.IsNullOrWhiteSpace(Endpoint);
}

