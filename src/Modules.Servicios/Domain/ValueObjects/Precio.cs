using EsperaGo.BuildingBlocks.Domain;

namespace EsperaGo.Modules.Servicios.Domain.ValueObjects
{
    public sealed class Precio : ValueObject
    {
        public decimal Valor { get; }

        public Precio(decimal valor)
        {
            if (valor < 0) throw new ArgumentException("El precio no puede ser negativo", nameof(valor));
            Valor = valor;
        }

        protected override IEnumerable<object?> GetEqualityComponents() { yield return Valor; }
    }
}
