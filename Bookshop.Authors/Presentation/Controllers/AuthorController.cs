using Authors.Application.Commands;
using Authors.Application.Queries;
using Authors.Domain.Entities;
using Authors.Presentation.Dtos;
using Bookshop.Authors.Application.Commands;
using Bookshop.Authors.Application.Services;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Authors.Presentation.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthorController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly SagaService _sagaService;

        public AuthorController(IMediator mediator, SagaService sagaService)
        {
            _mediator = mediator;
            _sagaService = sagaService;
        }

        [HttpPost("create")]
        public async Task<IActionResult> CreateBook([FromBody] CreateAuthorSagaCommand createAuthorCommand)
        {
            var command = new CreateAuthorSagaCommand(
                createAuthorCommand.Name,
                createAuthorCommand.LastName,
                createAuthorCommand.BirthDay,
                createAuthorCommand.AcademicGrades,
                createAuthorCommand.SagaId
                
                );
            var authorId = await _mediator.Send(command);
            return Ok(new { AuthorId = authorId, Message = "Saga de creación de autor iniciada correctamente." });
        }


        // Endpoint para crear un libro
        [HttpPost]
        public async Task<IActionResult> CreateBook([FromBody] CreateAuthorCommand createAuthorCommand)
        {
            var command = new CreateAuthorCommand(
                createAuthorCommand.Name,
                createAuthorCommand.LastName,
                createAuthorCommand.BirthDay,
                createAuthorCommand.AcademicGrades
                );
            var authorId = await _mediator.Send(command);
            return Ok(authorId);
        }

        ////Endpint para obtener todos los libros

        [HttpGet]
        public async Task<IActionResult> GetAllAuthors()
        {
            var query = new GetAllAuthorsQuery();
            var books = await _mediator.Send(query);
            return Ok(books);
        }

        ////Endpoint para obtener libro por id
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var book = await _mediator.Send(new GetAuthorByIdQuery(id));

            if (book == null)
                return NotFound($"No se encontró el libro con ID {id}.");

            return Ok(book);
        }

        ////Endpoint para eliminar un libro

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAuthor(Guid id)
        {
            var success = await _mediator.Send(new DeleteAuthorCommand(id));

            if (!success)
                return NotFound($"No se encontró el libro con ID {id}.");

            return NoContent();
        }

        [HttpDelete("rollback/{id}")]
        public async Task<IActionResult> RollbackAuthor(Guid id)
        {
            var success = await _mediator.Send(new DeleteAuthorCommand(id));

            if (!success)
                return NotFound($"No se pudo eliminar el autor con ID {id}.");

            return NoContent();
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateAuthor(Guid id, [FromBody] AuthorUpdateDto authorUpdateDto)
        {
            if (id != authorUpdateDto.AuthorId)
                return BadRequest("El ID en la URL no coincide con el ID en el cuerpo.");

            var command = new UpdateAuthorCommand(
                authorUpdateDto.AuthorId,
                authorUpdateDto.Name,
                authorUpdateDto.LastName,
                authorUpdateDto.BirthDay,
                authorUpdateDto.AcademicGrades.Select(g => new AcademicGradeUpdateDto
                {
                    AcademicGradeGuid = g.AcademicGradeGuid,
                    Title = g.Title,
                    AcademicCenter = g.AcademicCenter,
                    GradeDate = g.GradeDate,


                }).ToList()
            );

            var author = await _mediator.Send(command);

            if (author != null)
                return NotFound("Libro no encontrado o no se pudo actualizar.");

            return NoContent();
        }

    }
}
