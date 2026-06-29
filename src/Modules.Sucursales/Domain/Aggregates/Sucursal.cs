using System;
using EsperaGo.BuildingBlocks.Domain;
using EsperaGo.Modules.Sucursales.Domain.ValueObjects;
using EsperaGo.Modules.Sucursales.Domain.Events;

namespace EsperaGo.Modules.Sucursales.Domain.Aggregates
{
    /// <summary>
    /// Aggregate root for the Sucursal context.
    /// </summary>
    public class Sucursal : AggregateRoot<Guid>
    {
        // Value objects encapsulating domain data
        public Nombre Nombre { get; private set; } = default!;
        public Direccion Direccion { get; private set; } = default!;
        public Telefono Telefono { get; private set; } = default!;
        public bool Principal { get; private set; }
        public bool Activo { get; private set; }

        // ctor for EF or other ORM
        protected Sucursal() {}

        public Sucursal(Nombre nombre, Direccion direccion,
                        Telefono telefono, bool principal = false, bool activo = true)
        {
            Id = Guid.NewGuid();
            Nombre = nombre ?? throw new ArgumentNullException(nameof(nombre));
            Direccion = direccion ?? throw new ArgumentNullException(nameof(direccion));
            Telefono = telefono ?? throw new ArgumentNullException(nameof(telefono));
            Principal = principal;
            Activo = activo;

            // Domain event for creation
            AddDomainEvent(new SucursalCreadaEvent(Id, DateTime.UtcNow));
        }

        public void CambiarEstado(bool activo)
        {
            if (Activo == activo) return;
            Activo = activo;
            // could raise an event like EstadoCambiadoEvent if needed
        }

        public void CambiarPrincipal(bool principal)
        {
            if (Principal == principal) return;
            Principal = principal;
        }
    }
}
