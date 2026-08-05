using AgileBoard.Application.Abstractions.Reporting;
using AgileBoard.Application.Common.Exceptions;

namespace AgileBoard.Infrastructure.Reporting;

/// <summary>
/// Resuelve el exportador según el formato a partir del conjunto de exportadores
/// registrados. Agregar un nuevo formato solo requiere registrar otra
/// implementación de <see cref="IProjectReportExporter"/>; este resolver no cambia.
/// </summary>
public sealed class ProjectReportExporterResolver : IProjectReportExporterResolver
{
    private readonly IReadOnlyDictionary<ReportFormat, IProjectReportExporter> _exporters;

    public ProjectReportExporterResolver(IEnumerable<IProjectReportExporter> exporters)
    {
        _exporters = exporters.ToDictionary(exporter => exporter.Format);
    }

    public IProjectReportExporter Resolve(ReportFormat format)
    {
        if (_exporters.TryGetValue(format, out var exporter))
        {
            return exporter;
        }

        throw new ValidationException($"El formato de reporte '{format}' no está soportado.");
    }
}
