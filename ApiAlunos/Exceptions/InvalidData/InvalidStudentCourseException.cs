namespace ApiAlunos.Exceptions.InvalidData
{
    public class InvalidStudentCourseException : InvalidDataException
    {
        public InvalidStudentCourseException(string message) : base(message, code: "INVALID_STUDENT_COURSE")
        {
            
        }
    }
}
