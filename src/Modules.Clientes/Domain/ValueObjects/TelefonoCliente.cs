using EsperaGo.BuildingBlocks.Domain;
namespace EsperaGo.Modules.Clientes.Domain.ValueObjects;
public sealed class TelefonoCliente : ValueObject
{
    public string Valor { get; }
    public TelefonoCliente(string valor)
    {
        if (string.IsNullOrWhiteSpace(valor)) throw new ArgumentNullException(nameof(valor));
        var limpio = valor.Replace("-", "").Replace(" ", "").Replace("(", "").Replace(")", "");
        if (!long.TryParse(limpio, out _)) throw new ArgumentException("Teléfono inválido", nameof(valor));
        Valor = valor;
    }
    protected override IEnumerable<object?> GetEqualityComponents() { yield return Valor; }
}
