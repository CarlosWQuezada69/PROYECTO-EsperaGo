using EsperaGo.BuildingBlocks.Domain;
using EsperaGo.Modules.Clientes.Domain.ValueObjects;
using EsperaGo.Modules.Clientes.Domain.Events;
namespace EsperaGo.Modules.Clientes.Domain.Aggregates;
public class Cliente : AggregateRoot<Guid>
{
    public NombreCliente Nombre { get; private set; } = default!;
    public EmailCliente Email { get; private set; } = default!;
    public TelefonoCliente Telefono { get; private set; } = default!;
    public bool Activo { get; private set; }
    protected Cliente() {}
    public Cliente(NombreCliente nombre, EmailCliente email, TelefonoCliente telefono)
    {
        Id = Guid.NewGuid();
        Nombre = nombre ?? throw new ArgumentNullException(nameof(nombre));
        Email = email ?? throw new ArgumentNullException(nameof(email));
        Telefono = telefono ?? throw new ArgumentNullException(nameof(telefono));
        Activo = true;
        AddDomainEvent(new ClienteCreadoEvent(Id, DateTime.UtcNow));
    }
    public void Activar() { if (!Activo) { Activo = true; AddDomainEvent(new ClienteEstadoCambiadoEvent(Id, true, DateTime.UtcNow)); } }
    public void Desactivar() { if (Activo) { Activo = false; AddDomainEvent(new ClienteEstadoCambiadoEvent(Id, false, DateTime.UtcNow)); } }
}
