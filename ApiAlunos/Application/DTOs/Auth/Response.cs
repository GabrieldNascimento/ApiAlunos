namespace ApiAlunos.Application.DTOs.Auth
{
    /// <summary>
    /// Represents a standard API response containing status information.
    /// </summary>
    public class Response
    {
        /// <summary>
        /// Indicates the result status of the operation.
        /// </summary>
        /// <example>Success</example>
        public string? Status { get; set; }

        /// <summary>
        /// Additional message describing the result.
        /// </summary>
        /// <example>User registered successfully.</example>
        public string? Message { get; set; }
    }

}
