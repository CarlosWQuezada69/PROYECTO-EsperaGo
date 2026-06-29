using MediatR;
using EsperaGo.Application.DTOs;
using EsperaGo.Application.DTOs.Clientes;
using EsperaGo.Application.Queries.Clientes;
using EsperaGo.Infrastructure.Repositories.Clientes;
namespace EsperaGo.Application.Handlers.Queries.Clientes;
public class ObtenerClienteQueryHandler : IRequestHandler<ObtenerClienteQuery, ClienteDto?>
{
    private readonly IClienteRepository _r;
    public ObtenerClienteQueryHandler(IClienteRepository r) { _r = r; }
    public async Task<ClienteDto?> Handle(ObtenerClienteQuery q, CancellationToken ct) { var c = await _r.ObtenerPorIdAsync(q.ClienteId, ct); return c?.ToClienteDto(); }
}
public class ObtenerTodosLosClientesQueryHandler : IRequestHandler<ObtenerTodosLosClientesQuery, IEnumerable<ClienteDto>>
{
    private readonly IClienteRepository _r;
    public ObtenerTodosLosClientesQueryHandler(IClienteRepository r) { _r = r; }
    public async Task<IEnumerable<ClienteDto>> Handle(ObtenerTodosLosClientesQuery q, CancellationToken ct) { var list = await _r.ObtenerTodosAsync(q.Activo, ct); return list.Select(c => c.ToClienteDto()); }
}
