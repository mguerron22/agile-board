using AgileBoard.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AgileBoard.Infrastructure.Persistence.Configurations;

public sealed class BoardColumnConfiguration : IEntityTypeConfiguration<BoardColumn>
{
    public void Configure(EntityTypeBuilder<BoardColumn> builder)
    {
        builder.ToTable("BoardColumns");

        builder.HasKey(c => c.Id);

        builder.Property(c => c.Name)
            .IsRequired()
            .HasMaxLength(BoardColumn.MaxNameLength);

        builder.Property(c => c.Position).IsRequired();
        builder.Property(c => c.ProjectId).IsRequired();
        builder.Property(c => c.CreatedAt).IsRequired();
        builder.Property(c => c.UpdatedAt).IsRequired();

        builder.HasOne<Project>()
            .WithMany(p => p.Columns)
            .HasForeignKey(c => c.ProjectId)
            .OnDelete(DeleteBehavior.Cascade);

        // Índice estructural de ordenamiento: columnas por proyecto y posición.
        builder.HasIndex(c => new { c.ProjectId, c.Position })
            .HasDatabaseName("IX_BoardColumns_ProjectId_Position");

        builder.UseXminConcurrencyToken();
    }
}
