resource "azurerm_container_app" "app" {
  name                         = "ca-cartridgeindex-prod-brs"
  resource_group_name          = data.azurerm_resource_group.platform.name
  container_app_environment_id = data.azurerm_container_app_environment.platform.id

  revision_mode         = "Single"
  workload_profile_name = "Consumption"

  identity {
    type         = "UserAssigned"
    identity_ids = [azurerm_user_assigned_identity.app.id]
  }

  secret {
    name                = "api-key"
    key_vault_secret_id = "${data.azurerm_key_vault.platform.vault_uri}secrets/cartridge-index-api-key"
    identity            = azurerm_user_assigned_identity.app.id
  }

  ingress {
    external_enabled = true
    target_port      = 8080

    traffic_weight {
      latest_revision = true
      percentage      = 100
    }
  }

  template {
    min_replicas = 0
    max_replicas = 1

    container {
      name   = "api"
      image  = "ghcr.io/grabreu/cartridge-index:b0926488361cc2cf4888ed8ece7a023aea90f4de"
      cpu    = 0.25
      memory = "0.5Gi"

      env {
        name  = "ConnectionStrings__Cosmos"
        value = data.azurerm_cosmosdb_account.platform.endpoint
      }

      env {
        name  = "AZURE_CLIENT_ID"
        value = azurerm_user_assigned_identity.app.client_id
      }

      env {
        name        = "Authentication__Schemes__ApiKey__Key"
        secret_name = "api-key"
      }
    }
  }

  lifecycle {
    ignore_changes = [template[0].container[0].image]
  }

  depends_on = [azurerm_role_assignment.app_api_key]

  tags = { project = "cartridge-index" }
}
