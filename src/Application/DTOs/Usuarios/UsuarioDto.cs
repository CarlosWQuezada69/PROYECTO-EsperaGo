using EsperaGo.Modules.Usuarios.Domain.ValueObjects;
namespace EsperaGo.Application.DTOs.Usuarios;
public record UsuarioDto(Guid Id, string Nombre, Email Email, string Rol, bool Activo);
public record UsuarioResponse(Guid Id, string Nombre, string Email, string Rol, bool Activo);
