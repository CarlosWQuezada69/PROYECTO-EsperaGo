using EsperaGo.BuildingBlocks.Domain;

namespace EsperaGo.Modules.Servicios.Domain.ValueObjects
{
    public sealed class Informacion : ValueObject
    {
        public string Nombre { get; }
        public string Descripcion { get; }

        public Informacion(string nombre, string descripcion)
        {
            if (string.IsNullOrWhiteSpace(nombre)) throw new ArgumentNullException(nameof(nombre));
            Nombre = nombre.Trim();
            Descripcion = descripcion?.Trim() ?? "";
        }

        protected override IEnumerable<object?> GetEqualityComponents()
        {
            yield return Nombre;
            yield return Descripcion;
        }
    }
}
