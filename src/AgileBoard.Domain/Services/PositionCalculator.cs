using AgileBoard.Domain.Exceptions;

namespace AgileBoard.Domain.Services;

/// <summary>
/// Servicio de dominio puro que calcula posiciones densas y contiguas (0..n-1).
/// No depende de infraestructura, por lo que es directamente comprobable por
/// pruebas unitarias. Concentra la lógica de ordenamiento para columnas y tareas.
/// </summary>
public static class PositionCalculator
{
    /// <summary>
    /// Normaliza una secuencia de identificadores al rango denso 0..n-1
    /// respetando el orden recibido.
    /// </summary>
    public static IReadOnlyList<PositionAssignment> Normalize(IReadOnlyList<Guid> orderedIds)
    {
        ArgumentNullException.ThrowIfNull(orderedIds);

        var result = new List<PositionAssignment>(orderedIds.Count);
        for (var index = 0; index < orderedIds.Count; index++)
        {
            result.Add(new PositionAssignment(orderedIds[index], index));
        }

        return result;
    }

    /// <summary>
    /// Reordena un elemento dentro de la misma colección hacia
    /// <paramref name="targetPosition"/>. Si la posición excede el tamaño, el
    /// elemento se coloca al final. Devuelve el orden completo normalizado.
    /// </summary>
    public static IReadOnlyList<PositionAssignment> Reorder(
        IReadOnlyList<Guid> currentOrder,
        Guid movingId,
        int targetPosition)
    {
        ArgumentNullException.ThrowIfNull(currentOrder);

        if (targetPosition < 0)
        {
            throw new DomainException("La posición destino debe ser mayor o igual a cero.");
        }

        var items = currentOrder.ToList();
        if (!items.Remove(movingId))
        {
            throw new DomainException("El elemento a reordenar no pertenece a la colección.");
        }

        var index = Math.Min(targetPosition, items.Count);
        items.Insert(index, movingId);

        return Normalize(items);
    }

    /// <summary>
    /// Mueve un elemento desde la colección de origen hacia la de destino en la
    /// posición indicada. Ambas colecciones se devuelven normalizadas para que
    /// no queden huecos ni posiciones duplicadas.
    /// </summary>
    public static MoveResult MoveAcross(
        IReadOnlyList<Guid> sourceOrder,
        IReadOnlyList<Guid> targetOrder,
        Guid movingId,
        int targetPosition)
    {
        ArgumentNullException.ThrowIfNull(sourceOrder);
        ArgumentNullException.ThrowIfNull(targetOrder);

        if (targetPosition < 0)
        {
            throw new DomainException("La posición destino debe ser mayor o igual a cero.");
        }

        var source = sourceOrder.ToList();
        if (!source.Remove(movingId))
        {
            throw new DomainException("El elemento a mover no pertenece a la colección de origen.");
        }

        var target = targetOrder.ToList();
        // Salvaguarda: si por algún motivo el elemento ya figuraba en el destino,
        // se elimina antes de reinsertarlo para no duplicarlo.
        target.Remove(movingId);

        var index = Math.Min(targetPosition, target.Count);
        target.Insert(index, movingId);

        return new MoveResult(Normalize(source), Normalize(target));
    }
}
