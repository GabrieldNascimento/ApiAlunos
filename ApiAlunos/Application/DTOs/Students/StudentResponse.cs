namespace ApiAlunos.Application.DTOs.Students
{
    public record StudentResponse(
        Guid Id,
        string Name,
        int Age,
        string Email
    );

}
