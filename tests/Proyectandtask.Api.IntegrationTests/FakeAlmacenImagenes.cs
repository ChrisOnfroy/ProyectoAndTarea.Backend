using System.Collections.Concurrent;
using Proyectoandtask.Application.Interfaces;

namespace Proyectandtask.Api.IntegrationTests;

/// <summary>Almacenamiento en memoria para no depender de Azure en las pruebas.</summary>
public sealed class FakeAlmacenImagenes : IAlmacenImagenes
{
    public ConcurrentDictionary<string, byte[]> Archivos { get; } = new();

    public async Task SubirAsync(
        string ruta,
        Stream contenido,
        string contentType,
        CancellationToken cancellationToken = default)
    {
        using var copia = new MemoryStream();
        await contenido.CopyToAsync(copia, cancellationToken);
        Archivos[ruta] = copia.ToArray();
    }

    public Task IntentarEliminarAsync(string ruta)
    {
        Archivos.TryRemove(ruta, out _);
        return Task.CompletedTask;
    }

    public string? ObtenerUrl(string? ruta) => ruta is null ? null : $"https://imagenes.test/{ruta}";
}
