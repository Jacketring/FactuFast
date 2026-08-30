# FactuFast

Aplicación de escritorio para gestionar ventas, compras, inventario y facturación de un pequeño negocio. Fue desarrollada como Trabajo de Fin de Grado en 2024 con C#, Windows Forms y SQL Server.

![C#](https://img.shields.io/badge/C%23-.NET%20Framework%204.7.2-512BD4?logo=dotnet&logoColor=white)
![Windows Forms](https://img.shields.io/badge/UI-Windows%20Forms-0078D4?logo=windows&logoColor=white)
![SQL Server](https://img.shields.io/badge/DB-SQL%20Server-CC2927?logo=microsoftsqlserver&logoColor=white)

## Funcionalidades

- Inicio de sesión, usuarios, roles y permisos.
- Gestión de clientes, proveedores, categorías y productos.
- Control de stock y precios de compra y venta.
- Registro y consulta de compras.
- Registro y consulta de ventas y facturas.
- Datos configurables del negocio.
- Exportación de productos a Excel mediante ClosedXML.
- Generación de comprobantes y reportes PDF mediante iTextSharp.
- Informes de compras y ventas.

## Arquitectura

La solución separa responsabilidades en cuatro proyectos:

```mermaid
flowchart LR
    UI[CapPresentacion<br/>Windows Forms] --> BL[CapaNegocio]
    BL --> DL[CapaDatos]
    DL --> DB[(SQL Server)]
    UI --> EN[CapaEntidad]
    BL --> EN
    DL --> EN
```

| Proyecto | Responsabilidad |
| --- | --- |
| `CapPresentacion` | Formularios, navegación, exportación a Excel y generación de PDF |
| `CapaNegocio` | Validaciones y reglas de negocio |
| `CapaDatos` | Consultas SQL y acceso a datos |
| `CapaEntidad` | Modelos compartidos por las distintas capas |

## Tecnologías

- C# y .NET Framework 4.7.2.
- Windows Forms.
- SQL Server y ADO.NET.
- ClosedXML para exportaciones Excel.
- iTextSharp para documentos PDF.
- FontAwesome.Sharp para iconografía.

## Cómo abrir el proyecto

### Requisitos

- Windows 10 u 11.
- Visual Studio 2019 o posterior con la carga de trabajo **Desarrollo de escritorio de .NET**.
- .NET Framework 4.7.2 Developer Pack.
- SQL Server o SQL Server Express.
- NuGet para restaurar las dependencias declaradas en `packages.config`.

### Pasos

1. Clona el repositorio.
2. Abre `Proyecto/Proyecto.sln` en Visual Studio.
3. Restaura los paquetes NuGet de la solución.
4. Crea una base de datos SQL Server llamada `FactuFast` con las tablas y procedimientos que utiliza la capa de datos.
5. Ajusta `cadena_conexion` en `Proyecto/CapPresentacion/App.config` a tu instancia de SQL Server.
6. Establece `CapPresentacion` como proyecto de inicio y ejecuta la solución.

> El repositorio conserva el código de la aplicación académica original. El script de creación de la base de datos no forma parte de esta versión pública, por lo que debe proporcionarse un esquema compatible antes de ejecutar el programa.

## Estructura

```text
Proyecto/
├── CapaDatos/
├── CapaEntidad/
├── CapaNegocio/
├── CapPresentacion/
└── Proyecto.sln
```

## Estado

Proyecto académico finalizado. Se publica como muestra de una aplicación empresarial de escritorio organizada mediante arquitectura por capas.

## Autor

Desarrollado por [José Hurtado de Mendoza Suárez](https://josehurtado.dev).
