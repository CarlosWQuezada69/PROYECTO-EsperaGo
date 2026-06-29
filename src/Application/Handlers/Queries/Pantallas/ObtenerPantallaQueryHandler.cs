using MediatR;
using EsperaGo.Application.DTOs;
using EsperaGo.Application.DTOs.Pantallas;
using EsperaGo.Application.Queries.Pantallas;
using EsperaGo.Infrastructure.Repositories.Pantallas;
namespace EsperaGo.Application.Handlers.Queries.Pantallas;
public class ObtenerPantallaQueryHandler : IRequestHandler<ObtenerPantallaQuery, PantallaDto?>
{
    private readonly IPantallaRepository _r;
    public ObtenerPantallaQueryHandler(IPantallaRepository r) { _r = r; }
    public async Task<PantallaDto?> Handle(ObtenerPantallaQuery q, CancellationToken ct) { var p = await _r.ObtenerPorIdAsync(q.PantallaId, ct); return p?.ToPantallaDto(); }
}
public class ObtenerTodasLasPantallasQueryHandler : IRequestHandler<ObtenerTodasLasPantallasQuery, IEnumerable<PantallaDto>>
{
    private readonly IPantallaRepository _r;
    public ObtenerTodasLasPantallasQueryHandler(IPantallaRepository r) { _r = r; }
    public async Task<IEnumerable<PantallaDto>> Handle(ObtenerTodasLasPantallasQuery q, CancellationToken ct) { var list = await _r.ObtenerTodosAsync(q.Activo, ct); return list.Select(p => p.ToPantallaDto()); }
}
public class ObtenerPantallasPorSucursalQueryHandler : IRequestHandler<ObtenerPantallasPorSucursalQuery, IEnumerable<PantallaDto>>
{
    private readonly IPantallaRepository _r;
    public ObtenerPantallasPorSucursalQueryHandler(IPantallaRepository r) { _r = r; }
    public async Task<IEnumerable<PantallaDto>> Handle(ObtenerPantallasPorSucursalQuery q, CancellationToken ct) { var list = await _r.ObtenerPorSucursalAsync(q.SucursalId, ct); return list.Select(p => p.ToPantallaDto()); }
}
