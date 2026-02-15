# ShopList

App MAUI de lista de compras. Primera versión con CRUD de listas e ítems.

## Idiomas

- Inglés (en)
- Español (es)
- Francés (fr)

El idioma se detecta automáticamente según la configuración del dispositivo.

## Funcionalidades (v1)

- **Listas**: crear, editar, eliminar listas
- **Ítems**: crear, editar, eliminar ítems en cada lista
- Marcar ítems como comprados (check)
- Datos guardados localmente con SQLite

## Requisitos

- .NET 9.0 SDK
- Workload MAUI: `dotnet workload install maui`

## Ejecutar

```bash
# Windows
dotnet build -f net9.0-windows10.0.19041.0
dotnet run -f net9.0-windows10.0.19041.0

# Android (requiere emulador o dispositivo)
dotnet build -f net9.0-android
dotnet run -f net9.0-android
```

## Estructura

- `Models/` - ShoppingList, ShoppingListItem
- `Services/` - IDataService, DataService (SQLite)
- `ViewModels/` - MVVM ViewModels
- `Pages/` - Páginas XAML
- `Resources/Strings/` - Recursos de localización (AppResources.resx, .es.resx, .fr.resx)
- `Helpers/` - LocalizationHelper
