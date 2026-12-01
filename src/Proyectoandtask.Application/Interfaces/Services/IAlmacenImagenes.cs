namespace Proyectoandtask.Application.Interfaces;

/// <summary>Almacenamiento de archivos de imagen. La base de datos solo guarda la ruta.</summary>
public interface IAlmacenImagenes
{
    Task SubirAsync(string ruta, Stream contenido, string contentType, CancellationToken cancellationToken = default);

    /// <summary>
    /// Intenta eliminar una imagen. No lanza excepciones: un fallo solo se registra en los logs,
    /// para no invalidar una operación que ya se guardó en la base de datos.
    /// </summary>
    Task IntentarEliminarAsync(string ruta);

    /// <summary>Devuelve una URL temporal de lectura, o <c>null</c> si no hay ruta.</summary>
    string? ObtenerUrl(string? ruta);
}
