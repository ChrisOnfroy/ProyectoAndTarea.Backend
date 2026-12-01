namespace proyectoandtask.Application.Dtos;

public sealed class PerfilResponseDto
{
    public Guid Id { get; init; }
    public required string UserName { get; init; }
    public required string Email { get; init; }
    public string? FotoUrl { get; init; }
}
