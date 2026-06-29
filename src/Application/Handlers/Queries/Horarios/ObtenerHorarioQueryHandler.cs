using MediatR;
using EsperaGo.Application.DTOs;
using EsperaGo.Application.DTOs.Horarios;
using EsperaGo.Application.Queries.Horarios;
using EsperaGo.Infrastructure.Repositories.Horarios;
namespace EsperaGo.Application.Handlers.Queries.Horarios;
public class ObtenerHorarioQueryHandler : IRequestHandler<ObtenerHorarioQuery, HorarioDto?>
{
    private readonly IHorarioRepository _r;
    public ObtenerHorarioQueryHandler(IHorarioRepository r) { _r = r; }
    public async Task<HorarioDto?> Handle(ObtenerHorarioQuery q, CancellationToken ct) { var h = await _r.ObtenerPorIdAsync(q.HorarioId, ct); return h?.ToHorarioDto(); }
}
public class ObtenerTodosLosHorariosQueryHandler : IRequestHandler<ObtenerTodosLosHorariosQuery, IEnumerable<HorarioDto>>
{
    private readonly IHorarioRepository _r;
    public ObtenerTodosLosHorariosQueryHandler(IHorarioRepository r) { _r = r; }
    public async Task<IEnumerable<HorarioDto>> Handle(ObtenerTodosLosHorariosQuery q, CancellationToken ct) { var list = await _r.ObtenerTodosAsync(q.Activo, ct); return list.Select(h => h.ToHorarioDto()); }
}
public class ObtenerHorariosPorDiaQueryHandler : IRequestHandler<ObtenerHorariosPorDiaQuery, IEnumerable<HorarioDto>>
{
    private readonly IHorarioRepository _r;
    public ObtenerHorariosPorDiaQueryHandler(IHorarioRepository r) { _r = r; }
    public async Task<IEnumerable<HorarioDto>> Handle(ObtenerHorariosPorDiaQuery q, CancellationToken ct) { var list = await _r.ObtenerPorDiaAsync(q.DiaSemana, ct); return list.Select(h => h.ToHorarioDto()); }
}
