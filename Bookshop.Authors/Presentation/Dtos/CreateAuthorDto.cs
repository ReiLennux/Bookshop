using Authors.Domain.Entities;

namespace Authors.Presentation.Dtos
{
    public class CreateAuthorDto
    {

        public string Name { get; set; }

        public string LastName { get; set; }

        public DateTime BirthDay { get; set; }

        public ICollection<AcademicGradeDto> AcademicGrades { get; set; }

        public string? SagaId { get; set; }
    }

    public class AcademicGradeDto
    {
        public string Title { get; set; }

        public string AcademicCenter { get; set; }

        public DateTime GradeDate { get; set; }
    }
}
