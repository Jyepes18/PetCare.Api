# 🐾 PetCare API

PetCare API es el backend de una plataforma orientada a la gestión y contratación de servicios para mascotas, que permite conectar a propietarios de mascotas con prestadores de servicios especializados.

La aplicación permite administrar usuarios, mascotas, categorías, prestadores, servicios, horarios de disponibilidad, reservas y calificaciones mediante una API REST desarrollada en .NET 10 y PostgreSQL.

## 📋 Descripción del proyecto

PetCare surge como una solución a la necesidad de centralizar la búsqueda, contratación y administración de servicios relacionados con el cuidado de mascotas.

La plataforma permite que los propietarios consulten los servicios disponibles, seleccionen un prestador, verifiquen su disponibilidad y realicen reservas. Por su parte, los prestadores pueden administrar sus servicios, establecer horarios de atención y gestionar las solicitudes recibidas.

## 🚀 Tecnologías utilizadas

| Tecnología | Descripción |
|---|---|
| .NET 10 | Framework de desarrollo |
| C# | Lenguaje de programación |
| ASP.NET Core Web API | Desarrollo de servicios REST |
| PostgreSQL | Base de datos relacional |
| Dapper | Micro ORM para acceso a datos |
| Npgsql | Proveedor de conexión con PostgreSQL |
| JWT | Autenticación y autorización |
| ASP.NET Core Identity | Cifrado unidireccional de contraseñas mediante hashing |
| OpenAPI | Especificación de la API |
| Swagger UI | Documentación interactiva de endpoints |
| Git | Control de versiones |

## 🏗️ Arquitectura del proyecto

El proyecto utiliza una arquitectura en capas que permite separar las responsabilidades de presentación, lógica de negocio y acceso a datos, facilitando el mantenimiento y la escalabilidad de la aplicación.

mermaid
flowchart TD
    A[Aplicación cliente] --> B[PetCare.Api]
    B --> C[PetCare.Services]
    C --> D[PetCare.Data]
    D --> E[(PostgreSQL)]


### PetCare.Api

Capa encargada de recibir las solicitudes HTTP y gestionar las respuestas de la aplicación.

- Controladores REST.
- Autenticación y autorización.
- Configuración de dependencias.
- Documentación mediante Swagger.
- Configuración de la aplicación.

### PetCare.Services

Capa encargada de implementar la lógica de negocio.

- Validaciones.
- Reglas de negocio.
- Modelos de datos.
- Interfaces de servicios.
- Gestión de respuestas.
- Generación de tokens JWT.

### PetCare.Data

Capa encargada de la comunicación con la base de datos.

- Entidades.
- Repositorios.
- Interfaces de acceso a datos.
- Conexión con PostgreSQL.
- Ejecución de consultas SQL mediante Dapper.

### PetCare.Tests

Proyecto destinado a las pruebas automatizadas.

- Pruebas de controladores.
- Pruebas de servicios.
- Pruebas de modelos.
- Pruebas de autenticación.
- Pruebas de manejo de resultados.

## 📁 Estructura del proyecto

text
PetCare.Api/
│
├── PetCare.Api/
│   ├── Controllers/
│   ├── Properties/
│   ├── Program.cs
│   ├── appsettings.json
│   └── PetCare.Api.csproj
│
├── PetCare.Services/
│   ├── Enum/
│   ├── Interfaces/
│   ├── Models/
│   ├── Services/
│   └── PetCare.Services.csproj
│
├── PetCare.Data/
│   ├── Connection/
│   ├── Entities/
│   ├── Interfaces/
│   ├── Repositories/
│   └── PetCare.Data.csproj
│
├── PetCare.Tests/
│   ├── Controllers/
│   ├── Models/
│   ├── Services/
│   └── PetCare.Tests.csproj
│
├── .gitignore
├── global.json
└── PetCare.Api.slnx


## ⚙️ Funcionalidades

### 🔐 Autenticación

- Inicio de sesión.
- Generación de tokens JWT.
- Validación de identidad.
- Autorización mediante roles.
- Validación de expiración de tokens.
- Protección de contraseñas mediante hashing.

### 👤 Usuarios

