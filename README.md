# Prueba Técnica AHVA - Programador Web

Aplicación web funcional desarrollada para la prueba técnica del puesto de Programador Web.

El objetivo fue replicar lo más fielmente posible las pantallas y flujos proporcionados en Figma, implementando una solución local con autenticación, validación de usuario, control de errores, flujo de mensajes y base de datos SQL Server.

## Tecnologías utilizadas

- ASP.NET Core MVC
- Bootstrap
- JavaScript
- SQL Server
- Entity Framework Core
- Docker / Docker Compose
- Git

## Funcionalidades implementadas

- Pantalla inicial de bienvenida.
- Inicio de sesión con tipo de documento, usuario y contraseña.
- Validaciones del lado del cliente con JavaScript.
- Validaciones del lado del servidor con ASP.NET Core MVC.
- Validación de usuario contra SQL Server.
- Creación automática de la base de datos y tabla de usuarios mediante Entity Framework Core.
- Usuario demo inicial para pruebas.
- Mensajes de error diferenciados para usuario incorrecto y contraseña incorrecta.
- Control de intentos fallidos.
- Bloqueo temporal de cuenta después de 3 intentos incorrectos.
- Pantalla de cuenta bloqueada.
- Pantalla de perfil de usuario.
- Modal de sesión por expirar.
- Redirección al login por sesión expirada.
- Diseño basado en Bootstrap y CSS personalizado para acercarse al diseño de Figma.

## Credenciales de prueba

La aplicación crea automáticamente un usuario demo al iniciar, únicamente para facilitar la revisión de la prueba técnica.

Usuario demo: 46844596

Contraseña demo: 123456

## Ejecución recomendada con Docker

Esta es la forma recomendada para ejecutar el proyecto, ya que no requiere instalar SQL Server ni .NET directamente en el equipo.

Desde la carpeta raíz del proyecto ejecutar:

docker compose up web

Luego abrir en el navegador:

http://localhost:8085

Docker Compose levanta:

- Un contenedor para SQL Server.
- Un contenedor para la aplicación ASP.NET Core MVC.

## Ejecución sin Docker

También puede ejecutarse sin Docker, siempre que el equipo tenga instalado:

- .NET SDK 8
- SQL Server
- Una cadena de conexión válida hacia SQL Server

Pasos generales:

cd AhvaPrueba
dotnet restore
dotnet run

En caso de ejecutar sin Docker, se debe configurar la cadena de conexión DefaultConnection en appsettings.json, appsettings.Development.json o mediante variable de entorno.

## Decisiones técnicas

Se utilizó ASP.NET Core MVC para separar la lógica en modelos, controladores, vistas y acceso a datos.

Bootstrap fue utilizado como base visual de la interfaz, complementado con CSS personalizado para acercar la apariencia al diseño proporcionado en Figma.

JavaScript fue utilizado para interacciones del lado del cliente, como validación de campos y mostrar u ocultar la contraseña.

SQL Server fue utilizado como base de datos principal para validar el inicio de sesión contra una tabla de usuarios.

Entity Framework Core fue utilizado para manejar la conexión con SQL Server y crear automáticamente la estructura de la base de datos si no existe.

Docker fue incorporado para facilitar la ejecución local del proyecto, permitiendo levantar la aplicación y SQL Server con un solo comando.

Git fue utilizado para el control de versiones durante el desarrollo.

## Nota de seguridad

Para efectos de la prueba técnica, la contraseña del usuario demo se maneja de forma simple.

En un entorno productivo se recomienda implementar hash de contraseñas, políticas de autenticación más robustas, protección avanzada de sesiones y gestión segura de credenciales.
