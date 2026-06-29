using EsperaGo.BuildingBlocks.Domain;
using EsperaGo.Modules.Usuarios.Domain.ValueObjects;
using EsperaGo.Modules.Usuarios.Domain.Events;
namespace EsperaGo.Modules.Usuarios.Domain.Aggregates;
public class Usuario : AggregateRoot<Guid>
{
    public string Nombre { get; private set; } = default!;
    public Email Email { get; private set; } = default!;
    public string Rol { get; private set; } = default!;
    public string PasswordHash { get; private set; } = default!;
    public bool Activo { get; private set; }
    protected Usuario() {}
    public Usuario(string nombre, Email email, string rol, string passwordHash)
    {
        if (string.IsNullOrWhiteSpace(nombre)) throw new ArgumentNullException(nameof(nombre));
        if (string.IsNullOrWhiteSpace(rol)) throw new ArgumentNullException(nameof(rol));
        if (string.IsNullOrWhiteSpace(passwordHash)) throw new ArgumentNullException(nameof(passwordHash));
        Id = Guid.NewGuid();
        Nombre = nombre.Trim();
        Email = email ?? throw new ArgumentNullException(nameof(email));
        Rol = rol.Trim();
        PasswordHash = passwordHash;
        Activo = true;
        AddDomainEvent(new UsuarioCreadoEvent(Id, DateTime.UtcNow));
    }
    public void Activar() { if (!Activo) { Activo = true; AddDomainEvent(new UsuarioEstadoCambiadoEvent(Id, true, DateTime.UtcNow)); } }
    public void Desactivar() { if (Activo) { Activo = false; AddDomainEvent(new UsuarioEstadoCambiadoEvent(Id, false, DateTime.UtcNow)); } }
    public void CambiarRol(string nuevoRol)
    {
        if (string.IsNullOrWhiteSpace(nuevoRol)) throw new ArgumentNullException(nameof(nuevoRol));
        Rol = nuevoRol.Trim();
        AddDomainEvent(new UsuarioRolCambiadoEvent(Id, Rol, DateTime.UtcNow));
    }
}
