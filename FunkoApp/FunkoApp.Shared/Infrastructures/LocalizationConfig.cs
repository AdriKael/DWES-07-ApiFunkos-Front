using System.Globalization;
using Microsoft.AspNetCore.Localization;

namespace FunkoApp.Shared.Infrastructures;

/// <summary>Configuración compartida de localización para las dos visiones.</summary>
public static class LocalizationConfig
{
    /// <summary>Registra localizadores y culturas admitidas por la aplicación.</summary>
    public static IServiceCollection AddAppLocalization(this IServiceCollection services)
    {
        services.AddLocalization();
        services.Configure<RequestLocalizationOptions>(opciones =>
        {
            var culturas = new[]
            {
                new CultureInfo("es-ES"),
                new CultureInfo("en-US"),
                new CultureInfo("ja-JP")
            };

            opciones.DefaultRequestCulture = new RequestCulture("es-ES");
            opciones.SupportedCultures = culturas;
            opciones.SupportedUICultures = culturas;
            opciones.ApplyCurrentCultureToResponseHeaders = true;

            // La query lang tiene prioridad; después se consulta la cookie y
            // finalmente la preferencia lingüística enviada por el navegador.
            opciones.RequestCultureProviders = new List<IRequestCultureProvider>
            {
                new QueryStringRequestCultureProvider
                {
                    QueryStringKey = "lang",
                    UIQueryStringKey = "lang"
                },
                new CookieRequestCultureProvider(),
                new AcceptLanguageHeaderRequestCultureProvider()
            };
        });
        return services;
    }

    /// <summary>Activa la cultura de cada petición antes del enrutamiento.</summary>
    public static IApplicationBuilder UseAppLocalization(this IApplicationBuilder app)
    {
        app.UseRequestLocalization();
        return app;
    }
}
