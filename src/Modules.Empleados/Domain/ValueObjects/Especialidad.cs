using System;
using EsperaGo.BuildingBlocks.Domain;

namespace EsperaGo.Modules.Empleados.Domain.ValueObjects
{
    public sealed class Especialidad : ValueObject
    {
        public string Valor { get; }
        
        public Especialidad(string valor)
        {
            if (string.IsNullOrWhiteSpace(valor))
                throw new ArgumentNullException(nameof(valor));
            
            Valor = valor.Trim();
        }

        protected override IEnumerable<object?> GetEqualityComponents()
        {
            yield return Valor;
        }
    }
}
