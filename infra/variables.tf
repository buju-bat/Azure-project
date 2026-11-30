variable "resource_group_name" {
  type        = string
  description = "Name of the resource group to create."
  default     = "rg-todo-learn-tf"
}

variable "location" {
  type        = string
  description = "Azure region, for example eastus or westeurope."
  default     = "eastus"
}

variable "app_service_plan_name" {
  type        = string
  description = "Name of the App Service plan."
  default     = "plan-todo-learn-tf"
}

variable "web_app_name" {
  type        = string
  description = "Globally unique Web App name (becomes *.azurewebsites.net)."
}

variable "sku_name" {
  type        = string
  description = "App Service SKU. F1 is free when Azure allows it. On Linux, F1 often fails — read lesson 10 Stop/money before using B1 with free credits."
  default     = "F1"
}
