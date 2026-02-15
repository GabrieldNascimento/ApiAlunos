namespace ApiAlunos.Application.DTOs.Students
{
    /// <summary>
    /// Represents student data returned by the API.
    /// </summary>
    /// <param name="Id">Unique identifier of the student.</param>
    /// <param name="Name">Full name of the student.</param>
    /// <param name="Age">Calculated age based on the date of birth.</param>
    /// <param name="Email">Student's email address.</param>
    public record StudentResponse(
        Guid Id,
        string Name,
        int Age,
        string Email
    );

}
