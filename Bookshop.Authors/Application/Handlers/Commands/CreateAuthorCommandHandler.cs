using Authors.Application.Commands;
using Authors.Domain.Entities;
using Authors.Domain.Interfaces;
using MediatR;

namespace Authors.Application.Handlers.Commands
{
    public class CreateAuthorCommandHandler : IRequestHandler<CreateAuthorCommand, Guid>
    {
        private readonly IAuthorRepository _authorRepository;
        public CreateAuthorCommandHandler( IAuthorRepository authorRepository)
        {
            _authorRepository = authorRepository;
        }
        public async Task<Guid> Handle(CreateAuthorCommand request, CancellationToken cancellationToken)
        {
            var authorId = Guid.NewGuid();

            var author = new Author
            {
                AuthorId = authorId,
                Name = request.Name,
                LastName = request.LastName,
                BirthDay = request.BirthDay,
                AcademicGrades = new List<AcademicGrade>() // Inicializamos la lista vacía
            };

            author.AcademicGrades = request.AcademicGrades.Select(g => new AcademicGrade
            {
                AcademicGradeGuid = Guid.NewGuid(),
                Title = g.Title,
                AcademicCenter = g.AcademicCenter,
                GradeDate = g.GradeDate,
                AuthorId = authorId // Ahora sí podemos asignarlo
            }).ToList();

            var result = await _authorRepository.AddAuthor(author);

            if (result != null)
            {
                return author.AuthorId;
            }

            throw new InvalidOperationException("No se pudo agregar el autor.");
        }

    }
}
