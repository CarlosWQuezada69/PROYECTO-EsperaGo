using MediatR;
using EsperaGo.Application.DTOs;
using EsperaGo.Application.DTOs.Servicios;
using EsperaGo.Application.Queries.Servicios;
using EsperaGo.Infrastructure.Repositories.Servicios;

namespace EsperaGo.Application.Handlers.Queries.Servicios
{
    public class ObtenerServicioQueryHandler : IRequestHandler<ObtenerServicioQuery, ServicioDto?>
    {
        private readonly IServicioRepository _repository;

        public ObtenerServicioQueryHandler(IServicioRepository repository) { _repository = repository; }

        public async Task<ServicioDto?> Handle(ObtenerServicioQuery request, CancellationToken cancellationToken)
        {
            var s = await _repository.ObtenerPorIdAsync(request.ServicioId, cancellationToken);
            return s?.ToServicioDto();
        }
    }

    public class ObtenerTodosLosServiciosQueryHandler : IRequestHandler<ObtenerTodosLosServiciosQuery, IEnumerable<ServicioDto>>
    {
        private readonly IServicioRepository _repository;

        public ObtenerTodosLosServiciosQueryHandler(IServicioRepository repository) { _repository = repository; }

        public async Task<IEnumerable<ServicioDto>> Handle(ObtenerTodosLosServiciosQuery request, CancellationToken cancellationToken)
        {
            var list = await _repository.ObtenerTodosAsync(request.Activo, cancellationToken);
            return list.Select(s => s.ToServicioDto());
        }
    }

    public class BuscarServiciosPorNombreQueryHandler : IRequestHandler<BuscarServiciosPorNombreQuery, IEnumerable<ServicioDto>>
    {
        private readonly IServicioRepository _repository;

        public BuscarServiciosPorNombreQueryHandler(IServicioRepository repository) { _repository = repository; }

        public async Task<IEnumerable<ServicioDto>> Handle(BuscarServiciosPorNombreQuery request, CancellationToken cancellationToken)
        {
            var list = await _repository.BuscarPorNombreAsync(request.Nombre, cancellationToken);
            return list.Select(s => s.ToServicioDto());
        }
    }
}
