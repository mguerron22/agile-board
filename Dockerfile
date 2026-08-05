# --- Etapa de compilación ---
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copia de la configuración compartida y los .csproj para cachear el restore.
COPY Directory.Build.props ./
COPY src/AgileBoard.Domain/AgileBoard.Domain.csproj src/AgileBoard.Domain/
COPY src/AgileBoard.Application/AgileBoard.Application.csproj src/AgileBoard.Application/
COPY src/AgileBoard.Infrastructure/AgileBoard.Infrastructure.csproj src/AgileBoard.Infrastructure/
COPY src/AgileBoard.Api/AgileBoard.Api.csproj src/AgileBoard.Api/

RUN dotnet restore src/AgileBoard.Api/AgileBoard.Api.csproj

# Copia del resto del código fuente y publicación.
COPY src/ src/
RUN dotnet publish src/AgileBoard.Api/AgileBoard.Api.csproj -c Release -o /app/publish /p:UseAppHost=false

# --- Etapa de ejecución ---
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish ./

EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080

ENTRYPOINT ["dotnet", "AgileBoard.Api.dll"]
