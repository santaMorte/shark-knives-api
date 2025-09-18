# ===== build =====
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# Copia tudo do repo
COPY . .

# Vai para a pasta do projeto da API
WORKDIR /src/KnifeCatalog.Api

# Restaura e publica
RUN dotnet restore
RUN dotnet publish -c Release -o /app/publish

# ===== runtime =====
FROM mcr.microsoft.com/dotnet/aspnet:9.0
WORKDIR /app

# Copia o publicado
COPY --from=build /app/publish .

# O Render seta HTTP_PORTS/PORT; o ASP.NET já respeita.
# Expor é opcional, mas ajuda localmente.
EXPOSE 8080 10000

ENTRYPOINT ["dotnet", "KnifeCatalog.Api.dll"]
