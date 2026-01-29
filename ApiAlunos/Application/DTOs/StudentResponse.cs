namespace ApiAlunos.Application.DTOs
{
    public record StudentResponse(
        Guid Id,
        string Name, 
        int Age,
        string Email 
    );
    
}
