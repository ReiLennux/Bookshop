using Authors.Domain.Entities;
using Authors.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Authors.Infrastructure.Persistence
{
    public class AuthorRepository : IAuthorRepository
    {
        private readonly AppDbContext _context;

        public AuthorRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Author> AddAuthor(Author author)
        {
            await _context.Authors.AddAsync(author);
            await _context.SaveChangesAsync();
            return author;
        }

        public async Task<bool> DeleteAuthor(Guid id)
        {
            var author = await _context.Authors.FindAsync(id);
            if (author == null) return false;

            _context.Authors.Remove(author);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<List<Author>> GetAllAuthors()
        {
            return await _context.Authors.Include(x => x.AcademicGrades).ToListAsync();
        }

        public async Task<Author?> GetAuthorById(Guid id)
        {
            return await _context.Authors
                .Include(a => a.AcademicGrades)
                .FirstOrDefaultAsync(a => a.AuthorId == id);
        }

        public async Task<Author> UpdateAuthor(Author author)
        {
            var existingAuthor = await _context.Authors
                .Include(a => a.AcademicGrades)
                .FirstOrDefaultAsync(a => a.AuthorId == author.AuthorId);

            if (existingAuthor == null) return null!; // Devuelve null si no existe

            // Actualizar los valores del autor
            _context.Entry(existingAuthor).CurrentValues.SetValues(author);

            // Manejo seguro de la relación con AcademicGrades
            if (existingAuthor.AcademicGrades != null)
            {
                _context.AcademicGrades.RemoveRange(existingAuthor.AcademicGrades);
            }

            existingAuthor.AcademicGrades = new List<AcademicGrade>();
            foreach (var grade in author.AcademicGrades ?? new List<AcademicGrade>())
            {
                existingAuthor.AcademicGrades.Add(new AcademicGrade
                {
                    AcademicGradeGuid = grade.AcademicGradeGuid != Guid.Empty ? grade.AcademicGradeGuid : Guid.NewGuid(),
                    Title = grade.Title,
                    AcademicCenter = grade.AcademicCenter,
                    GradeDate = grade.GradeDate,
                    AuthorId = existingAuthor.AuthorId
                });
            }

            await _context.SaveChangesAsync();
            return existingAuthor;
        }
    }
}
