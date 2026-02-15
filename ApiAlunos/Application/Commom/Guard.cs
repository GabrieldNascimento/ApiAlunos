using System.Runtime.CompilerServices;

namespace ApiAlunos.Application.Commom
{
    /// <summary>
    /// Provides helper methods for validating method arguments
    /// using guard clauses.
    /// </summary>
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
