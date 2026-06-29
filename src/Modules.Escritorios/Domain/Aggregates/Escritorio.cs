using EsperaGo.BuildingBlocks.Domain;
using EsperaGo.Modules.Escritorios.Domain.ValueObjects;
using EsperaGo.Modules.Escritorios.Domain.Events;

namespace EsperaGo.Modules.Escritorios.Domain.Aggregates
{
    public class Escritorio : AggregateRoot<Guid>
    {
        public Informacion Informacion { get; private set; } = default!;
        public Nivel Nivel { get; private set; } = default!;
        public Categoria Categoria { get; private set; } = default!;
        public Guid EmpleadoId { get; private set; }
        public bool Activo { get; private set; }
        public bool Descanso { get; private set; }
        public bool EstaDisponible { get; private set; }
        public Guid SucursalId { get; private set; }
        public Guid ServicioId { get; private set; }

        protected Escritorio() { }

        public Escritorio(Informacion informacion, Nivel nivel, Categoria categoria, Guid empleadoId, Guid sucursalId, Guid servicioId)
        {
            Id = Guid.NewGuid();
            Informacion = informacion ?? throw new ArgumentNullException(nameof(informacion));
            Nivel = nivel ?? throw new ArgumentNullException(nameof(nivel));
            Categoria = categoria ?? throw new ArgumentNullException(nameof(categoria));
            EmpleadoId = empleadoId;
            SucursalId = sucursalId;
            ServicioId = servicioId;
            Activo = true;
            Descanso = false;
            EstaDisponible = true;
            AddDomainEvent(new EscritorioCreadoEvent(Id, DateTime.UtcNow));
        }

        public void Activar() { if (!Activo) { Activo = true; AddDomainEvent(new EscritorioEstadoCambiadoEvent(Id, true, DateTime.UtcNow)); } }
        public void Desactivar() { if (Activo) { Activo = false; EstaDisponible = false; AddDomainEvent(new EscritorioEstadoCambiadoEvent(Id, false, DateTime.UtcNow)); } }
        public void CambiarCategoria(Categoria nueva) { Categoria = nueva ?? throw new ArgumentNullException(nameof(nueva)); }
        public void CambiarNivel(Nivel nuevo) { Nivel = nuevo ?? throw new ArgumentNullException(nameof(nuevo)); }
        public void CambiarInformacion(Informacion nueva) { Informacion = nueva ?? throw new ArgumentNullException(nameof(nueva)); }
        public void Descansar() { if (!Descanso) { Descanso = true; EstaDisponible = false; } }
        public void NoDescansar() { if (Descanso) { Descanso = false; if (Activo) EstaDisponible = true; } }
        public void NoDisponible() { if (EstaDisponible) { EstaDisponible = false; AddDomainEvent(new EscritorioDisponibilidadCambiadaEvent(Id, false, DateTime.UtcNow)); } }
        public void Disponible() { if (!EstaDisponible && Activo && !Descanso) { EstaDisponible = true; AddDomainEvent(new EscritorioDisponibilidadCambiadaEvent(Id, true, DateTime.UtcNow)); } }
    }
}
