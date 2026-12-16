using NUnit.Framework;

namespace FunkoApp.Test.E2E;

/// <summary>
/// Limpieza de las imágenes que las pruebas dejan en el almacén de subidas. Los
/// ficheros creados por las pruebas llevan siempre la marca "funko-e2e" en su nombre
/// (el servicio de almacenamiento conserva el nombre original saneado junto a la
/// fecha y un guid), de modo que esta limpieza no toca las imágenes reales de la
/// tienda. Se ejecuta al terminar cada conjunto de pruebas, fallen o no, para dejar
/// el entorno como se encontró (punto 24.6: datos de prueba sintéticos que no
/// ensucian la aplicación).
/// </summary>
public static class LimpiezaDeSubidas
{
    /// <summary>Marca que llevan los nombres de los ficheros de prueba.</summary>
    private const string MarcaDePrueba = "*funko-e2e*";

    /// <summary>Las dos visiones con su almacén de subidas.</summary>
    private static readonly string[] Visiones = ["FunkoApp.RazorPages", "FunkoApp.Mvc"];

    /// <summary>
    /// Borra las imágenes de prueba de las dos visiones. Si la carpeta de subidas no
    /// existe, no hay nada que borrar y no hace falta hacer nada.
    /// </summary>
    public static void BorrarImagenesDePrueba()
    {
        // El proyecto de pruebas vive en FunkoApp/FunkoApp.Test.E2E/bin/Debug/net10.0,
        // así que cuatro carpetas arriba está la solución FunkoApp con las dos visiones.
        var carpetaSolucion = Path.GetFullPath(Path.Combine(
            TestContext.CurrentContext.TestDirectory, "..", "..", "..", ".."));

        foreach (var vision in Visiones)
        {
            var subidas = Path.Combine(carpetaSolucion, vision, "wwwroot", "uploads", "funkos");
            if (!Directory.Exists(subidas)) continue;

            foreach (var fichero in Directory.GetFiles(subidas, MarcaDePrueba))
            {
                File.Delete(fichero);
            }
        }
    }
}
