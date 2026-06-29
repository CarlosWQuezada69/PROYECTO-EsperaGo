using MediatR;
using EsperaGo.Application.Commands.Clientes;
using EsperaGo.Modules.Clientes.Domain.Aggregates;
using EsperaGo.Modules.Clientes.Domain.Events;
using EsperaGo.Modules.Clientes.Domain.ValueObjects;
using EsperaGo.Infrastructure.Repositories.Clientes;
namespace EsperaGo.Application.Handlers.Clientes;
public class CrearClienteCommandHandler : IRequestHandler<CrearClienteCommand, Guid>
{
    private readonly IMediator _m;
    private readonly IClienteRepository _repository;
    public CrearClienteCommandHandler(IMediator m, IClienteRepository repository) { _m = m; _repository = repository; }
    public async Task<Guid> Handle(CrearClienteCommand r, CancellationToken ct)
    {
        var c = new Cliente(new NombreCliente(r.Nombre), new EmailCliente(r.Email), new TelefonoCliente(r.Telefono));
        await _repository.AgregarAsync(c, ct);
        await _m.Publish(new ClienteCreadoEvent(c.Id, DateTime.UtcNow), ct);
        return c.Id;
    }
}
public class DesactivarClienteCommandHandler : IRequestHandler<DesactivarClienteCommand>
{
    private readonly IMediator _m;
    private readonly IClienteRepository _repository;
    public DesactivarClienteCommandHandler(IMediator m, IClienteRepository repository) { _m = m; _repository = repository; }
    public async Task Handle(DesactivarClienteCommand r, CancellationToken ct)
    {
        var c = await _repository.ObtenerPorIdAsync(r.ClienteId, ct) ?? throw new KeyNotFoundException("Cliente no encontrado");
        c.Desactivar();
        await _repository.ActualizarAsync(c, ct);
        await _m.Publish(r, ct);
    }
}
public class ActivarClienteCommandHandler : IRequestHandler<ActivarClienteCommand>
{
    private readonly IMediator _m;
    private readonly IClienteRepository _repository;
    public ActivarClienteCommandHandler(IMediator m, IClienteRepository repository) { _m = m; _repository = repository; }
    public async Task Handle(ActivarClienteCommand r, CancellationToken ct)
    {
        var c = await _repository.ObtenerPorIdAsync(r.ClienteId, ct) ?? throw new KeyNotFoundException("Cliente no encontrado");
        c.Activar();
        await _repository.ActualizarAsync(c, ct);
        await _m.Publish(r, ct);
    }
}
