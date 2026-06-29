using EsperaGo.BuildingBlocks.Domain;
namespace EsperaGo.Modules.Clientes.Domain.ValueObjects;
public sealed class EmailCliente : ValueObject
{
    public string Valor { get; }
    public EmailCliente(string valor)
    {
        if (string.IsNullOrWhiteSpace(valor)) throw new ArgumentNullException(nameof(valor));
        if (!valor.Contains('@')) throw new ArgumentException("Email inválido", nameof(valor));
        Valor = valor.ToLower().Trim();
    }
    protected override IEnumerable<object?> GetEqualityComponents() { yield return Valor; }
}
