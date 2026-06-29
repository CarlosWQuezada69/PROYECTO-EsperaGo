using MediatR;
using EsperaGo.Application.Commands.Mensajes;
using EsperaGo.Modules.Mensajes.Domain.Aggregates;
using EsperaGo.Modules.Mensajes.Domain.Events;
using EsperaGo.Infrastructure.Repositories.Mensajes;
namespace EsperaGo.Application.Handlers.Mensajes;
public class CrearMensajeCommandHandler : IRequestHandler<CrearMensajeCommand, Guid>
{
    private readonly IMediator _m;
    private readonly IMensajeRepository _repository;
    public CrearMensajeCommandHandler(IMediator m, IMensajeRepository repository) { _m = m; _repository = repository; }
    public async Task<Guid> Handle(CrearMensajeCommand r, CancellationToken ct)
    {
        var m = new Mensaje(r.Contenido, r.Tipo, r.UsuarioId);
        await _repository.AgregarAsync(m, ct);
        await _m.Publish(new MensajeCreadoEvent(m.Id, DateTime.UtcNow), ct);
        return m.Id;
    }
}
public class MarcarMensajeLeidoCommandHandler : IRequestHandler<MarcarMensajeLeidoCommand>
{
    private readonly IMediator _m;
    private readonly IMensajeRepository _repository;
    public MarcarMensajeLeidoCommandHandler(IMediator m, IMensajeRepository repository) { _m = m; _repository = repository; }
    public async Task Handle(MarcarMensajeLeidoCommand r, CancellationToken ct)
    {
        var mensaje = await _repository.ObtenerPorIdAsync(r.MensajeId, ct) ?? throw new KeyNotFoundException("Mensaje no encontrado");
        mensaje.MarcarLeido();
        await _repository.ActualizarAsync(mensaje, ct);
        await _m.Publish(r, ct);
    }
}
