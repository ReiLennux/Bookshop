using Authors.Application.Commands;
using Authors.Domain.Interfaces;
using MediatR;

namespace Authors.Application.Handlers.Commands
{
    public class DeleteAuthorCommandHandler : IRequestHandler<DeleteAuthorCommand, bool>
    {
        private readonly IAuthorRepository _authorRepository;

        public DeleteAuthorCommandHandler(IAuthorRepository authorRepository)
        {
            _authorRepository = authorRepository;
        }

        public async Task<bool> Handle(DeleteAuthorCommand request, CancellationToken cancellationToken)
        {
            var result = await _authorRepository.DeleteAuthor(request.Id);
            return result;
        }
    }
}
