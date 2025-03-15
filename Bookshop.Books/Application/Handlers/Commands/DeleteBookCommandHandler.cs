using Books.Application.Commands;
using Books.Domain.Interfaces;
using MediatR;

namespace Books.Application.Handlers.Commands
{
    public class DeleteBookCommandHandler : IRequestHandler<DeleteBookCommand, bool>
    {
        private readonly IBookRepository _bookRepository;

        public DeleteBookCommandHandler(IBookRepository bookRepository)
        {
            _bookRepository = bookRepository;
        }
        public async Task<bool> Handle(DeleteBookCommand request, CancellationToken cancellationToken)
        {
            var result = await _bookRepository.DeleteBook(request.Id);
            return result;
        }
    }
}
