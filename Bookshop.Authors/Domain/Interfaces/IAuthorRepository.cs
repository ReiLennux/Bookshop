using Authors.Domain.Entities;

namespace Authors.Domain.Interfaces
{
    public interface IAuthorRepository
    {
        public Task<Author> AddAuthor(Author author);

        public Task<Author?> GetAuthorById(Guid id);

        public Task<List<Author>> GetAllAuthors();

        public Task<Author> UpdateAuthor(Author author);

        public Task<bool> DeleteAuthor(Guid id);
    }
}
