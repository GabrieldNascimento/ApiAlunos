using ApiAlunos.Exceptions.Domain;
namespace ApiAlunos.Exceptions.InvalidData
{
    public class InvalidStudentNameException : InvalidDataException
    {
        public InvalidStudentNameException(string message) : base(
            message,
            code: "INVALID_STUDENT_NAME"
            ) {    
        }
    }
}
