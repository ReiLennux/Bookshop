# Bookshop

Ejemplo de microservicios para una librería que implementa el patrón Saga con Redis como bus de eventos y almacén de estado. El sistema separa la gestión de autores y libros en servicios independientes y usa un orquestador para coordinar la creación de un autor y su libro, aplicando compensación si falla el segundo paso.

## Servicios

- `Bookshop.Authors`: API de autores y grados académicos. Usa ASP.NET Core 8, MediatR (CQRS), Entity Framework Core con PostgreSQL, Swagger y un suscriptor de Redis en segundo plano.
- `Bookshop.Books`: API de libros. Usa ASP.NET Core 8, MediatR, Entity Framework Core con SQL Server, Swagger y un suscriptor de Redis en segundo plano.
- `Booksshop.SagaOrchestrator`: orquestador de la saga. Publica eventos en canales de Redis, espera las respuestas de los servicios y guarda el estado de cada saga.

## Flujo de la saga

El orquestador expone `POST /api/Orchestrator/start-saga` con los datos del autor y del libro. El flujo es:

1. Genera un `sagaId`, guarda el estado `Started` en Redis y publica el evento `bookshop.saga.create-author`.
2. `Bookshop.Authors` consume el evento, crea el autor, guarda el estado `AuthorCreated` y responde en `bookshop.saga.author-created.{sagaId}`.
3. El orquestador publica `bookshop.saga.create-book` con el `authorId` recibido.
4. `Bookshop.Books` crea el libro y responde en `bookshop.saga.book-created.{sagaId}`.
5. Si la creación del libro falla o no hay respuesta en el tiempo configurado (10 segundos por defecto), el orquestador publica `bookshop.saga.rollback-author` y marca la saga como `Failed`. `Bookshop.Authors` elimina el autor creado y confirma en `bookshop.saga.author-rollback.{sagaId}`.
6. Si ambos pasos terminan, la saga queda como `Completed`.

El estado se consulta con `GET /api/Orchestrator/saga-status/{id}` y los valores posibles son `Started`, `AuthorCreated`, `Completed` y `Failed`.

## Endpoints

### Authors (`http://localhost:5273`)

- `GET /api/Author`: lista todos los autores.
- `GET /api/Author/{id}`: obtiene un autor por GUID.
- `POST /api/Author`: crea un autor directamente, sin saga.
- `POST /api/Author/create`: inicia la creación de un autor dentro de una saga existente.
- `PUT /api/Author/{id}`: actualiza un autor y sus grados académicos.
- `DELETE /api/Author/{id}`: elimina un autor.
- `DELETE /api/Author/rollback/{id}`: elimina un autor como compensación de la saga.

### Books (`http://localhost:5034`)

- `GET /api/Book`: lista todos los libros.
- `GET /api/Book/{id}`: obtiene un libro por GUID.
- `POST /api/Book`: crea un libro.
- `PUT /api/Book/{id}`: actualiza un libro.
- `DELETE /api/Book/{id}`: elimina un libro.
- `DELETE /api/Book/rollback/{id}`: elimina un libro como compensación.

### Orchestrator (`http://localhost:5119`)

- `POST /api/Orchestrator/start-saga`: ejecuta la saga completa de creación de autor y libro.
- `GET /api/Orchestrator/saga-status/{id}`: devuelve el estado guardado de una saga.

Ejemplo de petición para iniciar una saga:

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

## Requisitos

- .NET 8 SDK.
- PostgreSQL para `Bookshop.Authors`.
- SQL Server para `Bookshop.Books`.
- Redis accesible por ambos servicios y por el orquestador.

## Configuración

Los servicios leen sus conexiones desde `appsettings.json`:

- `Bookshop.Authors`: `ConnectionStrings:PostgreSQL` y `ConnectionStrings:Redis`.
- `Bookshop.Books`: `ConnectionStrings:OrderDbConnection` (SQL Server) y `ConnectionStrings:Redis`.
- `Booksshop.SagaOrchestrator`: sección `Redis` con `Host` y `Port`.

Los valores incluidos en el repositorio son de ejemplo. Sustitúyelos por cadenas de conexión locales o por variables de entorno/User Secrets antes de ejecutar.

Las migraciones de Entity Framework Core están versionadas en `Infrastructure/Persistence/Migrations` de Authors y Books. Aplica las migraciones con `dotnet ef database update` o deja que la base de datos se cree según tu flujo de trabajo.

## Ejecución local

Restaura la solución:

```bash
dotnet restore Bookshop.sln
```

Ejecuta cada servicio en una terminal distinta, con PostgreSQL, SQL Server y Redis activos:

```bash
dotnet run --project Bookshop.Authors
dotnet run --project Bookshop.Books
dotnet run --project Booksshop.SagaOrchestrator
```

Los perfiles de desarrollo abren Swagger en `/swagger` y usan los puertos `5273`, `5034` y `5119`. Los archivos `Authors.http`, `Bookshop.Presentation.http` y `Booksshop.SagaOrchestrator.http` sirven como punto de partida para probar peticiones.

## Estructura

Cada servicio sigue una separación por capas:

```text
<Servicio>/
├── Application/
│   ├── Commands/ o Queries/
│   ├── Handlers/
│   └── Services/
├── Domain/
│   ├── Entities/
│   └── Interfaces/
├── Infrastructure/
│   └── Persistence/
└── Presentation/
    ├── Controllers/
    └── Dtos/
```

- `Domain` contiene entidades y contratos de repositorio.
- `Application` define comandos, consultas, handlers de MediatR y servicios de saga/Redis.
- `Infrastructure` implementa los repositorios y el `DbContext` de EF Core.
- `Presentation` expone los controladores HTTP y DTOs.

## Alcance y limitaciones

- No hay proyectos de pruebas automatizadas en el repositorio.
- La comunicación entre servicios usa Redis Pub/Sub, que no garantiza entrega duradera de mensajes.
- El nombre de la carpeta `Booksshop.SagaOrchestrator` y del proyecto `Bookshop.SagaOrchestrator` no coincide; usa los nombres exactos al ejecutar comandos.
- El repositorio no declara licencia.
