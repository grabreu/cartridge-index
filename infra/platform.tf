data "azurerm_resource_group" "platform" {
  name = "rg-grabreu-prod-brs"
}

data "azurerm_container_app_environment" "platform" {
  name                = "cae-grabreu-prod-brs"
  resource_group_name = data.azurerm_resource_group.platform.name
}

data "azurerm_cosmosdb_account" "platform" {
  name                = "cosmos-grabreu-prod-brs"
  resource_group_name = data.azurerm_resource_group.platform.name
}

data "azurerm_key_vault" "platform" {
  name                = "kv-grabreu-prod-brs"
  resource_group_name = data.azurerm_resource_group.platform.name
}
