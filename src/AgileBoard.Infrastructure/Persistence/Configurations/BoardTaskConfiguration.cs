using AgileBoard.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AgileBoard.Infrastructure.Persistence.Configurations;

public sealed class BoardTaskConfiguration : IEntityTypeConfiguration<BoardTask>
{
    public void Configure(EntityTypeBuilder<BoardTask> builder)
    {
        builder.ToTable("BoardTasks");

        builder.HasKey(t => t.Id);

        builder.Property(t => t.Title)
            .IsRequired()
            .HasMaxLength(BoardTask.MaxTitleLength);

        builder.Property(t => t.Description)
            .HasMaxLength(BoardTask.MaxDescriptionLength);

        builder.Property(t => t.Priority)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(20);

        builder.Property(t => t.AssigneeUserId);
        builder.Property(t => t.BoardColumnId).IsRequired();
        builder.Property(t => t.Position).IsRequired();
        builder.Property(t => t.CreatedAt).IsRequired();
        builder.Property(t => t.UpdatedAt).IsRequired();

        // La tarea pertenece a una columna. En cascada al eliminar el proyecto (que
        // elimina sus columnas). La regla "no eliminar columna con tareas" se aplica
        // de forma transaccional en la capa de aplicación.
        builder.HasOne<BoardColumn>()
            .WithMany()
            .HasForeignKey(t => t.BoardColumnId)
            .OnDelete(DeleteBehavior.Cascade);

        // Responsable opcional. Borrado restrictivo respecto al usuario.
        builder.HasOne<User>()
            .WithMany()
            .HasForeignKey(t => t.AssigneeUserId)
            .OnDelete(DeleteBehavior.Restrict);

        // Índice estructural de ordenamiento: tareas por columna y posición.
        builder.HasIndex(t => new { t.BoardColumnId, t.Position })
            .HasDatabaseName("IX_BoardTasks_BoardColumnId_Position");

        // Token de concurrencia optimista (xmin) para movimientos simultáneos.
        builder.UseXminConcurrencyToken();
    }
}
