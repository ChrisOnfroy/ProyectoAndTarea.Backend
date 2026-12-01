using Proyectoandtask.Application.Services;
using proyectandtask.Domain.Exceptions;

namespace Proyectoandtask.Application.UnitTests;

public sealed class ValidadorImagenesTests
{
    [Theory]
    [InlineData(new byte[] { 0xFF, 0xD8, 0xFF, 0xE0 }, "image/jpeg", ".jpg")]
    [InlineData(new byte[] { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A }, "image/png", ".png")]
    [InlineData(new byte[] { 0x52, 0x49, 0x46, 0x46, 0, 0, 0, 0, 0x57, 0x45, 0x42, 0x50 }, "image/webp", ".webp")]
    public async Task ValidarAsync_DetectaFormatosPermitidos(byte[] bytes, string contentType, string extension)
    {
        using var imagen = await ValidadorImagenes.ValidarAsync(new MemoryStream(bytes));

        Assert.Equal(contentType, imagen.ContentType);
        Assert.Equal(extension, imagen.Extension);
        Assert.Equal(0, imagen.Contenido.Position);
        Assert.Equal(bytes, imagen.Contenido.ToArray());
    }

    [Fact]
    public async Task ValidarAsync_RechazaArchivoVacio()
    {
        await Assert.ThrowsAsync<DomainException>(() => ValidadorImagenes.ValidarAsync(new MemoryStream()));
    }

    [Fact]
    public async Task ValidarAsync_RechazaArchivoDeTextoAunqueSeRenombre()
    {
        var texto = new MemoryStream("esto no es una imagen"u8.ToArray());

        await Assert.ThrowsAsync<DomainException>(() => ValidadorImagenes.ValidarAsync(texto));
    }

    [Fact]
    public async Task ValidarAsync_RechazaImagenDemasiadoGrande()
    {
        var bytes = new byte[ValidadorImagenes.TamanoMaximoBytes + 1];
        new byte[] { 0xFF, 0xD8, 0xFF }.CopyTo(bytes, 0);

        await Assert.ThrowsAsync<DomainException>(() => ValidadorImagenes.ValidarAsync(new MemoryStream(bytes)));
    }
}
