resource "azurerm_user_assigned_identity" "cd" {
  name                = "id-cartridgeindex-cd-prod-brs"
  resource_group_name = data.azurerm_resource_group.platform.name
  location            = data.azurerm_resource_group.platform.location

  tags = { project = "cartridge-index" }
}

resource "azurerm_federated_identity_credential" "cd" {
  name                      = "github-main"
  user_assigned_identity_id = azurerm_user_assigned_identity.cd.id

  issuer   = "https://token.actions.githubusercontent.com"
  audience = ["api://AzureADTokenExchange"]
  subject  = "repo:grabreu@314079170/cartridge-index@1481260308:ref:refs/heads/main"
}

resource "azurerm_role_assignment" "cd_app" {
  principal_id   = azurerm_user_assigned_identity.cd.principal_id
  principal_type = "ServicePrincipal"

  role_definition_name = "Container Apps Contributor"
  scope                = azurerm_container_app.app.id
}
