namespace Proyectoandtask.Infrastructure.Storage;

public sealed class AzureStorageOptions
{
    public const string SectionName = "AzureStorage";

    /// <summary>Cadena de conexión con la clave de la cuenta (necesaria para firmar las URL SAS).</summary>
    public string? ConnectionString { get; init; }

    public string? ContainerName { get; init; }
}
