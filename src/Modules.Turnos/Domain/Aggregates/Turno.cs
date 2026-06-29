using System;
using EsperaGo.BuildingBlocks.Domain;
using EsperaGo.Modules.Turnos.Domain.ValueObjects;
using EsperaGo.Modules.Turnos.Domain.Events;
using EsperaGo.Modules.Turnos.Domain.Enums;

namespace EsperaGo.Modules.Turnos.Domain.Aggregates
{
    /// <summary>
    /// Aggregate root representing a turn (request for service).
    /// </summary>
    public class Turno : AggregateRoot<Guid>
    {
        // Domain identifiers – no direct aggregate references.
        public Guid SucursalId { get; private set; }
        public Guid ServicioId { get; private set; }
        public Guid EmpleadoId { get; private set; }
        public Guid EscritorioId { get; private set; }

        // Domain value objects / primitives.
        public Numero Numero { get; private set; } = default!;
        public EstadoTurno Estado { get; private set; } = default!;

        // Timestamps for state changes.
        public DateTime FechaCreacion { get; private set; }
        public DateTime? FechaLLamado { get; private set; }
        public DateTime? FechaInicioAtencion { get; private set; }
        public DateTime? FechaFinalizacion { get; private set; }

        // EF / ORM constructor.
        protected Turno() {}

        /// <summary>
        /// Creates a new Turno aggregate and raises the creation event.
        /// </summary>
        public Turno(int numero,
                     Guid sucursalId, Guid servicioId,
                     Guid empleadoId, Guid escritorioId)
        {
            Id = Guid.NewGuid();
            Numero = new Numero(numero);
            SucursalId = sucursalId;
            ServicioId = servicioId;
            EmpleadoId = empleadoId;
            EscritorioId = escritorioId;

            Estado = new EstadoTurno(EstadoTurnoEnum.Inactivo);
            FechaCreacion = DateTime.UtcNow;

            // Domain event – the turn has been created.
            AddDomainEvent(new TurnoEvento(Id, TipoEventTurno.Creado));
        }

        /// <summary>
        /// Llamar al turno. In practice this would be triggered by an external command.
        /// Raises a domain event to notify interested parties.
        /// </summary>
        public void Llamar(Guid turnoId, Guid clienteId)
        {
            // The method signature is kept for compatibility with the spec; actual logic may differ.
            AddDomainEvent(new TurnoEvento(Id, TipoEventTurno.Llamado));
            FechaLLamado = DateTime.UtcNow;
        }

        /// <summary>
        /// Starts the attention session – changes state and records timestamp.
        /// </summary>
        public void IniciarAtencion()
        {
            if (Estado.Current == EstadoTurnoEnum.Atendiendo) return;
            Estado = new EstadoTurno(EstadoTurnoEnum.Atendiendo);
            FechaInicioAtencion = DateTime.UtcNow;
            AddDomainEvent(new TurnoEvento(Id, TipoEventTurno.Iniciado));
        }

        /// <summary>
        /// Finalizes the turn – sets final timestamp and state.
        /// </summary>
        public void Finalizar()
        {
            if (Estado.Current == EstadoTurnoEnum.Finalizado) return;
            Estado = new EstadoTurno(EstadoTurnoEnum.Finalizado);
            FechaFinalizacion = DateTime.UtcNow;
            AddDomainEvent(new TurnoEvento(Id, TipoEventTurno.Finalizado));
        }

        /// <summary>
        /// Cancels the turn – updates state.
        /// </summary>
        public void Cancelar()
        {
            if (Estado.Current == EstadoTurnoEnum.Cancelado) return;
            Estado = new EstadoTurno(EstadoTurnoEnum.Cancelado);
            AddDomainEvent(new TurnoEvento(Id, TipoEventTurno.Cancelado));
        }

        /// <summary>
        /// Marks the turn as absent – updates state.
        /// </summary>
        public void MarcarAusente()
        {
            if (Estado.Current == EstadoTurnoEnum.Ausente) return;
            Estado = new EstadoTurno(EstadoTurnoEnum.Ausente);
            AddDomainEvent(new TurnoEvento(Id, TipoEventTurno.Ausente));
        }
    }
}
