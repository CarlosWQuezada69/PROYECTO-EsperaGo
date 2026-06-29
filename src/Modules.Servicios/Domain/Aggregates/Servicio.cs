using EsperaGo.BuildingBlocks.Domain;
using EsperaGo.Modules.Servicios.Domain.ValueObjects;
using EsperaGo.Modules.Servicios.Domain.Events;

namespace EsperaGo.Modules.Servicios.Domain.Aggregates
{
    public class Servicio : AggregateRoot<Guid>
    {
        public Informacion Informacion { get; private set; } = default!;
        public Precio Precio { get; private set; } = default!;
        public Categoria Categoria { get; private set; } = default!;
        public Guid EmpleadoId { get; private set; }
        public bool Activo { get; private set; }

        protected Servicio() { }

        public Servicio(Informacion informacion, Precio precio, Categoria categoria, Guid empleadoId)
        {
            Id = Guid.NewGuid();
            Informacion = informacion ?? throw new ArgumentNullException(nameof(informacion));
            Precio = precio ?? throw new ArgumentNullException(nameof(precio));
            Categoria = categoria ?? throw new ArgumentNullException(nameof(categoria));
            EmpleadoId = empleadoId;
            Activo = true;
            AddDomainEvent(new ServicioCreadoEvent(Id, DateTime.UtcNow));
        }

        public void Activar() { if (!Activo) { Activo = true; AddDomainEvent(new ServicioEstadoCambiadoEvent(Id, true, DateTime.UtcNow)); } }
        public void Desactivar() { if (Activo) { Activo = false; AddDomainEvent(new ServicioEstadoCambiadoEvent(Id, false, DateTime.UtcNow)); } }
        public void CambiarPrecio(Precio nuevoPrecio) { Precio = nuevoPrecio ?? throw new ArgumentNullException(nameof(nuevoPrecio)); }
        public void CambiarDescripcion(Informacion nuevaInformacion) { Informacion = nuevaInformacion ?? throw new ArgumentNullException(nameof(nuevaInformacion)); }
        public void CambiarCategoria(Categoria nuevaCategoria) { Categoria = nuevaCategoria ?? throw new ArgumentNullException(nameof(nuevaCategoria)); }
    }
}
