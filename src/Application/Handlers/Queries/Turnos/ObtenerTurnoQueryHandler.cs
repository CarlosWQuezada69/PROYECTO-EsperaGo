using System.Linq;
using MediatR;
using EsperaGo.Application.DTOs;
using EsperaGo.Application.DTOs.Turnos;
using EsperaGo.Application.Queries.Turnos;
using EsperaGo.Infrastructure.Repositories.Turnos;
using EsperaGo.Modules.Turnos.Domain.Aggregates;

namespace EsperaGo.Application.Handlers.Queries.Turnos
{
    public class ObtenerTurnoQueryHandler : IRequestHandler<ObtenerTurnoQuery, TurnoDto?>
    {
        private readonly ITurnoRepository _turnoRepository;

        public ObtenerTurnoQueryHandler(ITurnoRepository turnoRepository)
        {
            _turnoRepository = turnoRepository;
        }

        public async Task<TurnoDto?> Handle(ObtenerTurnoQuery request, CancellationToken cancellationToken)
        {
            var turno = await _turnoRepository.ObtenerPorIdAsync(request.TurnoId, cancellationToken);
            if (turno == null) return null;

            return turno.ToTurnoDto();
        }
    }

    public class ObtenerTodosLosTurnosQueryHandler : IRequestHandler<ObtenerTodosLosTurnosQuery, IEnumerable<TurnoDto>>
    {
        private readonly ITurnoRepository _turnoRepository;

        public ObtenerTodosLosTurnosQueryHandler(ITurnoRepository turnoRepository)
        {
            _turnoRepository = turnoRepository;
        }

        public async Task<IEnumerable<TurnoDto>> Handle(ObtenerTodosLosTurnosQuery request, CancellationToken cancellationToken)
        {
            var turnos = await _turnoRepository.ObtenerTodosAsync(request.Estado, request.SucursalId, request.EmpleadoId, request.FechaDesde, request.FechaHasta, cancellationToken);
            return turnos.Select(t => t.ToTurnoDto());
        }
    }

    public class BuscarTurnosPorNumeroQueryHandler : IRequestHandler<BuscarTurnosPorNumeroQuery, TurnoDto?>
    {
        private readonly ITurnoRepository _turnoRepository;

        public BuscarTurnosPorNumeroQueryHandler(ITurnoRepository turnoRepository)
        {
            _turnoRepository = turnoRepository;
        }

        public async Task<TurnoDto?> Handle(BuscarTurnosPorNumeroQuery request, CancellationToken cancellationToken)
        {
            var turnos = await _turnoRepository.BuscarPorNumeroAsync(request.Numero, cancellationToken);
            return turnos?.Select(t => t.ToTurnoDto()).FirstOrDefault();
        }
    }

    public class ObtenerTurnosAtendiendoQueryHandler : IRequestHandler<ObtenerTurnosAtendiendoQuery, IEnumerable<TurnoDto>>
    {
        private readonly ITurnoRepository _turnoRepository;

        public ObtenerTurnosAtendiendoQueryHandler(ITurnoRepository turnoRepository)
        {
            _turnoRepository = turnoRepository;
        }

        public async Task<IEnumerable<TurnoDto>> Handle(ObtenerTurnosAtendiendoQuery request, CancellationToken cancellationToken)
        {
            var turnos = await _turnoRepository.ObtenerAtendiendoAsync(request.EmpleadoId, request.FechaDesde, request.FechaHasta, cancellationToken);
            return turnos.Select(t => t.ToTurnoDto());
        }
    }

    public class ObtenerTurnosPorSucursalQueryHandler : IRequestHandler<ObtenerTurnosPorSucursalQuery, IEnumerable<TurnoDto>>
    {
        private readonly ITurnoRepository _turnoRepository;

        public ObtenerTurnosPorSucursalQueryHandler(ITurnoRepository turnoRepository)
        {
            _turnoRepository = turnoRepository;
        }

        public async Task<IEnumerable<TurnoDto>> Handle(ObtenerTurnosPorSucursalQuery request, CancellationToken cancellationToken)
        {
            var turnos = await _turnoRepository.ObtenerPorSucursalAsync(request.SucursalId, request.FechaDesde, request.FechaHasta, cancellationToken);
            return turnos.Select(t => t.ToTurnoDto());
        }
    }
}
