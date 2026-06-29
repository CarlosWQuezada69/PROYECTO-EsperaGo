using MediatR;
using EsperaGo.Application.DTOs;
using EsperaGo.Application.DTOs.Escritorios;
using EsperaGo.Application.Queries.Escritorios;
using EsperaGo.Infrastructure.Repositories.Escritorios;

namespace EsperaGo.Application.Handlers.Queries.Escritorios
{
    public class ObtenerEscritorioQueryHandler : IRequestHandler<ObtenerEscritorioQuery, EscritorioDto?>
    {
        private readonly IEscritorioRepository _r;

        public ObtenerEscritorioQueryHandler(IEscritorioRepository r) { _r = r; }

        public async Task<EscritorioDto?> Handle(ObtenerEscritorioQuery q, CancellationToken ct)
        {
            var e = await _r.ObtenerPorIdAsync(q.EscritorioId, ct);
            return e?.ToEscritorioDto();
        }
    }

    public class ObtenerTodosLosEscritoriosQueryHandler : IRequestHandler<ObtenerTodosLosEscritoriosQuery, IEnumerable<EscritorioDto>>
    {
        private readonly IEscritorioRepository _r;

        public ObtenerTodosLosEscritoriosQueryHandler(IEscritorioRepository r) { _r = r; }

        public async Task<IEnumerable<EscritorioDto>> Handle(ObtenerTodosLosEscritoriosQuery q, CancellationToken ct)
        {
            var list = await _r.ObtenerTodosAsync(q.Activo, q.Disponible, ct);
            return list.Select(e => e.ToEscritorioDto());
        }
    }

    public class ObtenerEscritoriosPorSucursalQueryHandler : IRequestHandler<ObtenerEscritoriosPorSucursalQuery, IEnumerable<EscritorioDto>>
    {
        private readonly IEscritorioRepository _r;

        public ObtenerEscritoriosPorSucursalQueryHandler(IEscritorioRepository r) { _r = r; }

        public async Task<IEnumerable<EscritorioDto>> Handle(ObtenerEscritoriosPorSucursalQuery q, CancellationToken ct)
        {
            var list = await _r.ObtenerPorSucursalAsync(q.SucursalId, ct);
            return list.Select(e => e.ToEscritorioDto());
        }
    }
}
