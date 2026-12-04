resource "azurerm_user_assigned_identity" "app" {
  name                = "id-cartridgeindex-prod-brs"
  resource_group_name = data.azurerm_resource_group.platform.name
  location            = data.azurerm_resource_group.platform.location

  tags = { project = "cartridge-index" }
}

resource "azurerm_cosmosdb_sql_role_assignment" "app" {
  resource_group_name = data.azurerm_resource_group.platform.name
  account_name        = data.azurerm_cosmosdb_account.platform.name

  principal_id       = azurerm_user_assigned_identity.app.principal_id
  role_definition_id = "${data.azurerm_cosmosdb_account.platform.id}/sqlRoleDefinitions/00000000-0000-0000-0000-000000000002"
  scope              = "${data.azurerm_cosmosdb_account.platform.id}/dbs/${azurerm_cosmosdb_sql_database.main.name}"
}

resource "azurerm_role_assignment" "app_api_key" {
  principal_id   = azurerm_user_assigned_identity.app.principal_id
  principal_type = "ServicePrincipal"

  role_definition_name = "Key Vault Secrets User"
  scope                = "${data.azurerm_key_vault.platform.id}/secrets/cartridge-index-api-key"
}
