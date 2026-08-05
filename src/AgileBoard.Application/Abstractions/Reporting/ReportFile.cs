namespace AgileBoard.Application.Abstractions.Reporting;

/// <summary>
/// Archivo de reporte generado: contenido binario, content-type y nombre de archivo.
/// </summary>
public sealed record ReportFile(byte[] Content, string ContentType, string FileName);
