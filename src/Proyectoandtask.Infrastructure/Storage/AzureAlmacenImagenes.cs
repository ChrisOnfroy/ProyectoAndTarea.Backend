using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using Azure.Storage.Sas;
using Microsoft.Extensions.Logging;
using Proyectoandtask.Application.Interfaces;

namespace Proyectoandtask.Infrastructure.Storage;

public sealed class AzureAlmacenImagenes : IAlmacenImagenes
{
    private static readonly TimeSpan DuracionUrl = TimeSpan.FromMinutes(30);

    private readonly Lazy<BlobContainerClient> _container;
    private readonly ILogger<AzureAlmacenImagenes> _logger;

    public AzureAlmacenImagenes(AzureStorageOptions options, ILogger<AzureAlmacenImagenes> logger)
    {
        _logger = logger;

        // El cliente se crea al usarlo: la API puede arrancar aunque el almacenamiento no esté configurado.
        _container = new Lazy<BlobContainerClient>(() =>
        {
            if (string.IsNullOrWhiteSpace(options.ConnectionString) ||
                string.IsNullOrWhiteSpace(options.ContainerName))
            {
                throw new InvalidOperationException(
                    "Configura AzureStorage:ConnectionString y AzureStorage:ContainerName.");
            }

            return new BlobContainerClient(options.ConnectionString, options.ContainerName);
        });
    }

    public async Task SubirAsync(
        string ruta,
        Stream contenido,
        string contentType,
        CancellationToken cancellationToken = default)
    {
        await _container.Value.GetBlobClient(ruta).UploadAsync(
            contenido,
            new BlobUploadOptions { HttpHeaders = new BlobHttpHeaders { ContentType = contentType } },
            cancellationToken);
    }

    public async Task IntentarEliminarAsync(string ruta)
    {
        try
        {
            await _container.Value.GetBlobClient(ruta).DeleteIfExistsAsync();
        }
        catch (Exception exception)
        {
            _logger.LogWarning(exception, "No se pudo eliminar la imagen {Ruta}.", ruta);
        }
    }

    public string? ObtenerUrl(string? ruta) =>
        ruta is null
            ? null
            : _container.Value.GetBlobClient(ruta)
                .GenerateSasUri(BlobSasPermissions.Read, DateTimeOffset.UtcNow.Add(DuracionUrl))
                .AbsoluteUri;
}
