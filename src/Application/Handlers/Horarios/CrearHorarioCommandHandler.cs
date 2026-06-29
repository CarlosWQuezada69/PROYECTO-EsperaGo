using MediatR;
using EsperaGo.Application.Commands.Horarios;
using EsperaGo.Infrastructure.Repositories.Horarios;
using EsperaGo.Modules.Horarios.Domain.Aggregates;
using EsperaGo.Modules.Horarios.Domain.Events;
using EsperaGo.Modules.Horarios.Domain.ValueObjects;
namespace EsperaGo.Application.Handlers.Horarios;
public class CrearHorarioCommandHandler : IRequestHandler<CrearHorarioCommand, Guid>
{
    private readonly IMediator _m;
    private readonly IHorarioRepository _repository;
    public CrearHorarioCommandHandler(IMediator m, IHorarioRepository repository) { _m = m; _repository = repository; }
    public async Task<Guid> Handle(CrearHorarioCommand r, CancellationToken ct)
    {
        var h = new Horario(r.DiaSemana, new RangoHorario(r.HoraInicio, r.HoraFin));
        await _repository.AgregarAsync(h, ct);
        await _m.Publish(new HorarioCreadoEvent(h.Id, DateTime.UtcNow), ct);
        return h.Id;
    }
}
public class ActualizarHorarioCommandHandler : IRequestHandler<ActualizarHorarioCommand>
{
    private readonly IMediator _m;
    private readonly IHorarioRepository _repository;
    public ActualizarHorarioCommandHandler(IMediator m, IHorarioRepository repository) { _m = m; _repository = repository; }
    public async Task Handle(ActualizarHorarioCommand r, CancellationToken ct)
    {
        var h = await _repository.ObtenerPorIdAsync(r.HorarioId, ct) ?? throw new KeyNotFoundException("Horario no encontrado");
        if (r.HoraInicio.HasValue || r.HoraFin.HasValue)
        {
            var inicio = r.HoraInicio ?? h.RangoHorario.HoraInicio;
            var fin = r.HoraFin ?? h.RangoHorario.HoraFin;
            h.CambiarHora(new RangoHorario(inicio, fin));
        }
        await _repository.ActualizarAsync(h, ct);
        await _m.Publish(r, ct);
    }
}
public class DesactivarHorarioCommandHandler : IRequestHandler<DesactivarHorarioCommand>
{
    private readonly IMediator _m;
    private readonly IHorarioRepository _repository;
    public DesactivarHorarioCommandHandler(IMediator m, IHorarioRepository repository) { _m = m; _repository = repository; }
    public async Task Handle(DesactivarHorarioCommand r, CancellationToken ct)
    {
        var h = await _repository.ObtenerPorIdAsync(r.HorarioId, ct) ?? throw new KeyNotFoundException("Horario no encontrado");
        h.Desactivar();
        await _repository.ActualizarAsync(h, ct);
        await _m.Publish(r, ct);
    }
}
public class ActivarHorarioCommandHandler : IRequestHandler<ActivarHorarioCommand>
{
    private readonly IMediator _m;
    private readonly IHorarioRepository _repository;
    public ActivarHorarioCommandHandler(IMediator m, IHorarioRepository repository) { _m = m; _repository = repository; }
    public async Task Handle(ActivarHorarioCommand r, CancellationToken ct)
    {
        var h = await _repository.ObtenerPorIdAsync(r.HorarioId, ct) ?? throw new KeyNotFoundException("Horario no encontrado");
        h.Activar();
        await _repository.ActualizarAsync(h, ct);
        await _m.Publish(r, ct);
    }
}
