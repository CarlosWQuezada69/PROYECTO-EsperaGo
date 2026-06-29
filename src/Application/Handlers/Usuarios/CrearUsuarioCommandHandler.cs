using MediatR;
using EsperaGo.Application.Commands.Usuarios;
using EsperaGo.Modules.Usuarios.Domain.Aggregates;
using EsperaGo.Modules.Usuarios.Domain.Events;
using EsperaGo.Modules.Usuarios.Domain.ValueObjects;
using EsperaGo.Infrastructure.Repositories.Usuarios;
namespace EsperaGo.Application.Handlers.Usuarios;
public class CrearUsuarioCommandHandler : IRequestHandler<CrearUsuarioCommand, Guid>
{
    private readonly IMediator _m;
    private readonly IUsuarioRepository _repository;
    public CrearUsuarioCommandHandler(IMediator m, IUsuarioRepository repository) { _m = m; _repository = repository; }
    public async Task<Guid> Handle(CrearUsuarioCommand r, CancellationToken ct)
    {
        var passwordHash = BCrypt.Net.BCrypt.HashPassword(r.Password);
        var u = new Usuario(r.Nombre, new Email(r.Email), r.Rol, passwordHash);
        await _repository.AgregarAsync(u, ct);
        await _m.Publish(new UsuarioCreadoEvent(u.Id, DateTime.UtcNow), ct);
        return u.Id;
    }
}
public class ActualizarUsuarioCommandHandler : IRequestHandler<ActualizarUsuarioCommand>
{
    private readonly IMediator _m;
    private readonly IUsuarioRepository _repository;
    public ActualizarUsuarioCommandHandler(IMediator m, IUsuarioRepository repository) { _m = m; _repository = repository; }
    public async Task Handle(ActualizarUsuarioCommand r, CancellationToken ct)
    {
        var u = await _repository.ObtenerPorIdAsync(r.UsuarioId, ct) ?? throw new KeyNotFoundException("Usuario no encontrado");
        if (r.Rol is not null) u.CambiarRol(r.Rol);
        await _repository.ActualizarAsync(u, ct);
        await _m.Publish(r, ct);
    }
}
public class DesactivarUsuarioCommandHandler : IRequestHandler<DesactivarUsuarioCommand>
{
    private readonly IMediator _m;
    private readonly IUsuarioRepository _repository;
    public DesactivarUsuarioCommandHandler(IMediator m, IUsuarioRepository repository) { _m = m; _repository = repository; }
    public async Task Handle(DesactivarUsuarioCommand r, CancellationToken ct)
    {
        var u = await _repository.ObtenerPorIdAsync(r.UsuarioId, ct) ?? throw new KeyNotFoundException("Usuario no encontrado");
        u.Desactivar();
        await _repository.ActualizarAsync(u, ct);
        await _m.Publish(r, ct);
    }
}
public class ActivarUsuarioCommandHandler : IRequestHandler<ActivarUsuarioCommand>
{
    private readonly IMediator _m;
    private readonly IUsuarioRepository _repository;
    public ActivarUsuarioCommandHandler(IMediator m, IUsuarioRepository repository) { _m = m; _repository = repository; }
    public async Task Handle(ActivarUsuarioCommand r, CancellationToken ct)
    {
        var u = await _repository.ObtenerPorIdAsync(r.UsuarioId, ct) ?? throw new KeyNotFoundException("Usuario no encontrado");
        u.Activar();
        await _repository.ActualizarAsync(u, ct);
        await _m.Publish(r, ct);
    }
}
