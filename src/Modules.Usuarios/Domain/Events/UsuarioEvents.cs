using EsperaGo.BuildingBlocks.Domain;
namespace EsperaGo.Modules.Usuarios.Domain.Events;
public record UsuarioCreadoEvent(Guid UsuarioId, DateTime FechaCreacion) : DomainEvent(FechaCreacion, UsuarioId);
public record UsuarioEstadoCambiadoEvent(Guid UsuarioId, bool Activo, DateTime FechaCambio) : DomainEvent(FechaCambio, UsuarioId);
public record UsuarioRolCambiadoEvent(Guid UsuarioId, string NuevoRol, DateTime FechaCambio) : DomainEvent(FechaCambio, UsuarioId);
