using Authors.Domain.Entities;
using Authors.Presentation.Dtos;
using MediatR;

namespace Authors.Application.Commands
{
    public class UpdateAuthorCommand : IRequest<Author>
    {
        public Guid AuthorId { get; set; }
        public string Name { get; set; }
        public string LastName { get; set; }
        public DateTime BirthDay { get; set; }
        public ICollection<AcademicGradeUpdateDto> AcademicGrades { get; set; }
        public UpdateAuthorCommand(Guid authorId,string name, string lastName,DateTime birthDay, ICollection<AcademicGradeUpdateDto> academicGrades)
        {
            AuthorId = authorId;
            Name = name;
            LastName = lastName;
            BirthDay = birthDay;
            AcademicGrades = academicGrades;
        }
    }
}
