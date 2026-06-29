using EsperaGo.BuildingBlocks.Domain;
namespace EsperaGo.Modules.Usuarios.Domain.ValueObjects;
public sealed class Email : ValueObject
{
    public string Valor { get; }
    public Email(string valor)
    {
        if (string.IsNullOrWhiteSpace(valor)) throw new ArgumentNullException(nameof(valor));
        if (!valor.Contains('@')) throw new ArgumentException("Email inválido", nameof(valor));
        Valor = valor.ToLower().Trim();
    }
    protected override IEnumerable<object?> GetEqualityComponents() { yield return Valor; }
}
