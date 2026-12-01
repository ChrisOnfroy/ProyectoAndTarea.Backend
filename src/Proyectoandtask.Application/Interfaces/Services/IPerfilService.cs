using proyectoandtask.Application.Dtos;

namespace Proyectoandtask.Application.Interfaces;

/// <summary>Perfil del usuario autenticado. Los métodos devuelven <c>null</c> o <c>false</c> si la cuenta no existe.</summary>
public interface IPerfilService
{
    Task<PerfilResponseDto?> ObtenerAsync(CancellationToken cancellationToken = default);
    Task<PerfilResponseDto?> SubirFotoAsync(Stream contenido, CancellationToken cancellationToken = default);
    Task<bool> EliminarFotoAsync(CancellationToken cancellationToken = default);
}
