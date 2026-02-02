using ApiAlunos.Models.Entities;

namespace ApiAlunos.Exceptions.InvalidUse
{
    public class StudentNotFoundException : InvalidUseException
    {
        public StudentNotFoundException(Guid studentId)
            : base(message: $"Student with id '{studentId}' was not found.", code: "STUDENT_NOT_FOUND")
        {
            
        }

        public StudentNotFoundException()
            : base(message: $"The students could not be found.", code: "STUDENTS_COULD_NOT_BE_FOUND") {

        }
    }
}
