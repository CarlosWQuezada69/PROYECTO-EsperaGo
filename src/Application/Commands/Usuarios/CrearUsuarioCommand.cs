using MediatR;
namespace EsperaGo.Application.Commands.Usuarios;
public class CrearUsuarioCommand : IRequest<Guid>
{
    public string Nombre { get; set; } = default!;
    public string Email { get; set; } = default!;
    public string Rol { get; set; } = default!;
    public string Password { get; set; } = default!;
}
public class ActualizarUsuarioCommand : IRequest { public Guid UsuarioId { get; set; } public string? Nombre { get; set; } public string? Email { get; set; } public string? Rol { get; set; } }
public class DesactivarUsuarioCommand : IRequest { public Guid UsuarioId { get; set; } }
public class ActivarUsuarioCommand : IRequest { public Guid UsuarioId { get; set; } }
