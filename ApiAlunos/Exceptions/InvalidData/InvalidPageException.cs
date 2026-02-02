namespace ApiAlunos.Exceptions.InvalidData
{
    public class InvalidPageException : InvalidDataException
    {
        public InvalidPageException() : base(message: "\"Page number must be greater than zero.\"",
            code: "INVALID_PAGE") {

        }
    }
}
