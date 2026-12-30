# Built by the "agency" and published to Azure Container Registry.
# Build:  docker build --build-arg CATALOG_VERSION=1.0.0 -t caldova-catalog:1.0.0 .
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY Caldova.Catalog.csproj .
RUN dotnet restore
COPY . .
RUN dotnet publish -c Release -o /app --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
ARG CATALOG_VERSION=1.0.0
ENV CATALOG_VERSION=${CATALOG_VERSION} \
    ASPNETCORE_HTTP_PORTS=8080
WORKDIR /app
COPY --from=build /app .
EXPOSE 8080
USER $APP_UID
ENTRYPOINT ["dotnet", "Caldova.Catalog.dll"]
