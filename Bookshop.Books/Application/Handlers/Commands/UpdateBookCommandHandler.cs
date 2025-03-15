using Books.Application.Commands;
using Books.Domain.Entities;
using Books.Domain.Interfaces;
using MediatR;

namespace Books.Application.Handlers.Commands
{
    public class UpdateBookCommandHandler : IRequestHandler<UpdateBookCommand, Book>
    {
        private readonly IBookRepository _bookRepository;

        public UpdateBookCommandHandler(IBookRepository bookRepository)
        {
            _bookRepository = bookRepository;
        }
        public async Task<Book> Handle(UpdateBookCommand request, CancellationToken cancellationToken)
        {
            var book = new Book
            {
                BookId = request.BookId,
                Title = request.Title,
                PublishDate = request.PublishDate,
                AuthorId = request.AuthorId,
            };
            var result = await _bookRepository.UpdateBook(book);
            return result;

        }
    }
}
