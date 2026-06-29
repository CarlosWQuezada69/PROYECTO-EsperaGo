using EsperaGo.BuildingBlocks.Domain;
namespace EsperaGo.Modules.Horarios.Domain.ValueObjects;
public sealed class RangoHorario : ValueObject
{
    public DateTime HoraInicio { get; }
    public DateTime HoraFin { get; }
    public RangoHorario(DateTime horaInicio, DateTime horaFin)
    {
        if (horaInicio >= horaFin) throw new ArgumentException("HoraInicio debe ser anterior a HoraFin");
        HoraInicio = horaInicio;
        HoraFin = horaFin;
    }
    protected override IEnumerable<object?> GetEqualityComponents() { yield return HoraInicio; yield return HoraFin; }
}
