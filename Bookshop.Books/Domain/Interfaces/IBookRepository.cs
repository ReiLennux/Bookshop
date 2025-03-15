using Books.Domain.Entities;

namespace Books.Domain.Interfaces
{
    public interface IBookRepository
    {
        public Task<Book> AddBook(Book book);

        public Task<Book?> GetBookById(Guid id);

        public Task<List<Book>> GetAllBooks();

        public Task<Book> UpdateBook(Book book);

        public Task<bool> DeleteBook(Guid id);
    }
}