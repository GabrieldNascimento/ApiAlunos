namespace ApiAlunos.Exceptions.InvalidData
{
    public class InvalidPageSizeException : InvalidDataException
    {
        public InvalidPageSizeException() : base(message : "Page size must be between 1 and 100.",
            code: "INVALID_PAGE_SIZE") {

        }
    }
}
