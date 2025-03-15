using Books.Application.Commands;
using Books.Application.Queries;
using Books.Presentation.Dtos;
using Bookshop.Books.Application.Services;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Books.Presentation.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BookController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly SagaService _sagaService;
        public BookController(IMediator mediator, SagaService sagaService)
        {
            _mediator = mediator;
            _sagaService = sagaService;
        }

        // Endpoint para crear un libro
        [HttpPost]
        public async Task<IActionResult> CreateBook([FromBody] CreateBookDto createBookDto)
        {
            var bookId = await _mediator.Send(new CreateBookCommand(
                createBookDto.Title,
                createBookDto.PublishDate,
                createBookDto.AuthorBook
            ));

            return CreatedAtAction(nameof(GetById), new { id = bookId }, new { id = bookId });
        }


        // Endpoint para obtener todos los libros
        [HttpGet]
        public async Task<IActionResult> GetAllBooks()
        {
            var query = new GetAllBooksQuery();
            var books = await _mediator.Send(query);
            return Ok(books);
        }

        // Endpoint para actualizar un libro
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateBook(Guid id, [FromBody] BookUptadeDto bookUpdateDto)
        {
            if (id != bookUpdateDto.BookId)
                return BadRequest("El ID en la URL no coincide con el ID en el cuerpo.");

            var command = new UpdateBookCommand(
                bookUpdateDto.BookId,
                bookUpdateDto.Title,
                bookUpdateDto.PublishDate,
                bookUpdateDto.AuthorId
            );

            var success = await _mediator.Send(command);

            if (success != null)
            {
                return Ok(success);
            }
            return NotFound("Libro no encontrado o no se pudo actualizar.");
        }


        ////Endpoint para eliminar un libro
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteBook(Guid id)
        {
            var success = await _mediator.Send(new DeleteBookCommand(id));

            if (!success)
                return NotFound($"No se encontró el libro con ID {id}.");

            return NoContent();
        }

        [HttpDelete("rollback/{id}")]
        public async Task<IActionResult> RollbackBook(Guid id)
        {
            var success = await _mediator.Send(new DeleteBookCommand(id));

            if (!success)
                return NotFound($"No se pudo eliminar el libro con ID {id}.");

            return NoContent();
        }



        ////Endpoint para obtener libro por id
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var book = await _mediator.Send(new GetBookByIdQuery(id));

            if (book == null)
                return NotFound($"No se encontró el libro con ID {id}.");

            return Ok(book);
        }


    }
}

