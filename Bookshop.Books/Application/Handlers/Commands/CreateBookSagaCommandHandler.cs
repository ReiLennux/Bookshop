using Books.Application.Commands;
using Books.Domain.Entities;
using Books.Domain.Interfaces;
using Bookshop.Books.Application.Commands;
using Bookshop.Books.Application.Services;
using MediatR;
using System.Text.Json;

namespace Bookshop.Books.Application.Handlers.Commands
{
    public class CreateBookSagaCommandHandler : IRequestHandler<CreateBookSagaCommand, Book>
    {
        private readonly IBookRepository _bookRepository;
        private readonly SagaService _sagaService;

        public CreateBookSagaCommandHandler(IBookRepository bookRepository, SagaService sagaService)
        {
            _bookRepository = bookRepository;
            _sagaService = sagaService;
        }

        public async Task<Book> Handle(CreateBookSagaCommand request, CancellationToken cancellationToken)
        {
            var sagaState = await _sagaService.GetSagaStateAsync(request.SagaId);
            if (sagaState != "AuthorCreated")
            {
                throw new InvalidOperationException("El autor no ha sido creado.");
            }

            var book = new Book
            {
                BookId = Guid.NewGuid(),
                Title = request.Title,
                AuthorId = request.AuthorId,
                PublishDate = request.PublishDate
            };

            var result = await _bookRepository.AddBook(book);

            if (result != null)
            {
                await _sagaService.SetSagaStateAsync(request.SagaId, "BookCreated");
                await _sagaService.PublishEventAsync($"bookshop.saga.book-created.{request.SagaId}", JsonSerializer.Serialize(new { bookId = book.BookId }));
                return book;
            }

            await _sagaService.SetSagaStateAsync(request.SagaId, "Failed");
            throw new Exception("Error al crear el libro.");
        }
    }
}