- Registro de usuarios.
- Consulta del perfil autenticado.
- Actualización de información personal.
- Activación y desactivación de cuentas.
- Eliminación de usuarios.

### 🐶 Mascotas

- Registro de mascotas.
- Consulta de mascotas.
- Actualización de información.
- Activación y desactivación.
- Eliminación de mascotas.

### 📂 Categorías

- Registro de categorías.
- Consulta de categorías.
- Actualización de información.
- Administración del estado de las categorías.

### 🏥 Prestadores

- Registro de prestadores de servicios.
- Consulta de prestadores.
- Consulta del perfil del prestador autenticado.
- Actualización de información.
- Activación y desactivación.

### 🛠️ Servicios

- Registro de servicios.
- Administración de precios.
- Configuración de duración de los servicios.
- Consulta de servicios por prestador.
- Actualización y eliminación.
- Activación y desactivación.

### 📅 Disponibilidad

- Registro de horarios de atención.
- Consulta de disponibilidad por prestador.
- Actualización de horarios.
- Consulta de espacios disponibles según la fecha y el servicio.
- Administración del estado de los horarios.

### 📋 Reservas

- Creación de reservas.
- Consulta de reservas por cliente.
- Consulta de reservas por prestador.
- Confirmación de reservas.
- Cancelación de reservas.
- Rechazo de solicitudes.
- Finalización de reservas.

### ⭐ Calificaciones

- Registro de calificaciones.
- Consulta de calificaciones por prestador.
- Consulta de calificaciones por cliente.
- Consulta de calificaciones por reserva.
- Actualización y eliminación de calificaciones.
- Cálculo del promedio de calificaciones por prestador.

## 🗄️ Base de datos

El sistema utiliza PostgreSQL como motor de base de datos relacional.

Las principales tablas del sistema son las siguientes.

| Tabla | Descripción |
|---|---|
| usuarios | Información de los usuarios registrados |
| mascotas | Información de las mascotas |
| categorias | Clasificación de los servicios |
| prestadores | Información de los prestadores |
| servicios | Servicios ofrecidos por los prestadores |
| disponibilidades | Horarios de atención |
| reservas | Registro y seguimiento de las reservas |
| calificaciones | Valoraciones realizadas por los clientes |

## 💻 Requisitos previos

