using MediatR;
using EsperaGo.Application.DTOs.Reportes;
using EsperaGo.Modules.Reportes.Domain.Enums;
namespace EsperaGo.Application.Queries.Reportes;
public class ObtenerReporteQuery : IRequest<ReporteDto?> { public Guid ReporteId { get; set; } }
public class ObtenerTodosLosReportesQuery : IRequest<IEnumerable<ReporteDto>> { public TipoReporte? Tipo { get; set; } }
