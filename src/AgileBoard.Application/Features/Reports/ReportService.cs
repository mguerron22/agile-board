using AgileBoard.Application.Abstractions.Reporting;
using AgileBoard.Application.Abstractions.Security;
using AgileBoard.Application.Common.Exceptions;
using AgileBoard.Application.Common.Filtering;

namespace AgileBoard.Application.Features.Reports;

/// <summary>
/// Implementación de la generación de reportes. Verifica el acceso, obtiene los
/// datos con una única consulta y delega la construcción del archivo al exportador
/// resuelto según el formato. Agregar un formato no requiere modificar este servicio.
/// </summary>
public sealed class ReportService : IReportService
{
    private readonly IProjectReportDataProvider _dataProvider;
    private readonly IProjectReportExporterResolver _exporterResolver;
    private readonly IProjectAccessService _access;

    public ReportService(
        IProjectReportDataProvider dataProvider,
        IProjectReportExporterResolver exporterResolver,
        IProjectAccessService access)
    {
        _dataProvider = dataProvider;
        _exporterResolver = exporterResolver;
        _access = access;
    }

    public async Task<ReportFile> GenerateAsync(
        Guid projectId,
        ReportFormat format,
        TaskFilter filter,
        CancellationToken cancellationToken = default)
    {
        await _access.EnsureMemberAsync(projectId, cancellationToken);

        var data = await _dataProvider.GetAsync(projectId, filter, cancellationToken)
                   ?? throw new NotFoundException($"El proyecto {projectId} no existe.");

        var exporter = _exporterResolver.Resolve(format);
        return exporter.Export(data);
    }
}
