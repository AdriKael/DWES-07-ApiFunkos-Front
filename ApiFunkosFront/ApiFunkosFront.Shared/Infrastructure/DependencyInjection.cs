using System.Text;
using ApiFunkosFront.Common.Configuration;
using ApiFunkosFront.GraphQL.Queries;
using ApiFunkosFront.Infrastructure.Persistence;
using ApiFunkosFront.Repositories.Implementations;
using ApiFunkosFront.Repositories.Interfaces;
using ApiFunkosFront.Services;
using ApiFunkosFront.Services.Implementations;
using ApiFunkosFront.Services.Interfaces;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.IdentityModel.Tokens;

namespace ApiFunkosFront.Infrastructure;

public static class DependencyInjection {
    public static IServiceCollection AddApplicationServices(this IServiceCollection services,
        IConfiguration configuration, IWebHostEnvironment environment) {
        services.AddPersistence(configuration);

        services.AddEmail(environment);

        // Documentacion Swagger/OpenAPI y politica de CORS (punto 24 del tema).
        services.AddSwagger();

        services.AddCorsPolicy(configuration, environment.IsDevelopment());

        // Configuracion SMTP tipada (patron IOptions del tema 21): seccion "Smtp".
        services.Configure<SmtpSettings>(configuration.GetSection("Smtp"));

        var jwtKey = configuration["Jwt:Key"]
                     ?? throw new InvalidOperationException("No se ha configurado la clave JWT.");

        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options => {
                options.TokenValidationParameters = new TokenValidationParameters {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = configuration["Jwt:Issuer"],
                    ValidAudience = configuration["Jwt:Audience"],
                    IssuerSigningKey = new SymmetricSecurityKey(
                        Encoding.UTF8.GetBytes(jwtKey))
                };

                options.Events = new JwtBearerEvents {
                    OnMessageReceived = context => {
                        var accessToken = context.Request.Query["access_token"];
                        var path = context.HttpContext.Request.Path;
                        if (!string.IsNullOrEmpty(accessToken) && path.StartsWithSegments("/hubs/funkos"))
                            context.Token = accessToken;
                        return Task.CompletedTask;
                    }
                };
            });

        services.AddAuthorization();

        services.AddGraphQLServer()
            .AddAuthorization()
            .AddQueryType<Query>();

        services.AddSignalR();

        services.AddScoped<ICategoriaRepository, CategoriaRepository>();

        services.AddScoped<ICategoriaService, CategoriaService>();

        services.AddScoped<IProveedorRepository, ProveedorRepository>();

        services.AddScoped<IProveedorService, ProveedorService>();

        services.AddScoped<IFunkoRepository, FunkoRepository>();

        services.AddScoped<IFunkoService, FunkoService>();

        services.AddScoped<ICatalogoService, CatalogoService>();

        services.AddScoped<IAuthService, AuthService>();

        services.AddScoped<IStorageService, FileSystemStorageService>();

        return services;
    }
}