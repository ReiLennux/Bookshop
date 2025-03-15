using Books.Domain.Entities;
using MediatR;

namespace Books.Application.Commands
{
    public class UpdateBookCommand : IRequest<Book>
    {
        public Guid BookId { get; set; }
        public string Title { get; set; }
        public DateTime? PublishDate { get; set; }
        public Guid AuthorId { get; set; }

        public UpdateBookCommand(Guid bookId,  string title, DateTime? publishDate, Guid booksAuthor)
        {
            BookId = bookId;
            Title = title;
            PublishDate = publishDate;
            AuthorId = booksAuthor;

        }
    }
}
