using AgileBoard.Application.Abstractions.Reporting;
using AgileBoard.Application.Common.Filtering;

namespace AgileBoard.Application.Features.Reports;

/// <summary>Caso de uso de generación de reportes del proyecto.</summary>
public interface IReportService
{
    Task<ReportFile> GenerateAsync(
        Guid projectId,
        ReportFormat format,
        TaskFilter filter,
        CancellationToken cancellationToken = default);
}
