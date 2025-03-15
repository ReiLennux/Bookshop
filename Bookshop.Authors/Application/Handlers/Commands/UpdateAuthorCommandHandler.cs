using Authors.Application.Commands;
using Authors.Domain.Entities;
using Authors.Domain.Interfaces;
using MediatR;

namespace Authors.Application.Handlers.Commands
{
    public class UpdateAuthorCommandHandler : IRequestHandler<UpdateAuthorCommand, Author>
    {
        private readonly IAuthorRepository _authorRepository;
        public UpdateAuthorCommandHandler(IAuthorRepository authorRepository)
        {
            _authorRepository = authorRepository;
        }

        public async Task<Author> Handle(UpdateAuthorCommand request, CancellationToken cancellationToken)
        {
            var author = new Author
            {
                AuthorId = request.AuthorId,
                Name = request.Name,
                LastName = request.LastName,
                BirthDay = request.BirthDay,
                AcademicGrades = new List<AcademicGrade>()
            };

            author.AcademicGrades = request.AcademicGrades.Select(g => new AcademicGrade
            {
                AuthorId = request.AuthorId,
                Title = g.Title,
                GradeDate = g.GradeDate,
                AcademicCenter = g.AcademicCenter,
                AcademicGradeGuid = g.AcademicGradeGuid,
                AutorLibro = author
            }).ToList();

            var result = await _authorRepository.UpdateAuthor(author);
            return result;
        }
    }
}
