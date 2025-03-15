using Bookshop.SagaOrchestrator.Application.Services;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using System.Text.Json.Nodes;
using Microsoft.Extensions.Logging;

namespace Bookshop.SagaOrchestrator.Presentation.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrchestratorController : ControllerBase
    {
        private readonly RedisService _redisService;
        private readonly ILogger<OrchestratorController> _logger;

        public OrchestratorController(RedisService redisService, ILogger<OrchestratorController> logger)
        {
            _redisService = redisService;
            _logger = logger;
        }

        [HttpPost("start-saga")]
        public async Task<IActionResult> StartSaga([FromBody] SagaRequest request)
        {
            var sagaId = Guid.NewGuid().ToString();
            _logger.LogInformation("Iniciando saga: {SagaId}", sagaId);
            await _redisService.SetStateAsync(sagaId, "Started");

            try
            {
                // Paso 1: Crear autor
                var authorData = new 
                { 
                    SagaId = sagaId, 
                    Name = request.Author.Name, 
                    LastName = request.Author.LastName, 
                    BirthDay = request.Author.BirthDay, 
                    AcademicGrades = request.Author.AcademicGrades 
                };

                _logger.LogInformation("Enviando evento para crear autor: {Data}", JsonSerializer.Serialize(authorData));
                await _redisService.PublishEventAsync("bookshop.saga.create-author", authorData);

                // Esperar respuesta del microservicio de autores
                var authorResponse = await _redisService.WaitForEventAsync($"bookshop.saga.author-created.{sagaId}");

                if (authorResponse == null)
                {
                    _logger.LogWarning("No se recibió respuesta para la creación de autor en la saga: {SagaId}", sagaId);
                    await _redisService.SetStateAsync(sagaId, "Failed");
                    return BadRequest(new { Message = "Error al crear autor." });
                }

                var authorJson = JsonNode.Parse(authorResponse.ToString());
                var authorId = Guid.Parse(authorJson?["authorId"]?.ToString());
                _logger.LogInformation("Respuesta recibida para autor: {AuthorId}", authorId);

                // Paso 2: Crear libro
                var bookData = new 
                { 
                    SagaId = sagaId, 
                    Title = request.Book.Title, 
                    PublishDate = request.Book.PublishDate, 
                    AuthorId = authorId 
                };

                _logger.LogInformation("Enviando evento para crear libro: {Data}", JsonSerializer.Serialize(bookData));
                await _redisService.PublishEventAsync("bookshop.saga.create-book", bookData);

                var bookResponse = await _redisService.WaitForEventAsync($"bookshop.saga.book-created.{sagaId}");
                if (bookResponse == null)
                {
                    _logger.LogWarning("No se recibió respuesta para la creación de libro en la saga: {SagaId}", sagaId);

                    await _redisService.PublishEventAsync("bookshop.saga.rollback-author", new { SagaId = sagaId, AuthorId = authorId });

                    await _redisService.SetStateAsync(sagaId, "Failed");

                    return BadRequest(new { Message = "Error al crear libro. Se ha revertido la creación del autor." });
                }

                await _redisService.SetStateAsync(sagaId, "Completed");
                _logger.LogInformation("Saga completada: {SagaId}", sagaId);
                return Ok(new { SagaId = sagaId, Message = "Saga completada con éxito" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error en la saga: {SagaId}", sagaId);
                await _redisService.SetStateAsync(sagaId, "Failed");
                return StatusCode(500, new { Message = "Error en la saga", Details = ex.Message });
            }
        }

        [HttpGet("saga-status/{id}")]
        public async Task<IActionResult> GetSagaStatus(string id)
        {
            try
            {
                var status = await _redisService.GetStateAsync(id);
                if (status is null)
                {
                    _logger.LogWarning("Estado de saga no encontrado: {SagaId}", id);
                    return NotFound(new { Message = "Saga no encontrada", SagaId = id });
                }
                _logger.LogInformation("Estado de saga {SagaId}: {Status}", id, status);
                return Ok(new { SagaId = id, Status = status });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener estado de la saga: {SagaId}", id);
                return StatusCode(500, new { Message = "Error al obtener el estado de la saga", Details = ex.Message });
            }
        }
    }

public class SagaRequest
    {
        public AuthorDto Author { get; set; }
        public BookDto Book { get; set; }
    }

    public class AuthorDto
    {
        public string Name { get; set; }
        public string LastName { get; set; }
        public DateTime BirthDay { get; set; }
        public List<AcademicGradeDto> AcademicGrades { get; set; }
    }

    public class AcademicGradeDto
    {
        public string Title { get; set; }
        public string AcademicCenter { get; set; }
        public DateTime GradeDate { get; set; }
    }

    public class BookDto
    {
        public string Title { get; set; }
        public DateTime PublishDate { get; set; }
    }
}
