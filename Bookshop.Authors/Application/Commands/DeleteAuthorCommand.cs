using MediatR;

namespace Authors.Application.Commands
{
    public class DeleteAuthorCommand : IRequest<bool>
    {
        public Guid Id { get; set; }

        public DeleteAuthorCommand(Guid id)
        {
            Id = id;
        }
    }
}
