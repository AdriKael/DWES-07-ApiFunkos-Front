FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["ApiFunkosFront.Web/ApiFunkosFront.Web.csproj", "ApiFunkosFront.Web/"]
RUN dotnet restore "ApiFunkosFront.Web/ApiFunkosFront.Web.csproj"
COPY . .
WORKDIR /src/ApiFunkosFront.Web
RUN dotnet publish "ApiFunkosFront.Web.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "ApiFunkosFront.Web.dll"]
