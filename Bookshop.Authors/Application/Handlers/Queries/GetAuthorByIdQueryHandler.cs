using Authors.Application.Queries;
using Authors.Domain.Interfaces;
using Authors.Presentation.Dtos;
using MediatR;

namespace Authors.Application.Handlers.Queries
{
    public class GetAuthorByIdQueryHandler : IRequestHandler<GetAuthorByIdQuery, AuthorResponseDto>
    {
        private readonly IAuthorRepository _authorRepository;
        public GetAuthorByIdQueryHandler(IAuthorRepository authorRepository)
        {
            _authorRepository = authorRepository;
        }

        public async Task<AuthorResponseDto> Handle(GetAuthorByIdQuery request, CancellationToken cancellationToken)
        {
            var author = await _authorRepository.GetAuthorById(request.AuthorId);

            if (author == null)
            {
                throw new InvalidOperationException("Book not found");
            }

            return new AuthorResponseDto
            {
                AuthorId = author.AuthorId,
                Name = author.Name,
                LastName = author.LastName,
                BirthDay = author.BirthDay,
                AcademicGrades = author.AcademicGrades.Select(g => new AcademicGradeResponseDto
                {
                    AcademicGradeGuid = g.AcademicGradeGuid,
                    AcademicCenter = g.AcademicCenter,
                    Title = g.Title,
                    GradeDate = g.GradeDate,
                    AuthorId = g.AuthorId
                    

                }).ToList(),
            };
        }
    }
}
