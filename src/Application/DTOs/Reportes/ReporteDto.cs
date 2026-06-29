using EsperaGo.Modules.Reportes.Domain.Enums;
namespace EsperaGo.Application.DTOs.Reportes;
public record ReporteDto(Guid Id, string Nombre, TipoReporte Tipo, DateTime FechaGeneracion, string Datos, bool Activo);
public record ReporteResponse(Guid Id, string Nombre, string Tipo, DateTime FechaGeneracion, bool Activo);
