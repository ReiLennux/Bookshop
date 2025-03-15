using Authors.Application.Queries;
using Authors.Domain.Entities;
using Authors.Domain.Interfaces;
using Authors.Presentation.Dtos;
using MediatR;

namespace Authors.Application.Handlers.Queries
{
    public class GetAllAuthorsQueryHandler : IRequestHandler<GetAllAuthorsQuery, List<AuthorResponseDto>>
    {
        private readonly IAuthorRepository _authorRepository;
        public GetAllAuthorsQueryHandler(IAuthorRepository authorRepository)
        {
            _authorRepository = authorRepository;
        }

        public async Task<List<AuthorResponseDto>> Handle(GetAllAuthorsQuery request, CancellationToken cancellationToken)
        {
            var authors = await _authorRepository.GetAllAuthors();

            if (authors == null || !authors.Any())
            {
                return new List<AuthorResponseDto>();
            }
            var bookDtos = authors.Select(author => new AuthorResponseDto
            {
                AuthorId = author.AuthorId,
                Name = author.Name,
                LastName = author.LastName,
                BirthDay = author.BirthDay,
                AcademicGrades = author.AcademicGrades?.Select(g => new AcademicGradeResponseDto
                {
                    AcademicGradeGuid = g.AcademicGradeGuid,
                    Title = g.Title,
                    AcademicCenter = g.AcademicCenter,
                    GradeDate = g.GradeDate,
                    AuthorId = g.AuthorId
                }).ToList() ?? new List<AcademicGradeResponseDto>()
            }).ToList();

            return bookDtos;
        }
    }
}
