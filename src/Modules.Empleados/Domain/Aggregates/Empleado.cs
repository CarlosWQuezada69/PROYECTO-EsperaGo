using System;
using EsperaGo.BuildingBlocks.Domain;
using EsperaGo.Modules.Empleados.Domain.ValueObjects;
using EsperaGo.Modules.Empleados.Domain.Events;

namespace EsperaGo.Modules.Empleados.Domain.Aggregates
{
    /// <summary>
    /// Aggregate root for the Employees bounded‑context.
    /// </summary>
    public class Empleado : AggregateRoot<Guid>
    {
        // Domain identifiers – no direct aggregate references to other modules
        public Guid SucursalId { get; private set; }

        // Value objects (in‑memory immutable wrappers)
        public NombreCompleto NombreCompleto { get; private set; } = default!;
        public Correo Email { get; private set; } = default!;
        public Telefono Telefono { get; private set; } = default!;
        public Especialidad Especialidad { get; private set; } = default!;
        public Area Area { get; private set; } = default!;

        // Primitive flag – indicates if the employee is enabled in the system
        public bool Activo { get; private set; }

        // EF Core constructor
        protected Empleado() {}

        /// <summary>
        /// Factory for creating a new aggregate. Raises an event after construction.
        /// </summary>
        public Empleado(NombreCompleto nombreCompleto,
                        Correo email, Telefono telefono,
                        Especialidad especialidad, Area area,
                        Guid sucursalId)
        {
            Id = Guid.NewGuid();
            NombreCompleto = nombreCompleto ?? throw new ArgumentNullException(nameof(nombreCompleto));
            Email = email ?? throw new ArgumentNullException(nameof(email));
            Telefono = telefono ?? throw new ArgumentNullException(nameof(telefono));
            Especialidad = especialidad ?? throw new ArgumentNullException(nameof(especialidad));
            Area = area ?? throw new ArgumentNullException(nameof(area));
            SucursalId = sucursalId;

            Activo = true;

            AddDomainEvent(new EmpleadoCreadoEvent(Id, DateTime.UtcNow));
        }

        public void Activar() => CambiarEstado(true);
        public void Desactivar() => CambiarEstado(false);

        public void CambiarCorreo(Correo nuevoEmail)
        {
            if (nuevoEmail == null) throw new ArgumentNullException(nameof(nuevoEmail));
            Email = nuevoEmail;
            // optional: raise event if you want to notify external systems
        }

        public void CambiarTelefono(Telefono nuevoTelefono)
        {
            Telefono = nuevoTelefono ?? throw new ArgumentNullException(nameof(nuevoTelefono));
        }

        public void CambiarEspecialidad(Especialidad nuevaEspecialidad)
        {
            Especialidad = nuevaEspecialidad ?? throw new ArgumentNullException(nameof(nuevaEspecialidad));
        }

        public void CambiarArea(Area nuevoArea)
        {
            Area = nuevoArea ?? throw new ArgumentNullException(nameof(nuevoArea));
        }

        public void AsignarSucursal(Guid sucursalId) => SucursalId = sucursalId;

        private void CambiarEstado(bool activo)
        {
            if (Activo == activo) return;
            Activo = activo;
            AddDomainEvent(new EstadoEmpleadoCambiadoEvent(Id, activo, DateTime.UtcNow));
        }
    }
}
