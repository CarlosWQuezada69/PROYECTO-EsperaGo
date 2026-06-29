using EsperaGo.BuildingBlocks.Domain;
using EsperaGo.Modules.Horarios.Domain.ValueObjects;
using EsperaGo.Modules.Horarios.Domain.Events;
namespace EsperaGo.Modules.Horarios.Domain.Aggregates;
public class Horario : AggregateRoot<Guid>
{
    public string DiaSemana { get; private set; } = default!;
    public RangoHorario RangoHorario { get; private set; } = default!;
    public bool Activo { get; private set; }
    protected Horario() {}
    public Horario(string diaSemana, RangoHorario rangoHorario)
    {
        if (string.IsNullOrWhiteSpace(diaSemana)) throw new ArgumentNullException(nameof(diaSemana));
        Id = Guid.NewGuid();
        DiaSemana = diaSemana.Trim();
        RangoHorario = rangoHorario ?? throw new ArgumentNullException(nameof(rangoHorario));
        Activo = true;
        AddDomainEvent(new HorarioCreadoEvent(Id, DateTime.UtcNow));
    }
    public void Activar() { if (!Activo) { Activo = true; AddDomainEvent(new HorarioEstadoCambiadoEvent(Id, true, DateTime.UtcNow)); } }
    public void Desactivar() { if (Activo) { Activo = false; AddDomainEvent(new HorarioEstadoCambiadoEvent(Id, false, DateTime.UtcNow)); } }
    public void CambiarHora(RangoHorario nuevoRango) { RangoHorario = nuevoRango ?? throw new ArgumentNullException(nameof(nuevoRango)); AddDomainEvent(new HorarioActualizadoEvent(Id, DateTime.UtcNow)); }
}
