using System;
using EsperaGo.BuildingBlocks.Domain;

namespace EsperaGo.Modules.Turnos.Domain.ValueObjects
{
    /// <summary>
    /// Value object that represents the numeric identifier of a Turno.
    /// </summary>
    public sealed class Numero : ValueObject
    {
        public int Value { get; }
        public Numero(int value) => Value = value;

        protected override IEnumerable<object?> GetEqualityComponents()
        {
            yield return Value;
        }
    }
}
