# cartridge-index

[![CI](https://github.com/grabreu/cartridge-index/actions/workflows/ci.yml/badge.svg?branch=main)](https://github.com/grabreu/cartridge-index/actions/workflows/ci.yml)
[![License](https://img.shields.io/github/license/grabreu/cartridge-index)](LICENSE)

Semantic search over a game catalog with .NET, Azure Cosmos DB and Azure OpenAI embeddings

## Development

Requires the .NET 11 SDK and Docker.

1. Start the Cosmos DB emulator with the `cosmos` profile from [grabreu/infra](https://github.com/grabreu/infra/tree/main/local).
2. In the Data Explorer (<http://localhost:1234>), create the database `cartridge-index` and the container `games` with partition key `/id`.
3. Set the secrets, using the [emulator key](https://learn.microsoft.com/azure/cosmos-db/emulator) and any value as API key:

   ```bash
   dotnet user-secrets set "ConnectionStrings:Cosmos" "AccountEndpoint=http://localhost:8081/;AccountKey=<emulator-key>" --project src/CartridgeIndex.Api
   dotnet user-secrets set "Authentication:Schemes:ApiKey:Key" "<api-key>" --project src/CartridgeIndex.Api
   ```

4. Run the API:

   ```bash
   dotnet run --project src/CartridgeIndex.Api
   ```

Open <http://localhost:5008> for the API reference. The game endpoints require the API key in the `X-Api-Key` header.

## Tests

```bash
dotnet test
```

The integration tests start their own emulator with Testcontainers, so Docker must be running.

## License

Licensed under the [MIT License](LICENSE).
