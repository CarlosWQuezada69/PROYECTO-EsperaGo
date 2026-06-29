using EsperaGo.BuildingBlocks.Domain;

namespace EsperaGo.Modules.Escritorios.Domain.ValueObjects
{
    public sealed class Informacion : ValueObject
    {
        public string Nombre { get; }
        public string Descripcion { get; }
        public string Ubicacion { get; }

        public Informacion(string nombre, string descripcion, string ubicacion)
        {
            if (string.IsNullOrWhiteSpace(nombre)) throw new ArgumentNullException(nameof(nombre));
            Nombre = nombre.Trim();
            Descripcion = descripcion?.Trim() ?? "";
            Ubicacion = ubicacion?.Trim() ?? "";
        }

        protected override IEnumerable<object?> GetEqualityComponents() { yield return Nombre; yield return Descripcion; yield return Ubicacion; }
    }
}
