using proyectandtask.Domain.Exceptions;

namespace Proyectoandtask.Application.Services;

/// <summary>Imagen ya validada. <see cref="Contenido"/> queda posicionado al inicio.</summary>
public sealed record ImagenValidada(MemoryStream Contenido, string ContentType, string Extension) : IDisposable
{
    public void Dispose() => Contenido.Dispose();
}

/// <summary>
/// Valida el tamaño y el formato de una imagen a partir de sus primeros bytes,
/// sin confiar en el nombre del archivo ni en el Content-Type enviado por el cliente.
/// </summary>
public static class ValidadorImagenes
{
    public const int TamanoMaximoBytes = 2 * 1024 * 1024;

    public static async Task<ImagenValidada> ValidarAsync(
        Stream origen,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(origen);

        var contenido = new MemoryStream();
        var buffer = new byte[81920];
        int leidos;
        while ((leidos = await origen.ReadAsync(buffer, cancellationToken)) > 0)
        {
            if (contenido.Length + leidos > TamanoMaximoBytes)
                throw new DomainException("La imagen no puede superar los 2 MB.");

            contenido.Write(buffer, 0, leidos);
        }

        if (contenido.Length == 0)
            throw new DomainException("La imagen está vacía.");

        var (contentType, extension) = DetectarFormato(contenido.GetBuffer().AsSpan(0, (int)contenido.Length));
        contenido.Position = 0;
        return new ImagenValidada(contenido, contentType, extension);
    }

    private static (string ContentType, string Extension) DetectarFormato(ReadOnlySpan<byte> bytes)
    {
        if (bytes.StartsWith((ReadOnlySpan<byte>)[0xFF, 0xD8, 0xFF]))
            return ("image/jpeg", ".jpg");

        if (bytes.StartsWith((ReadOnlySpan<byte>)[0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A]))
            return ("image/png", ".png");

        if (bytes.Length >= 12 && bytes.StartsWith("RIFF"u8) && bytes.Slice(8, 4).SequenceEqual("WEBP"u8))
            return ("image/webp", ".webp");

        throw new DomainException("Formato no permitido. Usa una imagen JPG, PNG o WebP.");
    }
}
