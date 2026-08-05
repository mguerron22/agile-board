using AgileBoard.Domain.Enums;

namespace AgileBoard.Application.Contracts.Reports;

/// <summary>Fila de tarea dentro del reporte del proyecto.</summary>
public sealed record ProjectReportTaskDto(
    string ColumnName,
    string Title,
    string? AssigneeName,
    TaskPriority Priority,
    DateTime CreatedAt);

/// <summary>
/// Estructura única de transferencia para los reportes. Tanto el exportador PDF
/// como el de Excel se construyen a partir de este mismo DTO, alimentado por una
/// sola consulta a la base de datos.
/// </summary>
public sealed record ProjectReportDto(
    Guid ProjectId,
    string ProjectName,
    string? Description,
    DateOnly StartDate,
    DateOnly? ExpectedEndDate,
    ProjectStatus Status,
    DateTime GeneratedAtUtc,
    IReadOnlyList<ProjectReportTaskDto> Tasks);
