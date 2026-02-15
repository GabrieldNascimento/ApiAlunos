namespace ApiAlunos.Application.DTOs.Students
{
    /// <summary>
    /// Represents the data required to create a new student.
    /// </summary>
    /// <param name="Name">Full name of the student.</param>
    /// <param name="DateOfBirth">Student's date of birth (UTC recommended).</param>
    /// <param name="Email">Student's email address.</param>
    public record CreateStudentRequest(
        string Name,
        DateTime DateOfBirth,
        string Email
    );

}

