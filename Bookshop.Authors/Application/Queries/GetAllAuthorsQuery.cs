using Authors.Presentation.Dtos;
using MediatR;

namespace Authors.Application.Queries
{
    public class GetAllAuthorsQuery : IRequest<List<AuthorResponseDto>> { }

}
