namespace FunkoApp.Shared.Errors;

/// <summary>
/// Errores de almacenamiento de archivos (subida, borrado y validación de ficheros).
/// </summary>
public abstract record StorageErrors(string Message) : DomainErrors(Message)
{
    public sealed record ArchivoVacioError()
        : StorageErrors("El archivo está vacío o no se ha proporcionado.");

    public sealed record ArchivoMuyGrandeError()
        : StorageErrors("El archivo supera el tamaño máximo permitido (5 MB).");

    public sealed record ExtensionNoPermitidaError()
        : StorageErrors("La extensión del archivo no está permitida. Use: .jpg, .jpeg, .png, .gif, .webp.");

    public sealed record TipoContenidoNoPermitidoError()
        : StorageErrors("El tipo de contenido no está permitido. Solo se permiten imágenes.");

    public sealed record NombreArchivoInvalidoError()
        : StorageErrors("El nombre del archivo contiene caracteres no válidos.");

    public sealed record ErrorGuardandoError()
        : StorageErrors("Error al guardar el archivo en el servidor.");

    public sealed record ErrorEliminandoError()
        : StorageErrors("Error al eliminar el archivo del servidor.");
}

public static class StorageError
{
    public static DomainErrors ArchivoVacio()
    {
        return new StorageErrors.ArchivoVacioError();
    }

    public static DomainErrors ArchivoMuyGrande()
    {
        return new StorageErrors.ArchivoMuyGrandeError();
    }

    public static DomainErrors ExtensionNoPermitida()
    {
        return new StorageErrors.ExtensionNoPermitidaError();
    }

    public static DomainErrors TipoContenidoNoPermitido()
    {
        return new StorageErrors.TipoContenidoNoPermitidoError();
    }

    public static DomainErrors NombreArchivoInvalido()
    {
        return new StorageErrors.NombreArchivoInvalidoError();
    }

    public static DomainErrors ErrorGuardando()
    {
        return new StorageErrors.ErrorGuardandoError();
    }

    public static DomainErrors ErrorEliminando()
    {
        return new StorageErrors.ErrorEliminandoError();
    }
}
