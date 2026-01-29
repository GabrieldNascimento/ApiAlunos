namespace ApiAlunos.Application.DTOs
{
    public record CreateStudentRequest(
        string Name,
        DateTime DateOfBirth,
        string Email
    );
}

