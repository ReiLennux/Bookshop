# 📚 Bookshop — Microservicios con patrón Saga en .NET 8 y Redis

<div align="center">

[![.NET 8](https://img.shields.io/badge/.NET-8.0-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)](https://dotnet.microsoft.com)
[![ASP.NET Core](https://img.shields.io/badge/ASP.NET_Core-Web_API-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)](https://learn.microsoft.com/aspnet/core)
[![PostgreSQL](https://img.shields.io/badge/PostgreSQL-Authors-4169E1?style=for-the-badge&logo=postgresql&logoColor=white)](https://www.postgresql.org)
[![SQL Server](https://img.shields.io/badge/SQL_Server-Books-CC2927?style=for-the-badge&logo=microsoftsqlserver&logoColor=white)](https://www.microsoft.com/sql-server)
[![Redis](https://img.shields.io/badge/Redis-Saga_Bus-DC382D?style=for-the-badge&logo=redis&logoColor=white)](https://redis.io)
[![MediatR](https://img.shields.io/badge/MediatR-CQRS-6E56CF?style=for-the-badge)](https://github.com/jbogard/MediatR)

**Ejemplo de librería basada en microservicios que coordina la creación de autores y libros con una saga orquestada sobre Redis Pub/Sub.**

</div>

---

## 📖 Descripción

Bookshop separa la gestión de autores y libros en dos API independientes, cada una con su propia base de datos, y añade un orquestador que ejecuta la saga de creación de autor + libro. Si el libro no puede crearse o el servicio de libros no responde a tiempo, el orquestador publica un evento de compensación y el servicio de autores elimina el autor recién creado.

El estado de cada saga se guarda en Redis y se consulta por HTTP. La comunicación entre servicios usa canales de Redis con eventos JSON.

---

## ✨ Características destacadas

- **Saga orquestada**: crea autor, crea libro y revierte el autor si el segundo paso falla o expira.
- **CQRS con MediatR**: comandos, consultas y handlers separados por servicio.
- **Persistencia independiente**: PostgreSQL para autores y grados académicos; SQL Server para libros.
- **Eventos sobre Redis Pub/Sub**: canales dedicados para crear autor, crear libro y hacer rollback.
- **Estado de saga consultable**: `Started`, `AuthorCreated`, `BookCreated`, `Completed` y `Failed`.
- **Suscriptores en segundo plano**: `BackgroundService` en Authors y Books consume eventos y publica respuestas.
- **Swagger** habilitado en desarrollo para las tres API.
- **Migraciones de EF Core** incluidas en ambos servicios.

---

## 🏗️ Arquitectura

```mermaid
flowchart LR
    Client["Cliente HTTP"] --> Orchestrator["Booksshop.SagaOrchestrator<br/>:5119"]
    Orchestrator -->|"bookshop.saga.create-author"| Authors["Bookshop.Authors<br/>:5273"]
    Orchestrator -->|"bookshop.saga.create-book"| Books["Bookshop.Books<br/>:5034"]
    Authors -->|"bookshop.saga.author-created.{sagaId}"| Orchestrator
    Books -->|"bookshop.saga.book-created.{sagaId}"| Orchestrator
    Orchestrator -->|"bookshop.saga.rollback-author"| Authors
    Authors --> PG[("PostgreSQL<br/>BookShop")]
    Books --> SQL[("SQL Server<br/>Bookshop")]
    Orchestrator --> Redis[("Redis<br/>:6379")]
    Authors --> Redis
    Books --> Redis
```

### Servicios

| Servicio | Carpeta | Puerto | Persistencia | Responsabilidad |
| --- | --- | --- | --- | --- |
| Authors | `Bookshop.Authors` | `5273` | PostgreSQL | CRUD de autores, grados académicos, creación por saga y rollback |
| Books | `Bookshop.Books` | `5034` | SQL Server | CRUD de libros y creación por saga |
| Saga Orchestrator | `Booksshop.SagaOrchestrator` | `5119` | Redis (estado) | Publica eventos, espera respuestas, compensa y guarda estado |

> [!NOTE]
> La carpeta se llama `Booksshop.SagaOrchestrator` (doble `s`) y el proyecto `Bookshop.SagaOrchestrator.csproj`. Usa la ruta exacta al ejecutar comandos.

---

## 🔄 Flujo de la saga

1. El cliente llama a `POST /api/Orchestrator/start-saga` con los datos del autor y del libro.
2. El orquestador genera un `sagaId`, guarda el estado `Started` en Redis y publica `bookshop.saga.create-author`.
3. `Bookshop.Authors` consume el evento, comprueba que la saga esté en `Started`, crea el autor y sus grados académicos, guarda `AuthorCreated` y publica `bookshop.saga.author-created.{sagaId}`.
4. El orquestador extrae el `authorId` y publica `bookshop.saga.create-book`.
5. `Bookshop.Books` consume el evento, comprueba que el estado sea `AuthorCreated`, crea el libro, guarda `BookCreated` y publica `bookshop.saga.book-created.{sagaId}`.
6. Si el orquestador recibe la respuesta del libro, guarda `Completed` y devuelve `200 OK` con el `sagaId`.
7. Si no llega la respuesta del libro en 10 segundos, publica `bookshop.saga.rollback-author`, guarda `Failed` y devuelve `400 Bad Request`. `Bookshop.Authors` elimina el autor y publica `bookshop.saga.author-rollback.{sagaId}`.
8. Si no llega la respuesta del autor en 10 segundos, el orquestador guarda `Failed` y devuelve `400 Bad Request`.

Los canales usados son:

| Canal | Emisor | Consumidor | Propósito |
| --- | --- | --- | --- |
| `bookshop.saga.create-author` | Orquestador | Authors | Crear autor de la saga |
| `bookshop.saga.author-created.{sagaId}` | Authors | Orquestador | Devolver `authorId` |
| `bookshop.saga.create-book` | Orquestador | Books | Crear libro asociado al autor |
| `bookshop.saga.book-created.{sagaId}` | Books | Orquestador | Confirmar creación del libro |
| `bookshop.saga.rollback-author` | Orquestador | Authors | Compensar autor creado |
| `bookshop.saga.author-rollback.{sagaId}` | Authors | — | Confirmar rollback |

---

## 🔌 Endpoints

### Authors — `http://localhost:5273`

| Método | Ruta | Descripción |
| --- | --- | --- |
| `GET` | `/api/Author` | Lista todos los autores |
| `GET` | `/api/Author/{id}` | Obtiene un autor por GUID |
| `POST` | `/api/Author` | Crea un autor directamente, fuera de saga |
| `POST` | `/api/Author/create` | Crea un autor asociado a una saga existente |
| `PUT` | `/api/Author/{id}` | Actualiza un autor y sus grados académicos |
| `DELETE` | `/api/Author/{id}` | Elimina un autor |
| `DELETE` | `/api/Author/rollback/{id}` | Elimina un autor como compensación |

### Books — `http://localhost:5034`

| Método | Ruta | Descripción |
| --- | --- | --- |
| `GET` | `/api/Book` | Lista todos los libros |
| `GET` | `/api/Book/{id}` | Obtiene un libro por GUID |
| `POST` | `/api/Book` | Crea un libro |
| `PUT` | `/api/Book/{id}` | Actualiza un libro |
| `DELETE` | `/api/Book/{id}` | Elimina un libro |
| `DELETE` | `/api/Book/rollback/{id}` | Elimina un libro como compensación |

### Orchestrator — `http://localhost:5119`

| Método | Ruta | Descripción |
| --- | --- | --- |
| `POST` | `/api/Orchestrator/start-saga` | Ejecuta la saga de creación de autor y libro |
| `GET` | `/api/Orchestrator/saga-status/{id}` | Consulta el estado guardado de una saga |

Ejemplo de petición:

```json
{
  "author": {
    "name": "Gabriel",
    "lastName": "García Márquez",
    "birthDay": "1927-03-06T00:00:00",
    "academicGrades": [
      {
        "title": "Derecho",
        "academicCenter": "Universidad Nacional de Colombia",
        "gradeDate": "1947-01-01T00:00:00"
      }
    ]
  },
  "book": {
    "title": "Cien años de soledad",
    "publishDate": "1967-05-30T00:00:00"
  }
}
```

Respuesta correcta:

```json
{
  "sagaId": "0f8fad5b-d9cb-469f-a165-70867728950e",
  "message": "Saga completada con éxito"
}
```

---

## 🛠️ Tecnologías principales

- .NET 8 y ASP.NET Core Web API.
- MediatR 12.4 (CQRS).
- Entity Framework Core 8 con Npgsql (PostgreSQL) y SQL Server.
- StackExchange.Redis 2.8.
- Swashbuckle / Swagger.
- Redis como bus Pub/Sub y almacén de estado de la saga.

---

## ⚙️ Configuración y ejecución local

### 1. Requisitos previos

- .NET 8 SDK.
- PostgreSQL con una base `BookShop`.
- SQL Server con una base `Bookshop`.
- Redis accesible en `localhost:6379`.

### 2. Configurar conexiones

Revisa y ajusta `appsettings.json` en cada proyecto; no uses los valores de ejemplo en producción:

| Proyecto | Clave | Uso |
| --- | --- | --- |
| `Bookshop.Authors` | `ConnectionStrings:PostgreSQL` | Conexión a PostgreSQL |
| `Bookshop.Authors` | `ConnectionStrings:Redis` | Conexión a Redis |
| `Bookshop.Books` | `ConnectionStrings:OrderDbConnection` | Conexión a SQL Server |
| `Bookshop.Books` | `ConnectionStrings:Redis` | Conexión a Redis |
| `Booksshop.SagaOrchestrator` | `Redis:Host` y `Redis:Port` | Conexión a Redis |

Para desarrollo, mueve las credenciales a `dotnet user-secrets`, variables de entorno o tu gestor de secretos.

### 3. Aplicar migraciones

```bash
dotnet ef database update --project Bookshop.Authors
dotnet ef database update --project Bookshop.Books
```

### 4. Restaurar y ejecutar

```bash
dotnet restore Bookshop.sln
```

En tres terminales distintas, con PostgreSQL, SQL Server y Redis activos:

```bash
dotnet run --project Bookshop.Authors
dotnet run --project Bookshop.Books
dotnet run --project Booksshop.SagaOrchestrator
```

Los perfiles de desarrollo exponen Swagger en `/swagger` y usan los puertos `5273`, `5034` y `5119`. Los archivos `.http` de cada proyecto son plantillas para probar peticiones; el contenido inicial apunta a `/weatherforecast`, sustitúyelo por los endpoints reales.

### 5. Probar la saga

```bash
curl -X POST http://localhost:5119/api/Orchestrator/start-saga \
  -H "Content-Type: application/json" \
  -d '{
    "author": {
      "name": "Gabriel",
      "lastName": "García Márquez",
      "birthDay": "1927-03-06T00:00:00",
      "academicGrades": []
    },
    "book": {
      "title": "Cien años de soledad",
      "publishDate": "1967-05-30T00:00:00"
    }
  }'
```

---

## 📂 Estructura del proyecto

```text
Bookshop/
├── Bookshop.sln
├── Bookshop.Authors/
│   ├── Application/
│   │   ├── Commands/            # Comandos de autor, incluida la variante para saga
│   │   ├── Handlers/            # Handlers de comandos y consultas
│   │   ├── Queries/
│   │   └── Services/            # RedisSubscriberService y SagaService
│   ├── Domain/
│   │   ├── Entities/            # Author, AcademicGrade
│   │   └── Interfaces/          # IAuthorRepository
│   ├── Infrastructure/Persistence/
│   │   ├── AppDbContext.cs
│   │   ├── AuthorRepository.cs
│   │   └── Migrations/
│   └── Presentation/
│       ├── Controllers/         # AuthorController
│       └── Dtos/
├── Bookshop.Books/
│   ├── Application/
│   ├── Domain/
│   ├── Infrastructure/Persistence/
│   └── Presentation/
└── Booksshop.SagaOrchestrator/
    ├── Application/Services/    # RedisService
    └── Presentation/Controllers/ # OrchestratorController
```

Cada servicio separa dominio, aplicación, infraestructura y presentación.

---

## 🚀 Despliegue

El repositorio no incluye workflows de CI/CD ni Dockerfiles. Para desplegar, publica cada proyecto con `dotnet publish` y configura las conexiones de PostgreSQL, SQL Server y Redis como variables de entorno o secretos del entorno destino.

---

## 📌 Alcance y limitaciones

- No hay proyectos de pruebas automatizadas.
- Redis Pub/Sub no garantiza entrega duradera de mensajes; si un suscriptor está caído, el evento se pierde.
- El timeout de espera de respuestas es de 10 segundos.
- El rollback del autor se publica, pero el orquestador no espera la confirmación en `bookshop.saga.author-rollback.{sagaId}`.
- El controlador de libros expone un endpoint de rollback, pero no hay suscriptor que lo invoque desde la saga.
- Los archivos `.http` incluidos son plantillas con `/weatherforecast`.
- El repositorio no declara licencia.
