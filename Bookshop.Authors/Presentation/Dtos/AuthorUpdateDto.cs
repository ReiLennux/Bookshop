using Authors.Domain.Entities;

namespace Authors.Presentation.Dtos
{
    public class AuthorUpdateDto
    {
        public Guid AuthorId { get; set; }

        public string Name { get; set; }

        public string LastName { get; set; }

        public DateTime BirthDay { get; set; }

        public ICollection<AcademicGradeUpdateDto> AcademicGrades { get; set; }
    }

    public class AcademicGradeUpdateDto
    {
        public Guid AcademicGradeGuid { get; set; }

        public string Title { get; set; }

        public string AcademicCenter { get; set; }

        public DateTime GradeDate { get; set; }
    }
}
