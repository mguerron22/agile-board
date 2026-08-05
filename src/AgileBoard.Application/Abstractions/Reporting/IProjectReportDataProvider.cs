using AgileBoard.Application.Common.Filtering;
using AgileBoard.Application.Contracts.Reports;

namespace AgileBoard.Application.Abstractions.Reporting;

/// <summary>
/// Proveedor de datos del reporte. Construye el <see cref="ProjectReportDto"/> a
/// partir de una única consulta, compartida por todos los formatos de exportación.
/// </summary>
public interface IProjectReportDataProvider
{
    Task<ProjectReportDto?> GetAsync(Guid projectId, TaskFilter filter, CancellationToken cancellationToken = default);
}
