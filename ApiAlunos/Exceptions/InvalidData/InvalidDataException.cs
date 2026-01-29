using ApiAlunos.Exceptions.Domain;

namespace ApiAlunos.Exceptions.InvalidData
{
    public class InvalidDataException : DomainException
    {
        public InvalidDataException(string message, string code) : base(message, code)
        {
        }
    }
}
