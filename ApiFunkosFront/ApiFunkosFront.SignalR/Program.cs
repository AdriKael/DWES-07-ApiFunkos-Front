using ApiFunkosFront.SignalR.Services.Auth;
using Microsoft.AspNetCore.Authentication.Cookies;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();

builder.Services
    .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options => {
        options.LoginPath = "/Auth/Login";
        options.AccessDeniedPath = "/Auth/AccesoDenegado";
        options.Cookie.Name = "ApiFunkos.SignalR.Auth";
        options.Cookie.HttpOnly = true;
        options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
        options.Cookie.SameSite = SameSiteMode.Lax;
        options.ExpireTimeSpan = TimeSpan.FromHours(2);
        options.SlidingExpiration = false;
    });

builder.Services.AddAuthorization();

var apiBaseUrl = builder.Configuration["Api:BaseUrl"] ?? "http://localhost:5087";
if (!apiBaseUrl.EndsWith('/'))
    apiBaseUrl += "/";

builder.Services.AddHttpClient("ApiFunkos", client => {
    client.BaseAddress = new Uri(apiBaseUrl);
    client.Timeout = TimeSpan.FromSeconds(15);
});

builder.Services.AddScoped<AuthApiService>();

var app = builder.Build();

if (!app.Environment.IsDevelopment()) {
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.UseStaticFiles();

app.MapRazorPages();

// El navegador solicita el JWT a este endpoint del propio cliente.
// El token nunca se incluye en el HTML ni se guarda en localStorage.
app.MapGet("/auth/signalr-token", (HttpContext context) => {
    var token = context.User.FindFirst("access_token")?.Value;

    if (string.IsNullOrWhiteSpace(token))
        return Results.Unauthorized();

    context.Response.Headers.CacheControl = "no-store";
    context.Response.Headers.Pragma = "no-cache";

    return Results.Ok(new { accessToken = token });
}).RequireAuthorization();

app.Run();