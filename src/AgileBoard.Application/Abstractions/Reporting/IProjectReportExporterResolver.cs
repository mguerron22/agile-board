namespace AgileBoard.Application.Abstractions.Reporting;

/// <summary>
/// Resuelve el exportador adecuado según el formato solicitado, sin que el
/// llamador conozca las implementaciones concretas.
/// </summary>
public interface IProjectReportExporterResolver
{
    IProjectReportExporter Resolve(ReportFormat format);
}
