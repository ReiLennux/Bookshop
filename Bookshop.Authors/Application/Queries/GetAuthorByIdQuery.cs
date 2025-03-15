using Authors.Presentation.Dtos;
using MediatR;

namespace Authors.Application.Queries
{
    public class GetAuthorByIdQuery : IRequest<AuthorResponseDto>
    {
        public Guid AuthorId { get; set; }

        public GetAuthorByIdQuery(Guid authorId)
        {
            AuthorId = authorId;
        }
    }
}
