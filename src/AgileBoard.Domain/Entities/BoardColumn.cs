using AgileBoard.Domain.Exceptions;

namespace AgileBoard.Domain.Entities;

/// <summary>
/// Columna del tablero Kanban. Se llama <c>BoardColumn</c> (no <c>Column</c>)
/// para evitar conflictos conceptuales con las columnas de base de datos.
/// La posición es relativa al proyecto y nunca negativa.
/// </summary>
public sealed class BoardColumn
{
    public const int MaxNameLength = 100;

    public Guid Id { get; private set; }
    public string Name { get; private set; } = null!;
    public int Position { get; private set; }
    public Guid ProjectId { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime UpdatedAt { get; private set; }

    // Constructor requerido por EF Core.
    private BoardColumn()
    {
    }

    private BoardColumn(Guid id, Guid projectId, string name, int position, DateTime now)
    {
        Id = id;
        ProjectId = projectId;
        Name = name;
        Position = position;
        CreatedAt = now;
        UpdatedAt = now;
    }

    public static BoardColumn Create(Guid projectId, string name, int position, DateTime now)
    {
        if (projectId == Guid.Empty)
        {
            throw new DomainException("La columna debe pertenecer a un proyecto.");
        }

        ValidateName(name);
        ValidatePosition(position);

        return new BoardColumn(Guid.NewGuid(), projectId, name.Trim(), position, now);
    }

    public void Rename(string name, DateTime now)
    {
        ValidateName(name);
        Name = name.Trim();
        UpdatedAt = now;
    }

    /// <summary>Reubica la columna en una nueva posición (≥ 0).</summary>
    public void MoveTo(int position, DateTime now)
    {
        ValidatePosition(position);
        Position = position;
        UpdatedAt = now;
    }

    private static void ValidateName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new DomainException("El nombre de la columna es obligatorio.");
        }

        if (name.Trim().Length > MaxNameLength)
        {
            throw new DomainException($"El nombre de la columna no puede superar los {MaxNameLength} caracteres.");
        }
    }

    private static void ValidatePosition(int position)
    {
        if (position < 0)
        {
            throw new DomainException("La posición de la columna debe ser mayor o igual a cero.");
        }
    }
}
