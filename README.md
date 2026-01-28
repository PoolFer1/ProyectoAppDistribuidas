# Sistema de Gestión Empresarial - ERP

Sistema completo de gestión empresarial desarrollado con ASP.NET Core 8.0, que incluye módulos de Inventario, Facturación, Cuentas por Cobrar, Bancos y Dashboard.

## 🚀 Características

### Módulos Implementados
- ✅ **Usuarios**: Gestión completa de usuarios
- ✅ **Inventario**: Productos, Categorías, Proveedores, Kardex
- ✅ **Clientes**: Base de datos de clientes
- ✅ **Bancos**: Cuentas bancarias, métodos de pago, movimientos
- ✅ **Facturación**: Ventas con reducción automática de inventario
- ✅ **Cuentas por Cobrar**: Gestión de cobros y pagos
- ✅ **Dashboard**: Estadísticas y reportes en tiempo real

## 🛠️ Tecnologías

- **Backend**: ASP.NET Core 8.0 Web API
- **Frontend**: ASP.NET Core MVC 8.0
- **Base de Datos**: SQL Server
- **ORM**: Entity Framework Core
- **UI**: Bootstrap 5, jQuery

## 📋 Requisitos Previos

- .NET 8.0 SDK
- SQL Server 2019 o superior
- Visual Studio 2022 o VS Code

## ⚙️ Configuración

### 1. Base de Datos

Ejecutar el script SQL ubicado en:
```
ProyectoP2.API/Query Database/Query Database/SQLQuery1.sql
```

### 2. Configuración de API

Editar `ProyectoP2.API/appsettings.json`:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=TU_SERVIDOR;Database=proyecto_p2_db;Trusted_Connection=True;TrustServerCertificate=True"
  }
}
```

### 3. Configuración Web (Opcional)

Si deseas usar autenticación de Google, editar `ProyectoP2.Web/appsettings.json`:
```json
{
  "ApiUrl": "https://localhost:7232/api/",
  "Authentication": {
    "Google": {
      "ClientId": "TU_GOOGLE_CLIENT_ID",
      "ClientSecret": "TU_GOOGLE_CLIENT_SECRET"
    }
  }
}
```

## 🚀 Ejecución

### Opción 1: Visual Studio
1. Abrir `proyecto_p2.sln`
2. Configurar múltiples proyectos de inicio (API y Web)
3. Presionar F5

### Opción 2: Terminal

Terminal 1 - API:
```bash
cd ProyectoP2.API
dotnet run --launch-profile https
```

Terminal 2 - Web:
```bash
cd ProyectoP2.Web
dotnet run --launch-profile https
```

### URLs
- **API**: https://localhost:7232
- **Web**: https://localhost:7015

## 📊 Funcionalidades Principales

### Dashboard
- Ventas del mes
- Productos más vendidos
- Cuentas pendientes de cobro
- Alertas de stock bajo

### Inventario
- CRUD de productos con códigos de barra
- Control de stock en tiempo real
- Kardex automático (ENTRADA/SALIDA)
- Alertas de reabastecimiento

### Facturación
- Interfaz dinámica de venta
- Validación de stock disponible
- Cálculo automático de impuestos (15%)
- Generación de número de factura automático
- Reducción automática de inventario

### Cuentas por Cobrar
- Listado con filtros avanzados
- Registro de pagos (parciales o totales)
- Integración con cuentas bancarias
- Reporte de cuentas vencidas
- Actualización automática de estados

### Bancos
- Gestión de múltiples cuentas bancarias
- Registro automático de movimientos
- Balance consolidado
- Métodos de pago configurables

## 🔒 Seguridad

- Validaciones del lado del cliente y servidor
- Manejo de transacciones con rollback
- Protección contra inyección SQL (EF Core)
- CORS configurado

## 📝 Notas Importantes

- Las credenciales de Google OAuth están en blanco por seguridad
- La base de datos debe crearse antes de ejecutar la aplicación
- Los puertos 7232 (API) y 7015 (Web) deben estar disponibles

## 👥 Autor

Desarrollado como proyecto académico - ESPE

## 📄 Licencia

Este proyecto es de uso académico.
