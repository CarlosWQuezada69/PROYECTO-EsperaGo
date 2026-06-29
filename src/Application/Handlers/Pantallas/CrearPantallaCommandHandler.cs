using MediatR;
using EsperaGo.Application.Commands.Pantallas;
using EsperaGo.Infrastructure.Repositories.Pantallas;
using EsperaGo.Modules.Pantallas.Domain.Aggregates;
using EsperaGo.Modules.Pantallas.Domain.Events;
using EsperaGo.Modules.Pantallas.Domain.ValueObjects;
namespace EsperaGo.Application.Handlers.Pantallas;
public class CrearPantallaCommandHandler : IRequestHandler<CrearPantallaCommand, Guid>
{
    private readonly IMediator _m;
    private readonly IPantallaRepository _repository;
    public CrearPantallaCommandHandler(IMediator m, IPantallaRepository repository) { _m = m; _repository = repository; }
    public async Task<Guid> Handle(CrearPantallaCommand r, CancellationToken ct)
    {
        var p = new Pantalla(new InformacionPantalla(r.Nombre, r.Ubicacion), r.SucursalId);
        await _repository.AgregarAsync(p, ct);
        await _m.Publish(new PantallaCreadaEvent(p.Id, DateTime.UtcNow), ct);
        return p.Id;
    }
}
public class ActualizarPantallaCommandHandler : IRequestHandler<ActualizarPantallaCommand>
{
    private readonly IMediator _m;
    private readonly IPantallaRepository _repository;
    public ActualizarPantallaCommandHandler(IMediator m, IPantallaRepository repository) { _m = m; _repository = repository; }
    public async Task Handle(ActualizarPantallaCommand r, CancellationToken ct)
    {
        var p = await _repository.ObtenerPorIdAsync(r.PantallaId, ct) ?? throw new KeyNotFoundException("Pantalla no encontrada");
        await _repository.ActualizarAsync(p, ct);
        await _m.Publish(r, ct);
    }
}
public class DesactivarPantallaCommandHandler : IRequestHandler<DesactivarPantallaCommand>
{
    private readonly IMediator _m;
    private readonly IPantallaRepository _repository;
    public DesactivarPantallaCommandHandler(IMediator m, IPantallaRepository repository) { _m = m; _repository = repository; }
    public async Task Handle(DesactivarPantallaCommand r, CancellationToken ct)
    {
        var p = await _repository.ObtenerPorIdAsync(r.PantallaId, ct) ?? throw new KeyNotFoundException("Pantalla no encontrada");
        p.Desactivar();
        await _repository.ActualizarAsync(p, ct);
        await _m.Publish(r, ct);
    }
}
public class ActivarPantallaCommandHandler : IRequestHandler<ActivarPantallaCommand>
{
    private readonly IMediator _m;
    private readonly IPantallaRepository _repository;
    public ActivarPantallaCommandHandler(IMediator m, IPantallaRepository repository) { _m = m; _repository = repository; }
    public async Task Handle(ActivarPantallaCommand r, CancellationToken ct)
    {
        var p = await _repository.ObtenerPorIdAsync(r.PantallaId, ct) ?? throw new KeyNotFoundException("Pantalla no encontrada");
        p.Activar();
        await _repository.ActualizarAsync(p, ct);
        await _m.Publish(r, ct);
    }
}
