using System;
using EsperaGo.BuildingBlocks.Domain;

namespace EsperaGo.Modules.Sucursales.Domain.ValueObjects
{
    public sealed class Direccion : ValueObject
    {
        public string Calle { get; }
        public int Numero { get; }
        public string Colonia { get; }
        public string Ciudad { get; }
        
        public Direccion(string calle, int numero, string colonia, string ciudad)
        {
            if (string.IsNullOrWhiteSpace(calle))
                throw new ArgumentNullException(nameof(calle));
            
            if (colonia == null || colonia.Trim().Length == 0)
                throw new ArgumentNullException(nameof(colonia));
            
            if (ciudad == null || ciudad.Trim().Length == 0)
                throw new ArgumentNullException(nameof(ciudad));
            
            Calle = calle.Trim();
            Numero = numero;
            Colonia = colonia.Trim();
            Ciudad = ciudad.Trim();
        }

        protected override IEnumerable<object?> GetEqualityComponents()
        {
            yield return Calle;
            yield return Numero;
            yield return Colonia;
            yield return Ciudad;
        }
    }
}
