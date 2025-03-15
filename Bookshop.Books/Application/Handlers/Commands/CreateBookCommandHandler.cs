using Azure;
using Books.Application.Commands;
using Books.Domain.Entities;
using Books.Domain.Interfaces;
using Books.Infrastructure.Persistence;
using MediatR;

namespace Books.Application.Handlers.Commands
{
    public class CreateBookCommandHandler : IRequestHandler<CreateBookCommand, Book>
    {
        private readonly IBookRepository _bookRepository;

        public CreateBookCommandHandler(IBookRepository bookRepository) 
        {
            _bookRepository = bookRepository;
        }
        public async Task<Book> Handle(CreateBookCommand request, CancellationToken cancellationToken)
        {
            var book = new Book
            {
                BookId = Guid.NewGuid(),
                Title = request.Title,
                AuthorId = request.AuthorId,
                PublishDate = request.PublishDate,
            };

            var result = await _bookRepository.AddBook(book);

            if (result != null)
            {
                return result;
            }

            throw new InvalidOperationException("No se pudo agregar el libro.");
        }
    }
}
