using System.ComponentModel.DataAnnotations;

namespace Authors.Domain.Entities
{
    public class Author
    {
        [Key]
        public Guid AuthorId { get; set; }

        public string Name { get; set; }

        public string LastName { get; set; }

        public DateTime BirthDay { get; set; }

        public ICollection<AcademicGrade> AcademicGrades { get; set; }
    }
}
