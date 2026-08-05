using AgileBoard.Application.Abstractions.Persistence;
using AgileBoard.Application.Abstractions.Reporting;
using AgileBoard.Application.Abstractions.Security;
using AgileBoard.Application.Abstractions.Time;
using AgileBoard.Infrastructure.Persistence;
using AgileBoard.Infrastructure.Persistence.Repositories;
using AgileBoard.Infrastructure.Reporting;
using AgileBoard.Infrastructure.Security;
using AgileBoard.Infrastructure.Time;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace AgileBoard.Infrastructure;

/// <summary>
/// Registro de dependencias de la capa de infraestructura: DbContext PostgreSQL,
/// repositorios, unidad de trabajo, seguridad (hash y JWT), reloj y reportes.
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<JwtOptions>(configuration.GetSection(JwtOptions.SectionName));

        var connectionString = ResolveConnectionString(configuration);
        services.AddDbContext<AgileBoardDbContext>(options => options.UseNpgsql(connectionString));

        // Persistencia.
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IProjectRepository, ProjectRepository>();
        services.AddScoped<IProjectMemberRepository, ProjectMemberRepository>();
        services.AddScoped<IBoardColumnRepository, BoardColumnRepository>();
        services.AddScoped<IBoardTaskRepository, BoardTaskRepository>();
        services.AddScoped<IBoardRepository, BoardRepository>();

        // Seguridad y utilidades.
        services.AddSingleton<IDateTimeProvider, SystemDateTimeProvider>();
        services.AddSingleton<IPasswordHasher, Pbkdf2PasswordHasher>();
        services.AddSingleton<ITokenService, JwtTokenService>();

        // Reportes: proveedor de datos único y exportadores intercambiables (Open/Closed).
        services.AddScoped<IProjectReportDataProvider, ProjectReportDataProvider>();
        services.AddSingleton<IProjectReportExporter, PdfProjectReportExporter>();
        services.AddSingleton<IProjectReportExporter, ExcelProjectReportExporter>();
        services.AddSingleton<IProjectReportExporterResolver, ProjectReportExporterResolver>();

        return services;
    }

    private static string ResolveConnectionString(IConfiguration configuration)
    {
        return configuration.GetConnectionString("Postgres")
               ?? Environment.GetEnvironmentVariable("AGILEBOARD_CONNECTION")
               ?? throw new InvalidOperationException(
                   "No se configuró la cadena de conexión de PostgreSQL (ConnectionStrings:Postgres o AGILEBOARD_CONNECTION).");
    }
}
