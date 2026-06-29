using EsperaGo.Modules.Reportes.Domain.Aggregates;
using EsperaGo.Modules.Reportes.Domain.Enums;
using EsperaGo.Application.DTOs.Reportes;
namespace EsperaGo.Application.DTOs;
public static class ReporteMappings
{
    public static ReporteDto ToReporteDto(this Reporte r) => new(r.Id, r.Nombre, r.Tipo, r.FechaGeneracion, r.Datos, r.Activo);
    public static ReporteResponse ToReporteResponse(this Reporte r) => new(r.Id, r.Nombre, r.Tipo.ToString(), r.FechaGeneracion, r.Activo);
}
