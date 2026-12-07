using FunkoApp.Shared.Binders;
using FunkoApp.Shared.Infrastructures;

// ============================================================
// FunkoApp - visión MVC
// .NET 10 · C# 14 · EF Core InMemory · sin servicios externos
//
// Cambia el motor de vista, no el negocio: Models, Dtos, Mappers,
// Data, Services e Infrastructures viven en FunkoApp.Shared.
// Lo nuevo es Controllers/ y Views/.
// ============================================================

var builder = WebApplication.CreateBuilder(args);

// 1) MVC: controladores + vistas. En Razor Pages era AddRazorPages().
//    Esto registra el enrutado por convención (controller/action/id),
//    la localización de vistas y los Tag Helpers del SDK.
builder.Services.AddControllersWithViews(options =>
{
    // El binder de decimales se registra en la primera posición para que gane al
    // de por defecto: el precio con punto decimal se lee con cultura invariable (tarea 7).
    options.ModelBinderProviders.Insert(0, new DecimalModelBinderProvider());
});

// 2) Capa de negocio, base de datos, sesión e identidad: todo del proyecto compartido.
//    Las cookies se nombran por visión (MVC) porque ignoran el puerto.
builder.Services
    .AddDatabase()
    .AddServices()
    .AddSessionState(".AspNetCore.Session.Mvc")
    .AddIdentityCookies("MVC");

var app = builder.Build();

// 3) La base de datos se crea y se siembra aquí, no en un migrador aparte.
await app.InitializeDatabaseAsync(app.Environment.IsDevelopment());

if (!app.Environment.IsDevelopment())
{
    // La vista de error vive en Views/Shared/Error.cshtml y se sirve desde Funkos/Error.
    // En Development un error sin controlar muestra la página del desarrollador.
    app.UseExceptionHandler("/Funkos/Error");
    app.UseHsts();
}

app.UseStaticFiles();
app.UseRouting();

// La sesión va después del enrutador: es la que entrega la cesta a cada página.
app.UseSession();

// La identidad va después del enrutador: la cookie de acceso monta el
// ClaimsPrincipal de esta petición y la autorización decide con él si la
// página se sirve o se manda al visitante al acceso.
app.UseAuthentication();
app.UseAuthorization();

// Ruta por convención: Index, Alta, Datos y Error responden aquí.
// Detalle no: su acción lleva [HttpGet("funkos/{id:int}")] y solo escucha ahí.
app.MapControllerRoute(
    name: "porDefecto",
    pattern: "{controller=Funkos}/{action=Index}/{id?}");

app.Run();
