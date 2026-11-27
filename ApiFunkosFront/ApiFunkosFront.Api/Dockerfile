FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base

USER root
RUN apt-get update \
    && apt-get install -y --no-install-recommends libgssapi-krb5-2 \
    && rm -rf /var/lib/apt/lists/* \
    && mkdir -p /home/app/.aspnet/DataProtection-Keys \
    && chown -R "$APP_UID":"$APP_UID" /home/app/.aspnet

USER $APP_UID
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["ApiFunkosFront.Api/ApiFunkosFront.Api.csproj", "ApiFunkosFront.Api/"]
COPY ["ApiFunkosFront.Shared/ApiFunkosFront.Shared.csproj", "ApiFunkosFront.Shared/"]
RUN dotnet restore "ApiFunkosFront.Api/ApiFunkosFront.Api.csproj"
COPY . .
WORKDIR "/src/ApiFunkosFront.Api"
RUN dotnet build "./ApiFunkosFront.Api.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./ApiFunkosFront.Api.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "ApiFunkosFront.Api.dll"]