Antes de ejecutar el proyecto, se deben instalar las siguientes herramientas.

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- [PostgreSQL](https://www.postgresql.org/download/)
- [Git](https://git-scm.com/downloads)

Como entorno de desarrollo se puede utilizar cualquiera de los siguientes.

- JetBrains Rider.
- Visual Studio.
- Visual Studio Code.

## 🔧 Instalación y configuración

### 1. Clonar el repositorio

bash
git clone https://github.com/Jyepes18/PetCare.Api.git


Ingresar al directorio del proyecto.

bash
cd PetCare.Api


### 2. Restaurar las dependencias

bash
dotnet restore PetCare.Api.slnx


### 3. Crear la base de datos

Desde PostgreSQL, ejecutar la siguiente instrucción.

sql
CREATE DATABASE petcare;


Posteriormente, ejecutar el script SQL de creación de tablas, relaciones y restricciones correspondiente al proyecto.

> El script de creación de la estructura de la base de datos está pendiente de inclusión en el repositorio.

### 4. Configurar la conexión a PostgreSQL

Para el entorno de desarrollo se recomienda utilizar User Secrets de .NET.

bash
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Port=5432;Database=petcare;Username=postgres;Password=TU_PASSWORD" --project PetCare.Api


### 5. Configurar la autenticación JWT

Ejecutar los siguientes comandos desde la raíz del repositorio.

bash
dotnet user-secrets set "JwtSettings:Issuer" "PetCare.Api" --project PetCare.Api


bash
dotnet user-secrets set "JwtSettings:Audience" "PetCare.Client" --project PetCare.Api


bash
dotnet user-secrets set "JwtSettings:ExpirationMinutes" "60" --project PetCare.Api


bash
dotnet user-secrets set "JwtSettings:SecretKey" "REEMPLAZAR_CON_UNA_CLAVE_ALEATORIA_SEGURA" --project PetCare.Api


La clave secreta debe tener una longitud mínima de 32 bytes.

> No almacenar contraseñas, cadenas de conexión ni claves privadas dentro del repositorio.

### 6. Compilar el proyecto

bash
dotnet build PetCare.Api.slnx


### 7. Ejecutar la aplicación

bash
dotnet run --project PetCare.Api --launch-profile https


Una vez iniciada la aplicación, estarán disponibles las siguientes direcciones.

| Recurso | URL |
|---|---|
| API HTTPS | https://localhost:7247 |
| API HTTP | http://localhost:5204 |
| Swagger UI | https://localhost:7247/swagger |
| OpenAPI | https://localhost:7247/openapi/v1.json |

Swagger y OpenAPI se encuentran habilitados únicamente en el entorno de desarrollo.

## 📡 Principales endpoints

### Autenticación

| Método | Endpoint | Descripción |
|---|---|---|
| POST | /Auth/login | Iniciar sesión |

### Usuarios

| Método | Endpoint | Descripción |
|---|---|---|
| POST | /User/insert | Registrar usuario |
| GET | /User/me | Consultar perfil |
| PUT | /User/update | Actualizar usuario |
| DELETE | /User/delete | Eliminar usuario |
| PATCH | /User/activate | Activar usuario |
| PATCH | /User/deactivate | Desactivar usuario |

### Mascotas

| Método | Endpoint | Descripción |
|---|---|---|
| POST | /Pet/insert | Registrar mascota |
| GET | /Pet/get | Consultar mascotas |
| GET | /Pet/get/{id} | Consultar mascota por ID |
| PUT | /Pet/update/{id} | Actualizar mascota |
| DELETE | /Pet/delete/{id} | Eliminar mascota |

### Categorías

| Método | Endpoint | Descripción |
|---|---|---|
| POST | /Category/insert | Registrar categoría |
| GET | /Category/get | Consultar categorías |
| GET | /Category/get/{categoryId} | Consultar categoría por ID |
| PUT | /Category/update/{categoryId} | Actualizar categoría |
| DELETE | /Category/delete/{categoryId} | Eliminar categoría |

### Prestadores

| Método | Endpoint | Descripción |
|---|---|---|
| POST | /Provider/insert | Registrar prestador |
| GET | /Provider/get | Consultar prestadores |
| GET | /Provider/get/{providerId} | Consultar prestador por ID |
| GET | /Provider/me | Consultar perfil del prestador |
| PUT | /Provider/update/{providerId} | Actualizar prestador |
| DELETE | /Provider/delete/{providerId} | Eliminar prestador |

### Servicios

| Método | Endpoint | Descripción |
|---|---|---|
| POST | /Service/insert | Registrar servicio |
| GET | /Service/get | Consultar servicios |
| GET | /Service/get/{id} | Consultar servicio por ID |
| GET | /Service/get/provider/{providerId} | Consultar servicios por prestador |
| PUT | /Service/update/{id} | Actualizar servicio |
| DELETE | /Service/delete/{id} | Eliminar servicio |

### Disponibilidad

| Método | Endpoint | Descripción |
|---|---|---|
| POST | /Availability/insert | Registrar disponibilidad |
| GET | /Availability/get | Consultar disponibilidades |
| GET | /Availability/get/provider/{providerId} | Consultar horarios por prestador |
| GET | /Availability/slots/provider/{providerId}/service/{serviceId}?fecha=2026-12-20 | Consultar horarios disponibles |
| PUT | /Availability/update/{id} | Actualizar disponibilidad |
| DELETE | /Availability/delete/{id} | Eliminar disponibilidad |

### Reservas

| Método | Endpoint | Descripción |
|---|---|---|
| POST | /Reservation/insert | Crear reserva |
| GET | /Reservation/get | Consultar reservas |
| GET | /Reservation/get/{id} | Consultar reserva por ID |
| GET | /Reservation/get/client | Consultar reservas del cliente |
| GET | /Reservation/get/provider | Consultar reservas del prestador |
| PATCH | /Reservation/confirm/{id} | Confirmar reserva |
| PATCH | /Reservation/cancel/{id} | Cancelar reserva |
| PATCH | /Reservation/complete/{id} | Finalizar reserva |
| PATCH | /Reservation/reject/{id} | Rechazar reserva |

### Calificaciones

| Método | Endpoint | Descripción |
|---|---|---|
| POST | /Review/insert | Registrar calificación |
| GET | /Review/get | Consultar calificaciones |
| GET | /Review/get/provider/{providerId} | Consultar calificaciones por prestador |
| GET | /Review/get/client | Consultar calificaciones del cliente |
| GET | /Review/get/reservation/{reservationId} | Consultar calificación por reserva |
| GET | /Review/average/provider/{providerId} | Consultar promedio de calificaciones |
| PUT | /Review/update/{id} | Actualizar calificación |
| DELETE | /Review/delete/{id} | Eliminar calificación |

## 🔑 Autenticación JWT

La API utiliza JSON Web Tokens para controlar el acceso a los recursos protegidos.

Para iniciar sesión se debe realizar una solicitud al siguiente endpoint.

http
POST /Auth/login
Content-Type: application/json


### Cuerpo de la solicitud

json
{
  "correo": "usuario@ejemplo.com",
  "contrasena": "MiPassword123*"
}


Cuando las credenciales son correctas, la API devuelve un token de acceso junto con la información del usuario autenticado.

Para consumir los endpoints protegidos se debe incluir el token en el encabezado de la solicitud.

http
Authorization: Bearer {token}


### Autenticación desde Swagger

1. Ejecutar la aplicación.
2. Ingresar a Swagger.
3. Realizar el inicio de sesión mediante /Auth/login.
4. Copiar el token generado.
5. Seleccionar el botón Authorize.
6. Ingresar el token.
7. Ejecutar las solicitudes protegidas.

## 🔄 Flujo principal de una reserva

El siguiente diagrama representa el flujo funcional de una reserva dentro de PetCare.

mermaid
flowchart TD
    A[Inicio de sesión] --> B[Registrar o seleccionar mascota]
    B --> C[Consultar prestadores]
    C --> D[Seleccionar servicio]
    D --> E[Consultar disponibilidad]
    E --> F{¿Hay disponibilidad?}
    F -->|No| E
    F -->|Sí| G[Crear reserva]
    G --> H{Respuesta del prestador}
    H -->|Rechazar| I[Reserva rechazada]
    H -->|Confirmar| J[Reserva confirmada]
    J --> K[Prestación del servicio]
    K --> L[Reserva finalizada]
    L --> M[Registrar calificación]


## 🧪 Pruebas automatizadas

El proyecto incluye una capa de pruebas automatizadas destinada a verificar el comportamiento de los componentes de la aplicación.

Para ejecutar las pruebas se debe utilizar el siguiente comando.

bash
dotnet test PetCare.Api.slnx


Actualmente se incluyen pruebas relacionadas con los siguientes componentes.

- Autenticación.
- Usuarios.
- Mascotas.
- Categorías.
- Prestadores.
- Controladores.
- Servicios.
- Modelos.
- Manejo de resultados.

## 🧩 Patrones y prácticas de desarrollo

Durante el desarrollo del proyecto se aplicaron las siguientes prácticas y patrones de diseño.

- Arquitectura en capas.
- Repository Pattern.
- Service Layer.
- Inyección de dependencias.
- Programación orientada a interfaces.
- Separación de responsabilidades.
- Programación asíncrona mediante async y await.
- Manejo de cancelación mediante CancellationToken.
- Consultas SQL mediante Dapper.
- Registro de eventos mediante ILogger.
- Manejo estandarizado de respuestas.
- Autenticación basada en JWT.

## 🔮 Mejoras futuras

- Implementación de notificaciones por correo electrónico.
- Integración con pasarelas de pago.
- Geolocalización de prestadores.
- Recuperación de contraseñas.
- Implementación de Docker.
- Automatización de migraciones de base de datos.
- Integración y despliegue continuo mediante GitHub Actions.
- Ampliación de la cobertura de pruebas automatizadas.

## 👨‍💻 Autores

*Juan Pablo Yepes Herrera*
*Michel Daniela Dimate Barrera*

- Ingeniería de Software.
- Corporación Universitaria Iberoamericana.
- Bogotá, Colombia.
- GitHub: [@Jyepes18](https://github.com/Jyepes18)

---

Proyecto desarrollado con fines académicos como parte del proceso de formación en Ingeniería de Software.
