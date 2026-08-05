using AgileBoard.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace AgileBoard.Infrastructure.Persistence.Seed;

/// <summary>
/// Datos semilla aplicados mediante migración (HasData). Los usuarios de desarrollo
/// se insertan con contraseñas ya hasheadas (PBKDF2). Los hashes son deterministas
/// (la sal va embebida en la cadena), por lo que no generan diferencias de modelo.
/// Las contraseñas en texto plano se documentan solo en el README como credenciales
/// de desarrollo; nunca se almacenan en la base de datos.
/// </summary>
public static class SeedData
{
    public static readonly Guid AdminUserId = new("11111111-1111-1111-1111-111111111111");
    public static readonly Guid MemberUserId = new("22222222-2222-2222-2222-222222222222");

    public static readonly DateTime SeedTimestamp = new(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc);

    // Hash PBKDF2 de "Admin123*" (formato v1.iterations.saltBase64.subkeyBase64).
    private const string AdminPasswordHash = "v1.100000.NOccs7Y0yrltBFPD6mXobQ==.WSw2Sk916tdgUS5neEBR7GwZKa01QK0bs3Jg+QLSrmg=";

    // Hash PBKDF2 de "Member123*".
    private const string MemberPasswordHash = "v1.100000.V96m/NRPBmpgpVfGfggHEw==.udt57ZTQGywgxr/TlOnwTLj1fNGfN5k3qqM1QYOdUGE=";

    public static void Apply(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>().HasData(
            new
            {
                Id = AdminUserId,
                Name = "Administrador",
                Email = "admin@agileboard.local",
                NormalizedEmail = "ADMIN@AGILEBOARD.LOCAL",
                PasswordHash = AdminPasswordHash,
                CreatedAt = SeedTimestamp,
                UpdatedAt = SeedTimestamp,
                IsActive = true
            },
            new
            {
                Id = MemberUserId,
                Name = "Miembro",
                Email = "member@agileboard.local",
                NormalizedEmail = "MEMBER@AGILEBOARD.LOCAL",
                PasswordHash = MemberPasswordHash,
                CreatedAt = SeedTimestamp,
                UpdatedAt = SeedTimestamp,
                IsActive = true
            });
    }
}
