using Books.Application.Queries;
using Books.Domain.Interfaces;
using Books.Presentation.Dtos;
using MediatR;

namespace Books.Application.Handlers.Queries
{
    public class GetBookByIdQueryHandler : IRequestHandler<GetBookByIdQuery, BookResponseDto>
    {
        private readonly IBookRepository _bookRepository;

        public GetBookByIdQueryHandler(IBookRepository bookRepository)
        { 
            _bookRepository = bookRepository;
        }
        public async Task<BookResponseDto> Handle(GetBookByIdQuery request, CancellationToken cancellationToken)
        {
            var book = await _bookRepository.GetBookById(request.Id);

            if (book == null)
            {
                throw new InvalidOperationException("Book not found");
            }

            return new BookResponseDto
            {
                Id = book.BookId,
                Title = book.Title,
                AuthorBook = book.AuthorId,
                PublishDate = book.PublishDate
            };
        }
    }
}
