terraform {
  required_version = ">= 1.5.0"

  required_providers {
    azurerm = {
      source  = "hashicorp/azurerm"
      version = "~> 4.0"
    }
  }
}

# Authenticates using Azure CLI (`az login`) or environment variables.
# Do not put secrets in this repo.
provider "azurerm" {
  features {}
}
