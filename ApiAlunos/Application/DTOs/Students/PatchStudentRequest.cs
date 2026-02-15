namespace ApiAlunos.Application.DTOs.Students
{
    /// <summary>
    /// Represents the data used to partially update a student.
    /// </summary>
    /// <remarks>
    /// Only provided fields will be updated.
    /// Null values indicate that the property should remain unchanged.
    /// </remarks>
    /// <param name="Name">Updated full name (optional).</param>
    /// <param name="DateOfBirth">Updated date of birth (optional).</param>
    /// <param name="Email">Updated email address (optional).</param>
    public record PatchStudentRequest(
        string? Name,
        DateTime? DateOfBirth,
        string? Email
    );

}
