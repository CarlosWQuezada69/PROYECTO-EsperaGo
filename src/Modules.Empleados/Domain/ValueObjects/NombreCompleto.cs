using System;
using EsperaGo.BuildingBlocks.Domain;

namespace EsperaGo.Modules.Empleados.Domain.ValueObjects
{
    public sealed class NombreCompleto : ValueObject
    {
        public string Valor { get; }
        
        public NombreCompleto(string valor)
        {
            if (string.IsNullOrWhiteSpace(valor))
                throw new ArgumentNullException(nameof(valor));
            
            Valor = valor;
        }

        protected override IEnumerable<object?> GetEqualityComponents()
        {
            yield return Valor;
        }
    }
}
