using Books.Application.Queries;
using Books.Domain.Interfaces;
using Books.Presentation.Dtos;
using MediatR;

namespace Books.Application.Handlers.Queries
{
    public class GetAllBooksQueryHandler : IRequestHandler<GetAllBooksQuery, List<BookResponseDto>>
    {
        private readonly IBookRepository _bookRepository;

        public GetAllBooksQueryHandler(IBookRepository bookRepository)
        {
            _bookRepository = bookRepository;
        }

        public async Task<List<BookResponseDto>> Handle(GetAllBooksQuery request, CancellationToken cancellationToken)
        {
            var books = await _bookRepository.GetAllBooks();

            if (books == null || !books.Any())
            {
                return new List<BookResponseDto>();
            }
            var bookDtos = books.Select(book => new BookResponseDto
            {
                Id = book.BookId,
                Title = book.Title,
                AuthorBook = book.AuthorId,
                PublishDate = book.PublishDate
            }).ToList();

            return bookDtos;
        }
    }
}
