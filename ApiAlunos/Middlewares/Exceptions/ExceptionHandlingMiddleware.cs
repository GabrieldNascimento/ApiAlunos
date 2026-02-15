using ApiAlunos.Exceptions.InvalidData;
using ApiAlunos.Exceptions.InvalidUse;

namespace ApiAlunos.Middlewares.Exceptions
{
    /// <summary>
    /// Middleware responsible for handling unhandled exceptions
    /// and translating domain exceptions into standardized HTTP responses.
    /// </summary>
    /// <remarks>
    /// Maps known domain exceptions to appropriate status codes
    /// and logs unexpected errors.
    /// </remarks>
    public class ExceptionHandlingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionHandlingMiddleware> _logger;

        public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger) {
            _next = next;
            _logger = logger;
        }

        /// <summary>
        /// Processes the HTTP request and handles exceptions thrown
        /// during pipeline execution.
        /// </summary>

        public async Task Invoke(HttpContext context) {
            try {
                await _next(context); // chama o próximo middleware/controller
            }
            catch (StudentNotFoundException) {
                context.Response.StatusCode = StatusCodes.Status404NotFound;
                await context.Response.WriteAsJsonAsync(new { message = "Student not found" });
            }
            catch (InvalidStudentCourseException ex) {
                context.Response.StatusCode = StatusCodes.Status400BadRequest;
                await context.Response.WriteAsJsonAsync(new { message = ex.Message });
            }
            catch (Exception ex) {
                _logger.LogError(ex, "Unhandled exception");
                context.Response.StatusCode = StatusCodes.Status500InternalServerError;
                await context.Response.WriteAsJsonAsync(new { message = "Internal server error" });
            }
        }
    }

}
