using Microsoft.AspNetCore.Mvc.DataAnnotations;
using Microsoft.AspNetCore.ResponseCompression;
using FunkoApp.Shared.Binders;
using FunkoApp.Shared.Infrastructures;
using Microsoft.AspNetCore.Authentication.Cookies;

// ============================================================
// FunkoApp - visión Razor Pages
// .NET 10 · C# 14 · PostgreSQL + MongoDB para proveedores
//
// La capa de negocio vive en FunkoApp.Shared, igual que en los ejemplos
// de clase: modelos, datos, semilla, servicios e infraestructura.
// ============================================================

var builder = WebApplication.CreateBuilder(args);

// 1) Razor Pages. El binder de decimales no va en RazorPagesOptions (esa opción solo
//    admite convenciones de página): va en la configuración de MVC que Razor Pages usa
//    por debajo, y en la primera posición para ganar al binder de por defecto (tarea 7).
builder.Services.AddRazorPages()
    // Registra IHtmlLocalizer para las vistas Razor y la localización de DataAnnotations.
    .AddViewLocalization()
    .AddDataAnnotationsLocalization()
    .AddMvcOptions(options =>
    {
        options.ModelBinderProviders.Insert(0, new DecimalModelBinderProvider());
    });

// 2) Capa de negocio, base de datos, sesión e identidad: todo del proyecto compartido.
//    Las cookies se nombran por visión (RazorPages) porque ignoran el puerto.
builder.Services
    .AddDatabase(builder.Configuration)
    .AddServices(builder.Configuration)
    .AddPerformanceFeatures()
    .AddSessionState(".AspNetCore.Session.RazorPages")
    .AddIdentityCookies("RazorPages");

// Localización compartida: español, inglés estadounidense y japonés.
builder.Services.AddAppLocalization();
builder.Services.Configure<MvcDataAnnotationsLocalizationOptions>(opciones =>
    opciones.DataAnnotationLocalizerProvider = (_, factory) => factory.Create(typeof(FunkoApp.RazorPages.SharedResource)));

var app = builder.Build();

// 3) La base de datos se crea y se siembra aquí, no en un migrador aparte.
await app.InitializeDatabaseAsync(app.Environment.IsDevelopment());

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseResponseCompression();

// La cultura se determina antes de servir archivos y ejecutar endpoints.
app.UseAppLocalization();
app.UseStaticFiles();
app.UseRouting();

// La sesión va después del enrutador: es la que entrega la cesta a cada página.
app.UseSession();

// La identidad va después del enrutador: la cookie de acceso monta el
// ClaimsPrincipal de esta petición y la autorización decide con él si la
// página se sirve o se manda al visitante al acceso.
app.UseAuthentication();
app.UseAuthorization();

// Caché HTTP: se activa después de autenticación y autorización.
app.UsePerformanceCaching();
app.MapRazorPages();

// Endpoint JSON público compartido para comprobar Output Cache y Response Caching.
app.MapPublicCatalogEndpoint();

app.Run();
