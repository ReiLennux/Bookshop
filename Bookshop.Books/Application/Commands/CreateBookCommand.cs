using Books.Domain.Entities;
using MediatR;

namespace Books.Application.Commands
{
    public class CreateBookCommand : IRequest<Book>
    {
        public string Title { get; set; }
        public DateTime? PublishDate { get; set; }
        public Guid AuthorId { get; set; }

        public CreateBookCommand(string title, DateTime? publishDate, Guid booksAuthor)
        {
            Title = title;
            PublishDate = publishDate;
            AuthorId = booksAuthor;

        }
    }

}
