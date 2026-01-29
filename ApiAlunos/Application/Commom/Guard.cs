using System.Runtime.CompilerServices;

namespace ApiAlunos.Application.Commom
{
    public static class Guard
    {
        public static T AgainstNull<T>(T? value,[CallerArgumentExpression("value")] string? paramName = null)
        where T : class {
            if (value is null)
                throw new ArgumentNullException(paramName);

            return value;
        }

    }

}
