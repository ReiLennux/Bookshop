using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Authors.Domain.Entities
{
    public class AcademicGrade
    {
        [Key]
        public Guid AcademicGradeGuid { get; set; }

        public string Title { get; set; }

        public string AcademicCenter { get; set; }

        public DateTime GradeDate { get; set; }
        public Author AutorLibro { get; set; }
        public Guid AuthorId { get; set; }
    }
}
