# Reclamos Aguas Cordobesas · Parcial de Programación I

> Parcial de **Programación I** · Tecnicatura Universitaria en Programación, UTN FRC.
>
> **Trabajo individual.**

Aplicación de escritorio para registrar los reclamos de los usuarios de Aguas Cordobesas sobre los servicios que presta la empresa en la ciudad.

## Funcionalidades

- Grilla de reclamos que se carga con todos los registros o filtrada por usuario, mostrando número, usuario y servicio.
- Formulario de alta de reclamos, con el combo de servicios cargado desde la base de datos.
- Validación de campos y tipos según la definición de las tablas.
- Reglas de negocio: no se registran reclamos con fecha futura, y un usuario con servicio Social no puede tener el servicio cortado.
- Confirmación antes de cerrar el formulario.

## Tecnologías

| Capa | Stack |
|---|---|
| Aplicación | C#, Windows Forms (.NET Framework 4.7.2) |
| Base de datos | SQL Server, ADO.NET |

Arquitectura en capas: Presentación, Negocio y Datos.

## Cómo ejecutarlo

1. Crear la base de datos con `scriptAguasCordobesas.sql` en una instancia local de SQL Server.
2. Revisar la cadena `cadenaConexion` en `Properties/Resources.resx` (por defecto apunta a `.\SQLEXPRESS`).
3. Abrir `AguasCordobesas.sln` en Visual Studio y ejecutar.

La consigna completa está en `EnunciadoParcialPIL.pdf`.
