resource "azurerm_cosmosdb_sql_database" "main" {
  name                = "cartridge-index"
  resource_group_name = data.azurerm_resource_group.platform.name
  account_name        = data.azurerm_cosmosdb_account.platform.name
}

resource "azapi_resource" "games_container" {
  type      = "Microsoft.DocumentDB/databaseAccounts/sqlDatabases/containers@2026-07-15"
  name      = "games"
  parent_id = azurerm_cosmosdb_sql_database.main.id

  body = {
    properties = {
      resource = {
        id           = "games"
        partitionKey = { paths = ["/id"], kind = "Hash" }

        vectorEmbeddingPolicy = {
          vectorEmbeddings = [{
            path             = "/embedding"
            dataType         = "float32"
            dimensions       = 1536
            distanceFunction = "cosine"
          }]
        }

        indexingPolicy = {
          includedPaths = [{ path = "/*" }]
          excludedPaths = [{ path = "/embedding/*" }, { path = "/\"_etag\"/?" }]
          vectorIndexes = [{ path = "/embedding", type = "quantizedFlat" }]
        }
      }

      options = { throughput = 400 }
    }
  }
}
