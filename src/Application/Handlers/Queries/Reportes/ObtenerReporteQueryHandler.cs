using MediatR;
using EsperaGo.Application.DTOs;
using EsperaGo.Application.DTOs.Reportes;
using EsperaGo.Application.Queries.Reportes;
using EsperaGo.Infrastructure.Repositories.Reportes;
namespace EsperaGo.Application.Handlers.Queries.Reportes;
public class ObtenerReporteQueryHandler : IRequestHandler<ObtenerReporteQuery, ReporteDto?>
{
    private readonly IReporteRepository _r;
    public ObtenerReporteQueryHandler(IReporteRepository r) { _r = r; }
    public async Task<ReporteDto?> Handle(ObtenerReporteQuery q, CancellationToken ct) { var r = await _r.ObtenerPorIdAsync(q.ReporteId, ct); return r?.ToReporteDto(); }
}
public class ObtenerTodosLosReportesQueryHandler : IRequestHandler<ObtenerTodosLosReportesQuery, IEnumerable<ReporteDto>>
{
    private readonly IReporteRepository _r;
    public ObtenerTodosLosReportesQueryHandler(IReporteRepository r) { _r = r; }
    public async Task<IEnumerable<ReporteDto>> Handle(ObtenerTodosLosReportesQuery q, CancellationToken ct) { var list = await _r.ObtenerTodosAsync(q.Tipo, ct); return list.Select(r => r.ToReporteDto()); }
}
