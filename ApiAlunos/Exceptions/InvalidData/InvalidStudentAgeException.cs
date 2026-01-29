namespace ApiAlunos.Exceptions.InvalidData
{
    public class InvalidStudentAgeException: InvalidDataException
    {
        public InvalidStudentAgeException(string message) : base(message,
            code: "INVALID_STUDENT_AGE")
        {
            
        }
    }
}
