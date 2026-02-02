namespace ApiAlunos.Application.DTOs
{
    public record PatchStudentRequest(
        string? Name,
        DateTime? DateOfBirth,
        string? Email
    );
}
