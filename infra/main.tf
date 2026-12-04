terraform {
  cloud {
    organization = "grabreu"

    workspaces {
      name = "infra-cartridge-index"
    }
  }

  required_providers {
    azurerm = {
      source  = "hashicorp/azurerm"
      version = "~> 5.0"
    }
  }
}

provider "azurerm" {
  features {}
}
