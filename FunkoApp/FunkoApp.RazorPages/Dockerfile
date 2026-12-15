# Etapa 1: compilar (tiene el kit completo)
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Primero los .csproj, para que la caché de Docker no vuelva a hacer el restore en cada
# cambio de código. El proyecto de la visión depende del compartido, así que entran los dos.
COPY ["FunkoApp.Shared/FunkoApp.Shared.csproj", "FunkoApp.Shared/"]
COPY ["FunkoApp.RazorPages/FunkoApp.RazorPages.csproj", "FunkoApp.RazorPages/"]
RUN dotnet restore "FunkoApp.RazorPages/FunkoApp.RazorPages.csproj"

COPY . .
RUN dotnet publish "FunkoApp.RazorPages/FunkoApp.RazorPages.csproj" -c Release -o /app/publish

# Etapa 2: ejecutar (solo lo necesario para correr: sin SDK, sin fuentes)
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS ejecucion
WORKDIR /app
COPY --from=build /app/publish .
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080
ENTRYPOINT ["dotnet", "FunkoApp.RazorPages.dll"]
