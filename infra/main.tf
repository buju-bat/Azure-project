resource "azurerm_resource_group" "todo" {
  name     = var.resource_group_name
  location = var.location
}

resource "azurerm_service_plan" "todo" {
  name                = var.app_service_plan_name
  resource_group_name = azurerm_resource_group.todo.name
  location            = azurerm_resource_group.todo.location
  os_type             = "Linux"
  sku_name            = var.sku_name
}

resource "azurerm_linux_web_app" "todo" {
  name                = var.web_app_name
  resource_group_name = azurerm_resource_group.todo.name
  location            = azurerm_service_plan.todo.location
  service_plan_id     = azurerm_service_plan.todo.id

  site_config {
    application_stack {
      dotnet_version = "10.0"
    }
    app_command_line = "dotnet TodoApp.dll"
  }
}
