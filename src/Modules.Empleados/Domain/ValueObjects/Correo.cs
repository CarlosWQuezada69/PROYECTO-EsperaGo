using System;
using EsperaGo.BuildingBlocks.Domain;

namespace EsperaGo.Modules.Empleados.Domain.ValueObjects
{
    public sealed class Correo : ValueObject
    {
        public string Valor { get; }
        
        public Correo(string valor)
        {
            if (string.IsNullOrWhiteSpace(valor))
                throw new ArgumentNullException(nameof(valor));
            
            var partes = valor.Split('@');
            if (partes.Length != 2)
                throw new ArgumentException("Correo inválido", nameof(valor));
            
            Valor = valor.ToLower();
        }

        protected override IEnumerable<object?> GetEqualityComponents()
        {
            yield return Valor;
        }
    }
}
