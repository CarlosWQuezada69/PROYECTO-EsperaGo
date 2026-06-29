using System;
using EsperaGo.BuildingBlocks.Domain;
using EsperaGo.Modules.Turnos.Domain.Enums;

namespace EsperaGo.Modules.Turnos.Domain.ValueObjects
{
    /// <summary>
    /// Value object that encapsulates the current state of a Turno.
    /// The underlying enum is exposed through the `Current` property for readability.
    /// </summary>
    public sealed class EstadoTurno : ValueObject
    {
        public EstadoTurnoEnum Current { get; }
        public EstadoTurno(EstadoTurnoEnum estado) => Current = estado;

        protected override IEnumerable<object?> GetEqualityComponents()
        {
            yield return Current;
        }
    }
}
