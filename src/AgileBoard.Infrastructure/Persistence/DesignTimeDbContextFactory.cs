using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace AgileBoard.Infrastructure.Persistence;

/// <summary>
/// Fábrica usada por las herramientas de EF Core en tiempo de diseño
/// (<c>dotnet ef migrations</c>). No requiere conectarse a la base de datos para
/// generar migraciones; toma la cadena de conexión de una variable de entorno o
/// usa un valor local por defecto.
/// </summary>
public sealed class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<AgileBoardDbContext>
{
    public AgileBoardDbContext CreateDbContext(string[] args)
    {
        var connectionString = Environment.GetEnvironmentVariable("AGILEBOARD_CONNECTION")
            ?? "Host=localhost;Port=5432;Database=agileboard;Username=postgres;Password=postgres";

        var options = new DbContextOptionsBuilder<AgileBoardDbContext>()
            .UseNpgsql(connectionString)
            .Options;

        return new AgileBoardDbContext(options);
    }
}
