using AgileBoard.Domain.Entities;
using AgileBoard.Infrastructure.Persistence.Configurations;
using Microsoft.EntityFrameworkCore;

namespace AgileBoard.Infrastructure.Persistence;

/// <summary>
/// Contexto de Entity Framework Core sobre PostgreSQL. La configuración de cada
/// entidad vive en su clase <c>IEntityTypeConfiguration</c>. El modelo se construyó
/// de forma incremental a través de migraciones sucesivas.
/// </summary>
public sealed class AgileBoardDbContext : DbContext
{
    public AgileBoardDbContext(DbContextOptions<AgileBoardDbContext> options)
        : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfiguration(new UserConfiguration());
        modelBuilder.ApplyConfiguration(new ProjectConfiguration());
        modelBuilder.ApplyConfiguration(new ProjectMemberConfiguration());
        modelBuilder.ApplyConfiguration(new BoardColumnConfiguration());
        modelBuilder.ApplyConfiguration(new BoardTaskConfiguration());

        modelBuilder.Entity<Project>()
            .Navigation(p => p.Members)
            .UsePropertyAccessMode(PropertyAccessMode.Field);

        modelBuilder.Entity<Project>()
            .Navigation(p => p.Columns)
            .UsePropertyAccessMode(PropertyAccessMode.Field);

        ConfigureQueryIndexes(modelBuilder);

        Seed.SeedData.Apply(modelBuilder);
    }

    /// <summary>
    /// Índices orientados a consulta (no estructurales), agregados en una migración
    /// dedicada: búsqueda parcial de proyectos por nombre y filtro de tareas por prioridad.
    /// </summary>
    private static void ConfigureQueryIndexes(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Project>()
            .HasIndex(p => p.Name)
            .HasDatabaseName("IX_Projects_Name");

        modelBuilder.Entity<BoardTask>()
            .HasIndex(t => t.Priority)
            .HasDatabaseName("IX_BoardTasks_Priority");
    }
}
