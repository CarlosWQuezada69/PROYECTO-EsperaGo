using EsperaGo.BuildingBlocks.Domain;

namespace EsperaGo.Modules.Servicios.Domain.ValueObjects
{
    public sealed class Categoria : ValueObject
    {
        public string Valor { get; }

        public Categoria(string valor)
        {
            if (string.IsNullOrWhiteSpace(valor)) throw new ArgumentNullException(nameof(valor));
            Valor = valor.Trim();
        }

        protected override IEnumerable<object?> GetEqualityComponents() { yield return Valor; }
    }
}
