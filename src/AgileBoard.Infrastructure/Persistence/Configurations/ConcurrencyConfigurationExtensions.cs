using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AgileBoard.Infrastructure.Persistence.Configurations;

/// <summary>
/// Configura la columna de sistema <c>xmin</c> de PostgreSQL como token de
/// concurrencia optimista. Es el reemplazo recomendado del método obsoleto
/// <c>UseXminAsConcurrencyToken()</c>: Npgsql reconoce la columna <c>xmin</c> como
/// columna de sistema y no la incluye en el DDL de las migraciones.
/// </summary>
internal static class ConcurrencyConfigurationExtensions
{
    public static void UseXminConcurrencyToken<TEntity>(this EntityTypeBuilder<TEntity> builder)
        where TEntity : class
    {
        builder.Property<uint>("xmin")
            .HasColumnName("xmin")
            .HasColumnType("xid")
            .ValueGeneratedOnAddOrUpdate()
            .IsConcurrencyToken();
    }
}
