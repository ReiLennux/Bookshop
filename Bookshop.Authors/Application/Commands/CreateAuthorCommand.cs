using Authors.Domain.Entities;
using Authors.Presentation.Dtos;
using MediatR;

namespace Authors.Application.Commands
{
    public class CreateAuthorCommand : IRequest<Guid>
    {
        public string Name { get; set; }
        public string LastName { get; set; }
        public DateTime BirthDay { get; set; }
        public List<AcademicGradeDto> AcademicGrades { get; set; }

        public CreateAuthorCommand(string name, string lastName, DateTime birthDay, List<AcademicGradeDto> academicGrades)
        {
            Name = name;
            LastName = lastName;
            BirthDay = birthDay;
            AcademicGrades = academicGrades;
        }
    }
}
