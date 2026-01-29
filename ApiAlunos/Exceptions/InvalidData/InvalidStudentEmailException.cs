using ApiAlunos.Exceptions.InvalidData;

namespace ApiAlunos.Exceptions.InvalidData
{
    public class InvalidStudentEmailException : InvalidDataException
    {
        public InvalidStudentEmailException(string message) : base(
            message,
            code: "INVALID_STUDENT_EMAIL") {
        }
    }
}

    
