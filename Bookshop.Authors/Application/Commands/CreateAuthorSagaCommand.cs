using Authors.Domain.Entities;
using Authors.Presentation.Dtos;
using MediatR;

namespace Bookshop.Authors.Application.Commands
{
    public class CreateAuthorSagaCommand : IRequest<Guid>
    {
        public string Name { get; set; }
        public string LastName { get; set; }
        public DateTime BirthDay { get; set; }
        public List<AcademicGradeDto> AcademicGrades { get; set; }

        public string SagaId { get; set; }
 
        public CreateAuthorSagaCommand(string name, string lastName, DateTime birthDay, List<AcademicGradeDto> academicGrades, string sagaId)
        {
            Name = name;
            LastName = lastName;
            BirthDay = birthDay;
            AcademicGrades = academicGrades;
            SagaId = sagaId;
        }
    }
}
