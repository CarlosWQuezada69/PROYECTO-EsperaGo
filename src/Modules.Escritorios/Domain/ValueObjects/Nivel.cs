using EsperaGo.BuildingBlocks.Domain;

namespace EsperaGo.Modules.Escritorios.Domain.ValueObjects
{
    public sealed class Nivel : ValueObject
    {
        public string Valor { get; }

        public Nivel(string valor) { if (string.IsNullOrWhiteSpace(valor)) throw new ArgumentNullException(nameof(valor)); Valor = valor.Trim(); }
        protected override IEnumerable<object?> GetEqualityComponents() { yield return Valor; }
    }
}
