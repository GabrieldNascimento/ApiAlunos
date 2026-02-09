namespace ApiAlunos.Application.DTOs.Students
{
    public record CreateStudentRequest(
        string Name,
        DateTime DateOfBirth,
        string Email
    );
}

