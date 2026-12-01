using Microsoft.AspNetCore.Identity;

namespace Proyectoandtask.Infrastructure.Identity;

public sealed class ApplicationUser : IdentityUser<Guid>
{
    /// <summary>Ruta de la foto de perfil en el almacenamiento de imágenes.</summary>
    public string? FotoPath { get; set; }
}
