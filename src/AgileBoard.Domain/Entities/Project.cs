using AgileBoard.Domain.Enums;
using AgileBoard.Domain.Exceptions;

namespace AgileBoard.Domain.Entities;

/// <summary>
/// Proyecto Scrum. Raíz del agregado que administra a sus miembros.
/// Reglas: nombre obligatorio, la fecha esperada de fin no puede ser anterior
/// al inicio, el propietario es siempre miembro y no puede ser removido.
/// </summary>
public sealed class Project
{
    public const int MaxNameLength = 200;
    public const int MaxDescriptionLength = 2000;

    private readonly List<ProjectMember> _members = new();
    private readonly List<BoardColumn> _columns = new();

    public Guid Id { get; private set; }
    public string Name { get; private set; } = null!;
    public string? Description { get; private set; }
    public DateOnly StartDate { get; private set; }
    public DateOnly? ExpectedEndDate { get; private set; }
    public ProjectStatus Status { get; private set; }
    public Guid OwnerUserId { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime UpdatedAt { get; private set; }

    public IReadOnlyCollection<ProjectMember> Members => _members.AsReadOnly();
    public IReadOnlyCollection<BoardColumn> Columns => _columns.AsReadOnly();

    // Constructor requerido por EF Core.
    private Project()
    {
    }

    private Project(
        Guid id,
        string name,
        string? description,
        DateOnly startDate,
        DateOnly? expectedEndDate,
        ProjectStatus status,
        Guid ownerUserId,
        DateTime now)
    {
        Id = id;
        Name = name;
        Description = description;
        StartDate = startDate;
        ExpectedEndDate = expectedEndDate;
        Status = status;
        OwnerUserId = ownerUserId;
        CreatedAt = now;
        UpdatedAt = now;
    }

    /// <summary>
    /// Crea un proyecto en estado <see cref="ProjectStatus.Planning"/> y agrega
    /// automáticamente al propietario como miembro con rol Owner.
    /// </summary>
    public static Project Create(
        string name,
        string? description,
        DateOnly startDate,
        DateOnly? expectedEndDate,
        Guid ownerUserId,
        DateTime now)
    {
        ValidateName(name);
        ValidateDescription(description);
        ValidateDates(startDate, expectedEndDate);

        if (ownerUserId == Guid.Empty)
        {
            throw new DomainException("El proyecto debe tener un propietario.");
        }

        var project = new Project(
            Guid.NewGuid(),
            name.Trim(),
            NormalizeDescription(description),
            startDate,
            expectedEndDate,
            ProjectStatus.Planning,
            ownerUserId,
            now);

        project._members.Add(ProjectMember.CreateOwner(project.Id, ownerUserId, now));

        return project;
    }

    /// <summary>Actualiza los datos editables del proyecto y su estado.</summary>
    public void Update(
        string name,
        string? description,
        DateOnly startDate,
        DateOnly? expectedEndDate,
        ProjectStatus status,
        DateTime now)
    {
        ValidateName(name);
        ValidateDescription(description);
        ValidateDates(startDate, expectedEndDate);

        Name = name.Trim();
        Description = NormalizeDescription(description);
        StartDate = startDate;
        ExpectedEndDate = expectedEndDate;
        Status = status;
        UpdatedAt = now;
    }

    /// <summary>
    /// Agrega un miembro con rol Member. Impide duplicados en el agregado.
    /// El agregado debe cargarse con sus miembros para respetar esta invariante.
    /// </summary>
    public ProjectMember AddMember(Guid userId, DateTime now)
    {
        if (userId == Guid.Empty)
        {
            throw new DomainException("El identificador del usuario es obligatorio.");
        }

        if (_members.Any(m => m.UserId == userId))
        {
            throw new DomainException("El usuario ya es miembro del proyecto.");
        }

        var member = ProjectMember.Create(Id, userId, ProjectRole.Member, now);
        _members.Add(member);
        UpdatedAt = now;
        return member;
    }

    /// <summary>Remueve un miembro. No permite remover al propietario.</summary>
    public void RemoveMember(Guid userId, DateTime now)
    {
        if (userId == OwnerUserId)
        {
            throw new DomainException("No se puede eliminar al propietario del proyecto.");
        }

        var member = _members.FirstOrDefault(m => m.UserId == userId)
                     ?? throw new DomainException("El usuario no es miembro del proyecto.");

        _members.Remove(member);
        UpdatedAt = now;
    }

    public bool HasMember(Guid userId) => _members.Any(m => m.UserId == userId);

    public bool IsOwner(Guid userId) => OwnerUserId == userId;

    private static void ValidateName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new DomainException("El nombre del proyecto es obligatorio.");
        }

        if (name.Trim().Length > MaxNameLength)
        {
            throw new DomainException($"El nombre del proyecto no puede superar los {MaxNameLength} caracteres.");
        }
    }

    private static void ValidateDescription(string? description)
    {
        if (description is not null && description.Trim().Length > MaxDescriptionLength)
        {
            throw new DomainException($"La descripción no puede superar los {MaxDescriptionLength} caracteres.");
        }
    }

    private static void ValidateDates(DateOnly startDate, DateOnly? expectedEndDate)
    {
        if (expectedEndDate.HasValue && expectedEndDate.Value < startDate)
        {
            throw new DomainException("La fecha esperada de finalización no puede ser anterior a la fecha de inicio.");
        }
    }

    private static string? NormalizeDescription(string? description)
        => string.IsNullOrWhiteSpace(description) ? null : description.Trim();
}
