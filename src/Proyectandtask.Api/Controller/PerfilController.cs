using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using proyectoandtask.Application.Dtos;
using Proyectoandtask.Application.Interfaces;

namespace Proyectandtask.Api.Controller;

[ApiController]
[Route("api/v1/perfil")]
[Authorize]
public sealed class PerfilController(IPerfilService perfilService) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(PerfilResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PerfilResponseDto>> Get(CancellationToken cancellationToken)
    {
        var perfil = await perfilService.ObtenerAsync(cancellationToken);
        return perfil is null ? NotFound() : Ok(perfil);
    }

    [HttpPut("foto")]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(LimitesSubida.MaximoPeticionBytes)]
    [ProducesResponseType(typeof(PerfilResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PerfilResponseDto>> UploadPhoto(
        IFormFile archivo,
        CancellationToken cancellationToken)
    {
        await using var contenido = archivo.OpenReadStream();
        var perfil = await perfilService.SubirFotoAsync(contenido, cancellationToken);
        return perfil is null ? NotFound() : Ok(perfil);
    }

    [HttpDelete("foto")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeletePhoto(CancellationToken cancellationToken)
    {
        var deleted = await perfilService.EliminarFotoAsync(cancellationToken);
        return deleted ? NoContent() : NotFound();
    }
}
