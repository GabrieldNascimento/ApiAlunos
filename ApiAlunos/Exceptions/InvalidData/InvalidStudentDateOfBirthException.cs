namespace ApiAlunos.Exceptions.InvalidData
{
    public class InvalidStudentDateOfBirthException : InvalidDataException
    {
        public InvalidStudentDateOfBirthException(string message) : base(message, code: "INVALID_STUDENT_DATE_BIRTH") {

        }
    }
}
