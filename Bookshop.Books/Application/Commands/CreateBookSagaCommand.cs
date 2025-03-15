using Books.Domain.Entities;
using MediatR;

namespace Bookshop.Books.Application.Commands
{
    public class CreateBookSagaCommand : IRequest<Book>
    {
        public string Title { get; set; }
        public DateTime? PublishDate { get; set; }
        public Guid AuthorId { get; set; }

        public string SagaId { get; set; }

        public CreateBookSagaCommand(string title, DateTime? publishDate, Guid booksAuthor, string sagaId)
        {
            Title = title;
            PublishDate = publishDate;
            AuthorId = booksAuthor;
            SagaId = sagaId;

        }
    }
}
