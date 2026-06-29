using System;
using MediatR;
using EsperaGo.Application.DTOs.Turnos;
using EsperaGo.Modules.Turnos.Domain.Aggregates;
using EsperaGo.Modules.Turnos.Domain.ValueObjects;

namespace EsperaGo.Application.Commands.Turnos
{
    public class CrearTurnoCommand : IRequest<Guid>
    {
        public int Numero { get; set; }
        public Guid SucursalId { get; set; }
        public Guid ServicioId { get; set; }
        public Guid EmpleadoId { get; set; }
        public Guid EscritorioId { get; set; }
    }

    public class LlamarTurnoCommand : IRequest
    {
        public Guid TurnoId { get; set; }
        public Guid ClienteId { get; set; }
    }

    public class IniciarAtencionTurnoCommand : IRequest
    {
        public Guid TurnoId { get; set; }
    }

    public class FinalizarTurnoCommand : IRequest
    {
        public Guid TurnoId { get; set; }
    }

    public class CancelarTurnoCommand : IRequest
    {
        public Guid TurnoId { get; set; }
    }

    public class MarcarAusenteTurnoCommand : IRequest
    {
        public Guid TurnoId { get; set; }
    }
}
