using EsperaGo.BuildingBlocks.Domain;
namespace EsperaGo.Modules.Clientes.Domain.ValueObjects;
public sealed class NombreCliente : ValueObject
{
    public string Valor { get; }
    public NombreCliente(string valor) { if (string.IsNullOrWhiteSpace(valor)) throw new ArgumentNullException(nameof(valor)); Valor = valor.Trim(); }
    protected override IEnumerable<object?> GetEqualityComponents() { yield return Valor; }
}
