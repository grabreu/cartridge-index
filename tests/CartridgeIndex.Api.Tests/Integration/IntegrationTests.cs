namespace CartridgeIndex.Api.Tests.Integration;

[CollectionDefinition(nameof(IntegrationTests))]
public sealed class IntegrationTests : ICollectionFixture<CustomWebApplicationFactory>;
