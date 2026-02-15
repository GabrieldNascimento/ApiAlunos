namespace ApiAlunos.Options.Database
{
    /// <summary>
    /// Represents database configuration settings
    /// loaded from application configuration.
    /// </summary>
    public class DatabaseOptions
    {
        /// <summary>
        /// Gets the database connection string.
        /// </summary>
        public required string ConnectionString { get; init; }
    }
}
