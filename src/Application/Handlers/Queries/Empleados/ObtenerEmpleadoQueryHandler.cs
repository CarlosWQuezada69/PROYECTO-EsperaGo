using System.Linq;
using MediatR;
using EsperaGo.Application.DTOs;
using EsperaGo.Application.DTOs.Empleados;
using EsperaGo.Application.Queries.Empleados;
using EsperaGo.Infrastructure.Repositories.Empleados;
using EsperaGo.Modules.Empleados.Domain.Aggregates;

namespace EsperaGo.Application.Handlers.Queries.Empleados
{
    public class ObtenerEmpleadoQueryHandler : IRequestHandler<ObtenerEmpleadoQuery, EmpleadoDto?>
    {
        private readonly IEmpleadoRepository _empleadoRepository;

        public ObtenerEmpleadoQueryHandler(IEmpleadoRepository empleadoRepository)
        {
            _empleadoRepository = empleadoRepository;
        }

        public async Task<EmpleadoDto?> Handle(ObtenerEmpleadoQuery request, CancellationToken cancellationToken)
        {
            var empleado = await _empleadoRepository.ObtenerPorIdAsync(request.EmpleadoId, cancellationToken);
            if (empleado == null) return null;

            return empleado.ToEmpleadoDto();
        }
    }

    public class ObtenerTodosEmpleadosQueryHandler : IRequestHandler<ObtenerTodosEmpleadosQuery, IEnumerable<EmpleadoDto>>
    {
        private readonly IEmpleadoRepository _empleadoRepository;

        public ObtenerTodosEmpleadosQueryHandler(IEmpleadoRepository empleadoRepository)
        {
            _empleadoRepository = empleadoRepository;
        }

        public async Task<IEnumerable<EmpleadoDto>> Handle(ObtenerTodosEmpleadosQuery request, CancellationToken cancellationToken)
        {
            var empleados = await _empleadoRepository.ObtenerTodosAsync(request.Activo, request.SucursalId, cancellationToken);
            return empleados.Select(e => e.ToEmpleadoDto());
        }
    }

    public class BuscarEmpleadosPorNombreQueryHandler : IRequestHandler<BuscarEmpleadosPorNombreQuery, IEnumerable<EmpleadoDto>>
    {
        private readonly IEmpleadoRepository _empleadoRepository;

        public BuscarEmpleadosPorNombreQueryHandler(IEmpleadoRepository empleadoRepository)
        {
            _empleadoRepository = empleadoRepository;
        }

        public async Task<IEnumerable<EmpleadoDto>> Handle(BuscarEmpleadosPorNombreQuery request, CancellationToken cancellationToken)
        {
            var empleados = await _empleadoRepository.BuscarPorNombreAsync(request.Nombre, cancellationToken);
            return empleados.Select(e => e.ToEmpleadoDto());
        }
    }

    public class ObtenerSucursalesDeEmpleadoQueryHandler : IRequestHandler<ObtenerSucursalesDeEmpleadoQuery, IEnumerable<Guid>>
    {
        private readonly IEmpleadoRepository _empleadoRepository;

        public ObtenerSucursalesDeEmpleadoQueryHandler(IEmpleadoRepository empleadoRepository)
        {
            _empleadoRepository = empleadoRepository;
        }

        public async Task<IEnumerable<Guid>> Handle(ObtenerSucursalesDeEmpleadoQuery request, CancellationToken cancellationToken)
        {
            var empleado = await _empleadoRepository.ObtenerPorIdAsync(request.EmpleadoId, cancellationToken);
            return empleado != null ? new[] { empleado.SucursalId } : Enumerable.Empty<Guid>();
        }
    }
}
