namespace AgileBoard.Application.Contracts.Members;

/// <summary>
/// Solicitud para agregar un miembro. Se admite identificarlo por correo o por
/// identificador; si se envían ambos, prevalece el correo. Debe proporcionarse
/// al menos uno de los dos.
/// </summary>
public sealed record AddMemberRequest
{
    public Guid? UserId { get; init; }
    public string? Email { get; init; }
}
