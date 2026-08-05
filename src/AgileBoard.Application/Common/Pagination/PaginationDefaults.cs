namespace AgileBoard.Application.Common.Pagination;

/// <summary>
/// Límites de paginación aplicados en el servidor para evitar consultas que
/// devuelvan volúmenes de datos excesivos.
/// </summary>
public static class PaginationDefaults
{
    public const int DefaultPageNumber = 1;
    public const int DefaultPageSize = 10;
    public const int MaxPageSize = 50;

    /// <summary>Normaliza el número de página a un valor mínimo de 1.</summary>
    public static int NormalizePageNumber(int pageNumber)
        => pageNumber < 1 ? DefaultPageNumber : pageNumber;

    /// <summary>Normaliza el tamaño de página al rango [1, <see cref="MaxPageSize"/>].</summary>
    public static int NormalizePageSize(int pageSize)
    {
        if (pageSize < 1)
        {
            return DefaultPageSize;
        }

        return pageSize > MaxPageSize ? MaxPageSize : pageSize;
    }
}
