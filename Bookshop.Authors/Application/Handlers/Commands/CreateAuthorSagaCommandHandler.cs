using Authors.Application.Commands;
using Authors.Domain.Entities;
using Authors.Domain.Interfaces;
using Bookshop.Authors.Application.Commands;
using Bookshop.Authors.Application.Services;
using MediatR;
using System.Text.Json;

namespace Bookshop.Authors.Application.Handlers.Commands
{
    public class CreateAuthorSagaCommandHandler : IRequestHandler<CreateAuthorSagaCommand, Guid>
    {
        private readonly IAuthorRepository _authorRepository;
        private readonly SagaService _sagaService;

        public CreateAuthorSagaCommandHandler(IAuthorRepository authorRepository, SagaService sagaService)
        {
            _authorRepository = authorRepository;
            _sagaService = sagaService;
        }

        public async Task<Guid> Handle(CreateAuthorSagaCommand request, CancellationToken cancellationToken)
        {
            var sagaState = await _sagaService.GetSagaStateAsync(request.SagaId);
            if (sagaState != "Started")
            {
                throw new InvalidOperationException("Saga no está en un estado válido.");
            }

            var author = new Author
            {
                AuthorId = Guid.NewGuid(),
                Name = request.Name,
                LastName = request.LastName,
                BirthDay = request.BirthDay,
                AcademicGrades = request.AcademicGrades.Select(g => new AcademicGrade
                {
                    AcademicGradeGuid = Guid.NewGuid(),
                    Title = g.Title,
                    AcademicCenter = g.AcademicCenter,
                    GradeDate = g.GradeDate
                }).ToList()
            };

            var createdAuthor = await _authorRepository.AddAuthor(author);

            if (createdAuthor != null)
            {
                await _sagaService.SetSagaStateAsync(request.SagaId, "AuthorCreated");
                await _sagaService.PublishEventAsync($"bookshop.saga.author-created.{request.SagaId}",
                    new { authorId = author.AuthorId });
                return author.AuthorId;
            }

            await _sagaService.SetSagaStateAsync(request.SagaId, "Failed");
            throw new Exception("Error al crear el autor.");
        }
    }
}
