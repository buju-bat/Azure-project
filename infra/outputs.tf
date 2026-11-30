output "resource_group_name" {
  value = azurerm_resource_group.todo.name
}

output "web_app_name" {
  value = azurerm_linux_web_app.todo.name
}

output "web_app_url" {
  value = "https://${azurerm_linux_web_app.todo.default_hostname}"
}
