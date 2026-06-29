using EsperaGo.BuildingBlocks.Domain;
using EsperaGo.Modules.Pantallas.Domain.ValueObjects;
using EsperaGo.Modules.Pantallas.Domain.Events;
namespace EsperaGo.Modules.Pantallas.Domain.Aggregates;
public class Pantalla : AggregateRoot<Guid>
{
    public InformacionPantalla Informacion { get; private set; } = default!;
    public Guid SucursalId { get; private set; }
    public bool Activo { get; private set; }
    protected Pantalla() {}
    public Pantalla(InformacionPantalla informacion, Guid sucursalId)
    {
        Id = Guid.NewGuid();
        Informacion = informacion ?? throw new ArgumentNullException(nameof(informacion));
        SucursalId = sucursalId;
        Activo = true;
        AddDomainEvent(new PantallaCreadaEvent(Id, DateTime.UtcNow));
    }
    public void Activar() { if (!Activo) { Activo = true; AddDomainEvent(new PantallaEstadoCambiadoEvent(Id, true, DateTime.UtcNow)); } }
    public void Desactivar() { if (Activo) { Activo = false; AddDomainEvent(new PantallaEstadoCambiadoEvent(Id, false, DateTime.UtcNow)); } }
}
