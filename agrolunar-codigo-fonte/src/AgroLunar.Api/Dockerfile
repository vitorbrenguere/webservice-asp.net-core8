# syntax=docker/dockerfile:1
# Build a partir da RAIZ da solution (o Directory.Build.props de lá define o TargetFramework):
#   docker build -f src/AgroLunar.Api/Dockerfile -t agrolunar-api .

# ---------- Etapa 1: build/publish com o SDK ----------
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copia só o necessário para o restore primeiro: aproveita o cache de camadas do Docker.
COPY Directory.Build.props ./
COPY src/AgroLunar.Api/AgroLunar.Api.csproj src/AgroLunar.Api/
RUN dotnet restore src/AgroLunar.Api/AgroLunar.Api.csproj

COPY src/AgroLunar.Api/ src/AgroLunar.Api/
RUN dotnet publish src/AgroLunar.Api/AgroLunar.Api.csproj -c Release -o /app/publish --no-restore -p:UseAppHost=false

# ---------- Etapa 2: runtime enxuto (sem SDK) ----------
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app

# Pasta do banco SQLite, gravável pelo usuário sem privilégios da imagem ($APP_UID).
RUN mkdir -p /app/data && chown -R $APP_UID /app/data

COPY --from=build /app/publish .

ENV ASPNETCORE_ENVIRONMENT=Production \
    ASPNETCORE_HTTP_PORTS=8080 \
    ConnectionStrings__DefaultConnection="Data Source=/app/data/agrolunar.db"

EXPOSE 8080
VOLUME ["/app/data"]

# Não roda como root.
USER $APP_UID

ENTRYPOINT ["dotnet", "AgroLunar.Api.dll"]
