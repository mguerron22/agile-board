using AgileBoard.Domain.Enums;
using AgileBoard.Domain.Exceptions;

namespace AgileBoard.Domain.Entities;

/// <summary>
/// Tarea del tablero Kanban. Se llama <c>BoardTask</c> (no <c>Task</c>) para
/// evitar conflictos con <see cref="System.Threading.Tasks.Task"/>.
/// La posición es relativa a la columna que la contiene.
/// </summary>
public sealed class BoardTask
{
    public const int MaxTitleLength = 200;
    public const int MaxDescriptionLength = 2000;

    public Guid Id { get; private set; }
    public string Title { get; private set; } = null!;
    public string? Description { get; private set; }
    public TaskPriority Priority { get; private set; }
    public Guid? AssigneeUserId { get; private set; }
    public Guid BoardColumnId { get; private set; }
    public int Position { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime UpdatedAt { get; private set; }

    // Constructor requerido por EF Core.
    private BoardTask()
    {
    }

    private BoardTask(
        Guid id,
        Guid boardColumnId,
        string title,
        string? description,
        TaskPriority priority,
        Guid? assigneeUserId,
        int position,
        DateTime now)
    {
        Id = id;
        BoardColumnId = boardColumnId;
        Title = title;
        Description = description;
        Priority = priority;
        AssigneeUserId = assigneeUserId;
        Position = position;
        CreatedAt = now;
        UpdatedAt = now;
    }

    public static BoardTask Create(
        Guid boardColumnId,
        string title,
        string? description,
        TaskPriority priority,
        Guid? assigneeUserId,
        int position,
        DateTime now)
    {
        if (boardColumnId == Guid.Empty)
        {
            throw new DomainException("La tarea debe pertenecer a una columna.");
        }

        ValidateTitle(title);
        ValidateDescription(description);
        ValidatePosition(position);

        return new BoardTask(
            Guid.NewGuid(),
            boardColumnId,
            title.Trim(),
            NormalizeDescription(description),
            priority,
            assigneeUserId,
            position,
            now);
    }

    public void UpdateDetails(string title, string? description, TaskPriority priority, DateTime now)
    {
        ValidateTitle(title);
        ValidateDescription(description);

        Title = title.Trim();
        Description = NormalizeDescription(description);
        Priority = priority;
        UpdatedAt = now;
    }

    /// <summary>Asigna o desasigna (null) la tarea a un usuario.</summary>
    public void AssignTo(Guid? assigneeUserId, DateTime now)
    {
        AssigneeUserId = assigneeUserId;
        UpdatedAt = now;
    }

    /// <summary>
    /// Mueve la tarea a una columna y posición destino. La coherencia de que la
    /// columna pertenezca al mismo proyecto se valida en la capa de aplicación,
    /// que dispone del contexto necesario.
    /// </summary>
    public void MoveTo(Guid boardColumnId, int position, DateTime now)
    {
        if (boardColumnId == Guid.Empty)
        {
            throw new DomainException("La columna destino es obligatoria.");
        }

        ValidatePosition(position);

        BoardColumnId = boardColumnId;
        Position = position;
        UpdatedAt = now;
    }

    /// <summary>Ajusta únicamente la posición dentro de la columna actual.</summary>
    public void SetPosition(int position, DateTime now)
    {
        ValidatePosition(position);
        Position = position;
        UpdatedAt = now;
    }

    private static void ValidateTitle(string title)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new DomainException("El título de la tarea es obligatorio.");
        }

        if (title.Trim().Length > MaxTitleLength)
        {
            throw new DomainException($"El título de la tarea no puede superar los {MaxTitleLength} caracteres.");
        }
    }

    private static void ValidateDescription(string? description)
    {
        if (description is not null && description.Trim().Length > MaxDescriptionLength)
        {
            throw new DomainException($"La descripción no puede superar los {MaxDescriptionLength} caracteres.");
        }
    }

    private static void ValidatePosition(int position)
    {
        if (position < 0)
        {
            throw new DomainException("La posición de la tarea debe ser mayor o igual a cero.");
        }
    }

    private static string? NormalizeDescription(string? description)
        => string.IsNullOrWhiteSpace(description) ? null : description.Trim();
}
