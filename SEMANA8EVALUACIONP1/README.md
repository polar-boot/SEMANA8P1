# Sistema de Facturación Electrónica

## Descripción
Aplicación de escritorio desarrollada con C# y Windows Forms que permite gestionar facturas electrónicas, clientes, productos y detalles de facturas.

## Requisitos
- .NET Framework 4.7.2
- Visual Studio 2015 o superior
- SQL Server Express LocalDB

## Instalación
1. Clonar o descargar el repositorio
2. Abrir el proyecto en Visual Studio
3. Restaurar los paquetes NuGet (Herramientas > Administrador de paquetes NuGet > Consola del Administrador de paquetes)
   ```
   Update-Database
   ```
4. Compilar y ejecutar la aplicación

## Estructura del Proyecto

### Carpetas
- **Models**: Entidades del modelo de datos (Cliente, Producto, Factura, DetalleFactura)
- **Data**: Contexto de Entity Framework (FacturacionContext)
- **Repositories**: Implementación del patrón Repository para cada entidad
- **Services**: Capa de servicios con lógica de negocio
- **Forms**: Interfaces gráficas de usuario

### Características
- ✓ CRUD completo para Clientes
- ✓ CRUD completo para Productos
- ✓ CRUD completo para Facturas
- ✓ Gestión de Detalles de Factura
- ✓ Reporte de Facturas por Cliente
- ✓ Exportación de reportes a archivo de texto
- ✓ Opción para imprimir reportes

## Base de Datos
La aplicación utiliza una base de datos SQL Server LocalDB con el nombre: **FacturacionDB**

Tablas:
- Clientes
- Productos
- Facturas
- DetallesFactura

## Uso
1. Ejecutar la aplicación
2. En el menú principal, seleccionar la opción deseada:
   - Gestión de Clientes: Crear, actualizar, eliminar clientes
   - Gestión de Productos: Crear, actualizar, eliminar productos
   - Gestión de Facturas: Crear facturas, agregar detalles, generar reportes

## Tecnologías Utilizadas
- C# (.NET Framework 4.7.2)
- Entity Framework 6.4.4
- Windows Forms
- SQL Server

## Autor
Sistema de Facturación Electrónica - P1 Evaluación

## Licencia
Este proyecto es de uso académico.
