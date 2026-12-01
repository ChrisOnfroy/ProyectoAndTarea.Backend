namespace Proyectandtask.Api;

public static class LimitesSubida
{
    /// <summary>Margen sobre los 2 MB de la imagen para los encabezados multipart.</summary>
    public const int MaximoPeticionBytes = 3 * 1024 * 1024;
}
