using ApiAlunos.Exceptions.Domain;

namespace ApiAlunos.Exceptions.InvalidUse
{
    public class InvalidUseException : DomainException
    {
        public InvalidUseException(string message, string code) : base(message, code)
        {
            
        }
    }
}
