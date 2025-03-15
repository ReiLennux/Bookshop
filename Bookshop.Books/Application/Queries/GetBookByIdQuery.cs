using Books.Presentation.Dtos;
using MediatR;

namespace Books.Application.Queries
{
    public class GetBookByIdQuery : IRequest<BookResponseDto>
    {
        public Guid Id { get; set; }

        public GetBookByIdQuery(Guid id)
        {
            Id = id;
        }
    }

}
