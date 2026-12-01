using Microsoft.AspNetCore.Identity;
using proyectandtask.Domain.Exceptions;
using proyectoandtask.Application.Dtos;
using Proyectoandtask.Application.Interfaces;
using Proyectoandtask.Application.Services;
using Proyectoandtask.Infrastructure.Identity;

namespace Proyectoandtask.Infrastructure.Services;

public sealed class PerfilService(
    UserManager<ApplicationUser> userManager,
    ICurrentUser currentUser,
    IAlmacenImagenes almacen) : IPerfilService
{
    public async Task<PerfilResponseDto?> ObtenerAsync(CancellationToken cancellationToken = default)
    {
        var user = await ObtenerUsuarioAsync(cancellationToken);
        return user is null ? null : MapToDto(user);
    }

    public async Task<PerfilResponseDto?> SubirFotoAsync(
        Stream contenido,
        CancellationToken cancellationToken = default)
    {
        var user = await ObtenerUsuarioAsync(cancellationToken);
        if (user is null)
            return null;

        using var imagen = await ValidadorImagenes.ValidarAsync(contenido, cancellationToken);
        var rutaAnterior = user.FotoPath;
        var rutaNueva = $"perfiles/{user.Id}/{Guid.NewGuid():N}{imagen.Extension}";

        await almacen.SubirAsync(rutaNueva, imagen.Contenido, imagen.ContentType, cancellationToken);

        user.FotoPath = rutaNueva;
        try
        {
            await GuardarAsync(user);
        }
        catch
        {
            await almacen.IntentarEliminarAsync(rutaNueva);
            throw;
        }

        if (rutaAnterior is not null)
            await almacen.IntentarEliminarAsync(rutaAnterior);

        return MapToDto(user);
    }

    public async Task<bool> EliminarFotoAsync(CancellationToken cancellationToken = default)
    {
        var user = await ObtenerUsuarioAsync(cancellationToken);
        if (user is null)
            return false;

        var rutaAnterior = user.FotoPath;
        if (rutaAnterior is null)
            return true;

        user.FotoPath = null;
        await GuardarAsync(user);
        await almacen.IntentarEliminarAsync(rutaAnterior);
        return true;
    }

    private Task<ApplicationUser?> ObtenerUsuarioAsync(CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return userManager.FindByIdAsync(currentUser.UserId.ToString());
    }

    private async Task GuardarAsync(ApplicationUser user)
    {
        var result = await userManager.UpdateAsync(user);
        if (!result.Succeeded)
            throw new DomainException(string.Join(" ", result.Errors.Select(error => error.Description)));
    }

    private PerfilResponseDto MapToDto(ApplicationUser user) => new()
    {
        Id = user.Id,
        UserName = user.UserName ?? string.Empty,
        Email = user.Email ?? string.Empty,
        FotoUrl = almacen.ObtenerUrl(user.FotoPath)
    };
}
