using MediatR;
using EsperaGo.Application.DTOs;
using EsperaGo.Application.DTOs.Mensajes;
using EsperaGo.Application.Queries.Mensajes;
using EsperaGo.Infrastructure.Repositories.Mensajes;
namespace EsperaGo.Application.Handlers.Queries.Mensajes;
public class ObtenerMensajeQueryHandler : IRequestHandler<ObtenerMensajeQuery, MensajeDto?>
{
    private readonly IMensajeRepository _r;
    public ObtenerMensajeQueryHandler(IMensajeRepository r) { _r = r; }
    public async Task<MensajeDto?> Handle(ObtenerMensajeQuery q, CancellationToken ct) { var m = await _r.ObtenerPorIdAsync(q.MensajeId, ct); return m?.ToMensajeDto(); }
}
public class ObtenerMensajesPorUsuarioQueryHandler : IRequestHandler<ObtenerMensajesPorUsuarioQuery, IEnumerable<MensajeDto>>
{
    private readonly IMensajeRepository _r;
    public ObtenerMensajesPorUsuarioQueryHandler(IMensajeRepository r) { _r = r; }
    public async Task<IEnumerable<MensajeDto>> Handle(ObtenerMensajesPorUsuarioQuery q, CancellationToken ct) { var list = await _r.ObtenerPorUsuarioAsync(q.UsuarioId, q.Leido, ct); return list.Select(m => m.ToMensajeDto()); }
}
public class ObtenerTodosLosMensajesQueryHandler : IRequestHandler<ObtenerTodosLosMensajesQuery, IEnumerable<MensajeDto>>
{
    private readonly IMensajeRepository _r;
    public ObtenerTodosLosMensajesQueryHandler(IMensajeRepository r) { _r = r; }
    public async Task<IEnumerable<MensajeDto>> Handle(ObtenerTodosLosMensajesQuery q, CancellationToken ct) { var list = await _r.ObtenerTodosAsync(q.Leido, ct); return list.Select(m => m.ToMensajeDto()); }
}
