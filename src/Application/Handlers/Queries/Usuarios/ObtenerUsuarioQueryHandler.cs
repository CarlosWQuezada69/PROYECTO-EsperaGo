using MediatR;
using EsperaGo.Application.DTOs;
using EsperaGo.Application.DTOs.Usuarios;
using EsperaGo.Application.Queries.Usuarios;
using EsperaGo.Infrastructure.Repositories.Usuarios;
namespace EsperaGo.Application.Handlers.Queries.Usuarios;
public class ObtenerUsuarioQueryHandler : IRequestHandler<ObtenerUsuarioQuery, UsuarioDto?>
{
    private readonly IUsuarioRepository _r;
    public ObtenerUsuarioQueryHandler(IUsuarioRepository r) { _r = r; }
    public async Task<UsuarioDto?> Handle(ObtenerUsuarioQuery q, CancellationToken ct) { var u = await _r.ObtenerPorIdAsync(q.UsuarioId, ct); return u?.ToUsuarioDto(); }
}
public class ObtenerTodosLosUsuariosQueryHandler : IRequestHandler<ObtenerTodosLosUsuariosQuery, IEnumerable<UsuarioDto>>
{
    private readonly IUsuarioRepository _r;
    public ObtenerTodosLosUsuariosQueryHandler(IUsuarioRepository r) { _r = r; }
    public async Task<IEnumerable<UsuarioDto>> Handle(ObtenerTodosLosUsuariosQuery q, CancellationToken ct) { var list = await _r.ObtenerTodosAsync(q.Activo, ct); return list.Select(u => u.ToUsuarioDto()); }
}
public class BuscarUsuariosPorNombreQueryHandler : IRequestHandler<BuscarUsuariosPorNombreQuery, IEnumerable<UsuarioDto>>
{
    private readonly IUsuarioRepository _r;
    public BuscarUsuariosPorNombreQueryHandler(IUsuarioRepository r) { _r = r; }
    public async Task<IEnumerable<UsuarioDto>> Handle(BuscarUsuariosPorNombreQuery q, CancellationToken ct) { var list = await _r.BuscarPorNombreAsync(q.Nombre, ct); return list.Select(u => u.ToUsuarioDto()); }
}
