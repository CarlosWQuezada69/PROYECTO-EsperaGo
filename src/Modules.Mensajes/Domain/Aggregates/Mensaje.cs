using EsperaGo.BuildingBlocks.Domain;
using EsperaGo.Modules.Mensajes.Domain.Enums;
using EsperaGo.Modules.Mensajes.Domain.Events;
namespace EsperaGo.Modules.Mensajes.Domain.Aggregates;
public class Mensaje : AggregateRoot<Guid>
{
    public string Contenido { get; private set; } = default!;
    public TipoMensaje Tipo { get; private set; }
    public DateTime FechaEnvio { get; private set; }
    public bool Leido { get; private set; }
    public Guid UsuarioId { get; private set; }
    protected Mensaje() {}
    public Mensaje(string contenido, TipoMensaje tipo, Guid usuarioId)
    {
        if (string.IsNullOrWhiteSpace(contenido)) throw new ArgumentNullException(nameof(contenido));
        Id = Guid.NewGuid();
        Contenido = contenido.Trim();
        Tipo = tipo;
        UsuarioId = usuarioId;
        FechaEnvio = DateTime.UtcNow;
        Leido = false;
        AddDomainEvent(new MensajeCreadoEvent(Id, DateTime.UtcNow));
    }
    public void MarcarLeido()
    {
        if (!Leido) { Leido = true; AddDomainEvent(new MensajeLeidoEvent(Id, DateTime.UtcNow)); }
    }
}
