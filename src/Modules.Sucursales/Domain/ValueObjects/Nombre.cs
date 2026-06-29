using System;
using EsperaGo.BuildingBlocks.Domain;

namespace EsperaGo.Modules.Sucursales.Domain.ValueObjects
{
    public sealed class Nombre : ValueObject
    {
        public string Valor { get; }
        
        public Nombre(string valor)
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
