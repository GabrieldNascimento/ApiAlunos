namespace ApiAlunos.Application.DTOs
{
    public record UpdateStudentRequest(
        string Name,
        DateTime DateOfBirth,
        string Email
    );
}
