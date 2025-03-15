using Books.Presentation.Dtos;
using MediatR;

namespace Books.Application.Queries
{
    public class GetAllBooksQuery : IRequest<List<BookResponseDto>> { }

}
