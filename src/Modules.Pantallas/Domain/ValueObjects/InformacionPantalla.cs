using EsperaGo.BuildingBlocks.Domain;
namespace EsperaGo.Modules.Pantallas.Domain.ValueObjects;
public sealed class InformacionPantalla : ValueObject
{
    public string Nombre { get; }
    public string Ubicacion { get; }
    public InformacionPantalla(string nombre, string ubicacion)
    {
        if (string.IsNullOrWhiteSpace(nombre)) throw new ArgumentNullException(nameof(nombre));
        Nombre = nombre.Trim();
        Ubicacion = ubicacion?.Trim() ?? "";
    }
    protected override IEnumerable<object?> GetEqualityComponents() { yield return Nombre; yield return Ubicacion; }
}
