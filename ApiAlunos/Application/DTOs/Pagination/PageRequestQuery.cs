namespace ApiAlunos.Application.DTOs.Pagination
{
    /// <summary>
    /// Represents pagination parameters used to retrieve a paginated list of students.
    /// </summary>
    /// <remarks>
    /// Page numbers start at 1.
    /// PageSize must be between 1 and 50.
    /// If not provided, default values will be applied.
    /// </remarks>
    /// <param name="Page">The page number to retrieve (starting from 1).</param>
    /// <param name="PageSize">The number of items per page (maximum 50).</param>

    public record PageRequestQuery(
    int Page = 1,
    int PageSize = 10
    );

}
