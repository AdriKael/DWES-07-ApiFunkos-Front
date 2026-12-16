using FunkoApp.Mvc.ViewModels;
using FunkoApp.Shared.Data.Seed;
using FunkoApp.Shared.Dtos;
using FunkoApp.Shared.Extensions;
<<<<<<< HEAD
using FunkoApp.Shared.Models.Enums;
=======
>>>>>>> dev
using FunkoApp.Shared.Services;
using FunkoApp.Shared.Services.Storage;
using FunkoApp.Shared.Services.Visitas;
using FunkoApp.Shared.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace FunkoApp.Mvc.Controllers;

/// <summary>
/// Catálogo de Funkos en MVC.
/// Es el equivalente a los PageModels de la visión Razor Pages: recibe la petición,
/// pide los datos al servicio y devuelve una vista. La diferencia es que aquí un solo
/// controlador agrupa varias pantallas como acciones, en vez de una página con varios handlers.
/// Cada acción devuelve el resultado que le corresponde: vista, JSON o redirección según el caso.
/// </summary>
/// <param name="servicio">Servicio del catálogo.</param>
/// <param name="almacenamiento">Servicio de almacenamiento de imágenes.</param>
/// <param name="visitas">Contador de vistas compartido por todos los visitantes.</param>
/// <param name="logger">Logger del controlador.</param>
public class FunkosController(
<<<<<<< HEAD
    IFunkoService servicio,
=======
    ICatalogoService servicio,
>>>>>>> dev
    IStorageService almacenamiento,
    IContadorVistas visitas,
    ILogger<FunkosController> logger) : Controller
{
    /// <summary>
    /// El listado del catálogo. Responde a la ruta por convención "/Funkos".
    /// Con el parámetro <c>modo</c> cambia la preferencia de vista (cookie) y redirige.
    /// </summary>
    /// <param name="modo">Nuevo modo de vista, si se pide cambiar la preferencia.</param>
    /// <param name="ct">Token de cancelación de la petición.</param>
    /// <returns>La vista Index con su ListadoViewModel.</returns>
    public async Task<IActionResult> Index(string? modo, CancellationToken ct = default)
    {
        // Cambiar la preferencia es un GET que solo escribe una cookie y redirige:
        // no toca datos, así que no necesita POST ni token.
        if (modo is not null)
        {
            Response.Cookies.Append(ViewPreference.CookieName, ViewPreference.Normaliza(modo), new CookieOptions
            {
                HttpOnly = true,                             // el script de la página no la lee
                Expires = DateTimeOffset.UtcNow.AddDays(30), // persistente, no de sesión
                SameSite = SameSiteMode.Lax,                 // no viaja en peticiones cruzadas
                Path = "/"                                   // vale para toda la aplicación
            });
            return RedirectToAction(nameof(Index));
        }

<<<<<<< HEAD
        var todos = await servicio.GetAllAsync(ct);
=======
        var todos = await servicio.GetAllFunkosAsync(ct);
>>>>>>> dev

        // La baja lógica: el catálogo solo muestra los funkos activos, igual que en
        // la visión Razor Pages.
        var funkos = todos.Where(f => f.Activo).ToList();

        // Contador de visitas en sesión: la primera visita lo crea y desde ese momento
        // la cookie de sesión aparece en F12 (pestaña Application > Cookies).
        var visitas = HttpContext.Session.GetInt32("visitas") ?? 0;
        ViewData["Visitas"] = visitas + 1;
        HttpContext.Session.SetInt32("visitas", visitas + 1);

        // El modo activo viaja en ViewData, como los otros datos sueltos de la página.
        // Un valor manipulado cae en el modo por defecto.
        ViewData["Modo"] = ViewPreference.Normaliza(Request.Cookies[ViewPreference.CookieName]);

        logger.LogInformation("Catálogo servido con {Total} funkos", funkos.Count);
        return View(new ListadoViewModel(funkos));
    }

    /// <summary>Listado del catálogo filtrado por categoría.</summary>
<<<<<<< HEAD
    public async Task<IActionResult> Categorias(Categoria? categoria, CancellationToken ct = default)
    {
        ViewData["Categorias"] = Enum.GetValues<Categoria>().ToList();
        ViewData["CategoriaSeleccionada"] = categoria;
        var todos = await servicio.GetAllAsync(ct);
        List<FunkoDto> funkos = categoria is null
            ? new List<FunkoDto>()
            : todos.Where(f => f.Activo && f.Categoria == categoria).ToList();
=======
    public async Task<IActionResult> Categorias(int? categoriaId, CancellationToken ct = default)
    {
        ViewData["Categorias"] = await servicio.GetAllCategoriasAsync(ct);
        ViewData["CategoriaSeleccionada"] = categoriaId;
        var todos = await servicio.GetAllFunkosAsync(ct);
        var funkos = categoriaId is null ? new List<FunkoDto>() : todos.Where(f => f.Activo && f.CategoriaId == categoriaId.Value).ToList();
>>>>>>> dev
        return View(new ListadoViewModel(funkos));
    }

    /// <summary>
    /// La ficha de un funko. Responde SOLO a "/funkos/{id}".
    /// Lleva su propia plantilla de ruta con atributo, que es el equivalente en MVC
    /// a la línea @page "{id:int}" de Razor Pages: el ":int" obliga al identificador
    /// a ser numérico y cualquier otro texto ni siquiera llega a la acción.
    /// Cada ficha servida es una vista del funko y suma uno al contador compartido.
    /// </summary>
    /// <param name="id">Identificador que viene en la ruta.</param>
    /// <param name="ct">Token de cancelación de la petición.</param>
    /// <returns>La vista Detalle con su FichaViewModel, o 404 si el funko no existe.</returns>
    [HttpGet("funkos/{id:int}")]
    public async Task<IActionResult> Detalle(long id, CancellationToken ct = default)
    {
<<<<<<< HEAD
        var funko = await servicio.GetByIdAsync(id, ct);
=======
        var funko = await servicio.GetFunkoByIdAsync(id, ct);
>>>>>>> dev

        // El 404 lo decide la acción: sin esta comprobación, la vista recibiría un null.
        // Un funko dado de baja tampoco tiene ficha: ya no está en el catálogo.
        if (funko is null || !funko.Activo)
        {
            return NotFound();
        }

        return View(new FichaViewModel(funko, visitas.Incrementar(id)));
    }

    /// <summary>
    /// El formulario de alta: GET pinta la vista con su AltaViewModel.
    /// Zona de gestión: solo el rol Admin entra (tarea 11); quien no lo tiene
    /// aterriza en la página de acceso denegado.
    /// </summary>
    /// <returns>La vista Alta con el formulario vacío.</returns>
    [HttpGet]
    [Authorize(Roles = UserSeeder.RolAdmin)]
<<<<<<< HEAD
    public IActionResult Alta() => View(new AltaViewModel());
=======
    public async Task<IActionResult> Alta(CancellationToken ct = default)
    {
        var modelo = new AltaViewModel();
        await LoadFormOptionsAsync(modelo, ct);
        return View(modelo);
    }
>>>>>>> dev

    /// <summary>
    /// Recibe el formulario de alta: guarda el funko y redirige al listado (patrón PRG).
    /// Si el nombre ya existe, vuelve a la vista con el aviso: vista o redirección según el caso.
    /// El token antifalsificación es obligatorio: un envío sin él responde 400 sin tocar nada.
    /// </summary>
    /// <param name="modelo">Formulario que envía la vista.</param>
    /// <param name="ct">Token de cancelación de la petición.</param>
    /// <returns>Redirección al listado, o la vista Alta si hay errores.</returns>
    [HttpPost]
    [ValidateAntiForgeryToken]
    [RequestSizeLimit(10 * 1024 * 1024)]
    [Authorize(Roles = UserSeeder.RolAdmin)]
    public async Task<IActionResult> Alta(AltaViewModel modelo, CancellationToken ct = default)
    {
        // Primero el ModelState, después convertir el modelo y tocar el disco: un formulario
        // a medias vuelve a la vista con sus avisos y no deja nada a medias en el catálogo.
        // Con JavaScript desactivado esta es la única validación, y basta.
        if (!ModelState.IsValid)
        {
<<<<<<< HEAD
=======
            await LoadFormOptionsAsync(modelo, ct);
>>>>>>> dev
            return View(modelo);
        }

        var funko = modelo.ToEntity();

        // La imagen la guarda el servicio de almacenamiento: valida tipo, tamaño y firma,
        // y decide el nombre. Si rechaza el fichero, el formulario vuelve con el motivo.
        if (modelo.ImagenFile is not null)
        {
            var resultado = await almacenamiento.SaveAsync(modelo.ImagenFile, ct);

            if (!resultado.Ok)
            {
                ModelState.AddModelError(nameof(modelo.ImagenFile), resultado.Mensaje!);
<<<<<<< HEAD
=======
                await LoadFormOptionsAsync(modelo, ct);
>>>>>>> dev
                return View(modelo);
            }

            funko.Imagen = resultado.Ruta;
        }

<<<<<<< HEAD
        var creado = await servicio.CreateAsync(funko, ct);

        if (creado is null)
        {
            ModelState.AddModelError(nameof(modelo.Nombre), "Ya existe un Funko con ese nombre.");
=======
        var creado = await servicio.CreateFunkoAsync(funko, ct);

        if (creado is null)
        {
            ModelState.AddModelError(nameof(modelo.Nombre), "No se pudo crear el Funko. Comprueba nombre, categoría y proveedor.");
            await LoadFormOptionsAsync(modelo, ct);
>>>>>>> dev
            return View(modelo);
        }

        // Patrón PRG: el POST no pinta nada, redirige al listado y el aviso de éxito
        // viaja en TempData, que sobrevive exactamente esta petición.
        TempData["Success"] = "Funko creado correctamente.";
        logger.LogInformation("Funko {Nombre} dado de alta", creado.Nombre);
        return RedirectToAction(nameof(Index));
    }

    /// <summary>
    /// Formulario de edición precargado. Equivale a la precarga con "?editar=" de la
    /// visión Razor Pages: si el Id no existe, se redirige al listado con aviso.
    /// Zona de gestión: solo el rol Admin entra (tarea 11).
    /// </summary>
    /// <param name="id">Identificador del funko a editar (solo de la ruta).</param>
    /// <param name="ct">Token de cancelación de la petición.</param>
    /// <returns>La vista Editar con el formulario relleno, o redirect si no existe.</returns>
    [HttpGet]
    [Authorize(Roles = UserSeeder.RolAdmin)]
    public async Task<IActionResult> Editar([FromRoute] long id, CancellationToken ct = default)
    {
<<<<<<< HEAD
        var funko = await servicio.GetByIdAsync(id, ct);
=======
        var funko = await servicio.GetFunkoByIdAsync(id, ct);
>>>>>>> dev

        if (funko is null)
        {
            TempData["Error"] = "El Funko solicitado no existe";
            return RedirectToAction(nameof(Index));
        }

<<<<<<< HEAD
        return View(ToForm(funko));
=======
        var modelo = ToForm(funko);
        await LoadFormOptionsAsync(modelo, ct);
        return View(modelo);
>>>>>>> dev
    }

    /// <summary>
    /// Recibe la edición. El identificador llega dos veces: en la ruta, que es la que enlazó
    /// el catálogo y que por eso es fiable, y en el campo oculto del formulario, que lo pinta
    /// el servidor pero que el cliente puede cambiar. Los dos tienen que decir lo mismo.
    /// Zona de gestión: solo el rol Admin entra (tarea 11).
    /// </summary>
    /// <param name="id">Identificador de la ruta, el que enlazó el catálogo.</param>
    /// <param name="modelo">Formulario con el Id oculto.</param>
    /// <param name="ct">Token de cancelación de la petición.</param>
    /// <returns>Redirección al listado, o la vista Editar si hay errores.</returns>
    [HttpPost]
    [ValidateAntiForgeryToken]
    [RequestSizeLimit(10 * 1024 * 1024)]
    [Authorize(Roles = UserSeeder.RolAdmin)]
    public async Task<IActionResult> Editar([FromRoute] long id, AltaViewModel modelo, CancellationToken ct = default)
    {
<<<<<<< HEAD
        if (!ModelState.IsValid)
        {
=======
        // Comprobar primero la identidad del registro. Aunque el resto del formulario
        // esté incompleto o manipulado, nunca se debe ocultar este intento detrás de
        // errores de validación de otros campos.
        if (id != modelo.Id)
        {
            ModelState.AddModelError(string.Empty, "El Id del formulario no coincide con el de la ruta");
            await LoadFormOptionsAsync(modelo, ct);
            return View(modelo);
        }

        if (!ModelState.IsValid)
        {
            await LoadFormOptionsAsync(modelo, ct);
>>>>>>> dev
            return View(modelo);
        }

        // Alternativa A, la del ejemplo: el Id de la ruta y el del formulario tienen que ser
        // el mismo. Si alguien cambia el campo oculto con F12 para editar otro registro,
        // aquí se queda: la petición solo puede tocar lo que enlazó el catálogo.
        // El parámetro lleva [FromRoute] (UD02, 4.3.4.3) para que eso sea verdad: sin él,
        // el enlazado mira el formulario antes que la ruta y el campo Id también alimentaría
        // a id; la comprobación compararía dos valores del formulario y no serviría de nada.
<<<<<<< HEAD
        if (id != modelo.Id)
        {
            ModelState.AddModelError(string.Empty, "El Id del formulario no coincide con el de la ruta");
            return View(modelo);
        }

=======
>>>>>>> dev
        var funko = modelo.ToEntity();

        // La imagen nueva la guarda el servicio de almacenamiento; si no se sube ninguna,
        // el campo oculto del formulario trae la ruta actual y se conserva.
        if (modelo.ImagenFile is not null)
        {
            var resultado = await almacenamiento.SaveAsync(modelo.ImagenFile, ct);

            if (!resultado.Ok)
            {
                ModelState.AddModelError(nameof(modelo.ImagenFile), resultado.Mensaje!);
<<<<<<< HEAD
=======
                await LoadFormOptionsAsync(modelo, ct);
>>>>>>> dev
                return View(modelo);
            }

            funko.Imagen = resultado.Ruta;
        }

<<<<<<< HEAD
        var existente = await servicio.GetByIdAsync(id, ct);
=======
        var existente = await servicio.GetFunkoByIdAsync(id, ct);
>>>>>>> dev

        if (existente is null)
        {
            TempData["Error"] = "El Funko que intentas actualizar ya no existe.";
            return RedirectToAction(nameof(Index));
        }

<<<<<<< HEAD
        var actualizado = await servicio.UpdateAsync(id, funko, ct);
=======
        var actualizado = await servicio.UpdateFunkoAsync(id, funko, ct);
>>>>>>> dev

        if (actualizado is null)
        {
            // El único motivo que queda: el nombre ya pertenece a otro funko.
            TempData["Error"] = "Ya existe otro Funko con ese nombre.";
            return RedirectToAction(nameof(Index));
        }

        // Patrón PRG: el POST no pinta nada, redirige al listado y el aviso de éxito
        // viaja en TempData, igual que en la visión Razor Pages.
        TempData["Success"] = "Funko actualizado correctamente.";
        logger.LogInformation("Funko {Id} actualizado", id);
        return RedirectToAction(nameof(Index));
    }

    /// <summary>
    /// Da de baja un funko del catálogo (baja lógica) y redirige al listado.
    /// El token antifalsificación es obligatorio: un envío sin él responde 400 sin tocar nada.
    /// </summary>
    /// <param name="id">Identificador del funko a dar de baja.</param>
    /// <param name="ct">Token de cancelación de la petición.</param>
    /// <returns>Redirección al listado.</returns>
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = UserSeeder.RolAdmin)]
    public async Task<IActionResult> Baja(long id, CancellationToken ct = default)
    {
<<<<<<< HEAD
        var eliminado = await servicio.DeleteAsync(id, ct);
=======
        var eliminado = await servicio.DeleteFunkoAsync(id, ct);
>>>>>>> dev
        logger.LogInformation("Baja del funko {Id}: {Resultado}", id, eliminado ? "hecha" : "no existía");
        return RedirectToAction(nameof(Index));
    }

    /// <summary>
    /// Descarga de una imagen del catálogo con Content-Disposition: attachment.
    /// La ruta pública se resuelve contra wwwroot con la defensa contra rutas trucadas:
    /// si escapa del directorio de subidas, la respuesta es 404 y no se sirve nada.
    /// </summary>
    /// <param name="ruta">Ruta pública de la imagen (por ejemplo, /uploads/funkos/foto.jpg).</param>
    /// <returns>El fichero como descarga, o 404 si la ruta no es válida.</returns>
    [HttpGet]
    public IActionResult Descargar(string? ruta)
    {
        var fisica = almacenamiento.GetPhysicalPath(ruta);

        if (fisica is null)
        {
            return NotFound();
        }

        return PhysicalFile(fisica, "application/octet-stream", Path.GetFileName(ruta));
    }

    /// <summary>
    /// El catálogo en JSON: el mismo dato que el listado, para clientes que no son un
    /// navegador. Es la tercera forma de resultado de la tarea 5: vista, JSON o redirección.
    /// </summary>
    /// <param name="ct">Token de cancelación de la petición.</param>
    /// <returns>El listado en formato application/json.</returns>
    public async Task<IActionResult> Datos(CancellationToken ct = default)
    {
<<<<<<< HEAD
        var todos = await servicio.GetAllAsync(ct);
=======
        var todos = await servicio.GetAllFunkosAsync(ct);
>>>>>>> dev

        // El mismo dato que el listado: solo los funkos activos del catálogo.
        var funkos = todos.Where(f => f.Activo).ToList();

        return Json(funkos);
    }

    /// <summary>
    /// Pasa del DTO del servicio al formulario. El mapeo vive en el proyecto compartido
    /// para que las dos visiones lo hagan exactamente igual.
    /// </summary>
    /// <param name="funko">DTO devuelto por el servicio.</param>
    /// <returns>Formulario listo para la vista de edición.</returns>
<<<<<<< HEAD
    private static AltaViewModel ToForm(FunkoDto funko) =>
        new AltaViewModel().ToFormViewModel(funko);
=======
    private static AltaViewModel ToForm(FunkoDto funko) => new AltaViewModel().ToFormViewModel(funko);

    private async Task LoadFormOptionsAsync(AltaViewModel model, CancellationToken ct)
    {
        model.Categorias = await servicio.GetAllCategoriasAsync(ct);
        model.Proveedores = await servicio.GetAllProveedoresAsync(ct);
    }
>>>>>>> dev

    /// <summary>
    /// La vista de error del sistema UseExceptionHandler.
    /// </summary>
    /// <returns>La vista Error con el detalle del fallo, si lo hubo.</returns>
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public IActionResult Error()
    {
        var detalle = HttpContext.Features.Get<IExceptionHandlerPathFeature>();
        return View(new ErrorViewModel(detalle?.Path, detalle?.Error.Message));
    }
}
