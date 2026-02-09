namespace ApiAlunos.Application.DTOs.Students
{
    public record PatchStudentRequest(
        string? Name,
        DateTime? DateOfBirth,
        string? Email
    );
}
