using MediatR;
namespace EsperaGo.Application.Commands.Horarios;
public class CrearHorarioCommand : IRequest<Guid>
{
    public string DiaSemana { get; set; } = default!;
    public DateTime HoraInicio { get; set; }
    public DateTime HoraFin { get; set; }
}
public class ActualizarHorarioCommand : IRequest { public Guid HorarioId { get; set; } public string? DiaSemana { get; set; } public DateTime? HoraInicio { get; set; } public DateTime? HoraFin { get; set; } }
public class DesactivarHorarioCommand : IRequest { public Guid HorarioId { get; set; } }
public class ActivarHorarioCommand : IRequest { public Guid HorarioId { get; set; } }
