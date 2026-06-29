using System.Linq;
using MediatR;
using EsperaGo.Application.DTOs;
using EsperaGo.Application.DTOs.Sucursales;
using EsperaGo.Application.Queries.Sucursales;
using EsperaGo.Infrastructure.Repositories.Sucursales;
using EsperaGo.Modules.Sucursales.Domain.Aggregates;

namespace EsperaGo.Application.Handlers.Queries.Sucursales
{
    public class ObtenerSucursalQueryHandler : IRequestHandler<ObtenerSucursalQuery, SucursalDto?>
    {
        private readonly ISucursalRepository _sucursalRepository;

        public ObtenerSucursalQueryHandler(ISucursalRepository sucursalRepository)
        {
            _sucursalRepository = sucursalRepository;
        }

        public async Task<SucursalDto?> Handle(ObtenerSucursalQuery request, CancellationToken cancellationToken)
        {
            var sucursal = await _sucursalRepository.ObtenerPorIdAsync(request.SucursalId, cancellationToken);
            if (sucursal == null) return null;

            return sucursal.ToSucursalDto();
        }
    }

    public class ObtenerTodasLasSucursalesQueryHandler : IRequestHandler<ObtenerTodasLasSucursalesQuery, IEnumerable<SucursalDto>>
    {
        private readonly ISucursalRepository _sucursalRepository;

        public ObtenerTodasLasSucursalesQueryHandler(ISucursalRepository sucursalRepository)
        {
            _sucursalRepository = sucursalRepository;
        }

        public async Task<IEnumerable<SucursalDto>> Handle(ObtenerTodasLasSucursalesQuery request, CancellationToken cancellationToken)
        {
            var sucursales = await _sucursalRepository.ObtenerTodosAsync(request.Activo, request.Principal, cancellationToken);
            return sucursales.Select(s => s.ToSucursalDto());
        }
    }

    public class BuscarSucursalesPorNombreQueryHandler : IRequestHandler<BuscarSucursalesPorNombreQuery, IEnumerable<SucursalDto>>
    {
        private readonly ISucursalRepository _sucursalRepository;

        public BuscarSucursalesPorNombreQueryHandler(ISucursalRepository sucursalRepository)
        {
            _sucursalRepository = sucursalRepository;
        }

        public async Task<IEnumerable<SucursalDto>> Handle(BuscarSucursalesPorNombreQuery request, CancellationToken cancellationToken)
        {
            var sucursales = await _sucursalRepository.BuscarPorNombreAsync(request.Nombre, cancellationToken);
            return sucursales.Select(s => s.ToSucursalDto());
        }
    }

    public class ObtenerEmpleadosDeSucursalQueryHandler : IRequestHandler<ObtenerEmpleadosDeSucursalQuery, IEnumerable<Guid>>
    {
        private readonly ISucursalRepository _sucursalRepository;

        public ObtenerEmpleadosDeSucursalQueryHandler(ISucursalRepository sucursalRepository)
        {
            _sucursalRepository = sucursalRepository;
        }

        public async Task<IEnumerable<Guid>> Handle(ObtenerEmpleadosDeSucursalQuery request, CancellationToken cancellationToken)
        {
            var sucursal = await _sucursalRepository.ObtenerPorIdAsync(request.SucursalId, cancellationToken);
            return sucursal != null ? new[] { sucursal.Id } : Enumerable.Empty<Guid>();
        }
    }
}
