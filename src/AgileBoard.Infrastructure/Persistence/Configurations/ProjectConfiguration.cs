using AgileBoard.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AgileBoard.Infrastructure.Persistence.Configurations;

public sealed class ProjectConfiguration : IEntityTypeConfiguration<Project>
{
    public void Configure(EntityTypeBuilder<Project> builder)
    {
        builder.ToTable("Projects");

        builder.HasKey(p => p.Id);

        builder.Property(p => p.Name)
            .IsRequired()
            .HasMaxLength(Project.MaxNameLength);

        builder.Property(p => p.Description)
            .HasMaxLength(Project.MaxDescriptionLength);

        builder.Property(p => p.StartDate).IsRequired();
        builder.Property(p => p.ExpectedEndDate);

        builder.Property(p => p.Status)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(20);

        builder.Property(p => p.OwnerUserId).IsRequired();
        builder.Property(p => p.CreatedAt).IsRequired();
        builder.Property(p => p.UpdatedAt).IsRequired();

        // Propietario: relación con User mediante OwnerUserId. Borrado restrictivo:
        // no se elimina un usuario que sea propietario de proyectos.
        builder.HasOne<User>()
            .WithMany()
            .HasForeignKey(p => p.OwnerUserId)
            .OnDelete(DeleteBehavior.Restrict);

        // Token de concurrencia optimista nativo de PostgreSQL (columna de sistema xmin).
        builder.UseXminConcurrencyToken();
    }
}
