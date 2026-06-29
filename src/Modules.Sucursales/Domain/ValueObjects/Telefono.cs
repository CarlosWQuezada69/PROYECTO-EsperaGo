using System;
using EsperaGo.BuildingBlocks.Domain;

namespace EsperaGo.Modules.Sucursales.Domain.ValueObjects
{
    public sealed class Telefono : ValueObject
    {
        public string Valor { get; }
        
        public Telefono(string valor)
        {
            if (string.IsNullOrWhiteSpace(valor))
                throw new ArgumentNullException(nameof(valor));
            
            var numeroLimpio = valor.Replace("-", "").Replace(" ", "").Replace("(", "").Replace(")", "");
            if (!int.TryParse(numeroLimpio, out _))
                throw new ArgumentException("Teléfono inválido", nameof(valor));
            
            Valor = valor;
        }

        protected override IEnumerable<object?> GetEqualityComponents()
        {
            yield return Valor;
        }
    }
}
