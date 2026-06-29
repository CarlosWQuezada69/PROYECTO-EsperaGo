using EsperaGo.Modules.Usuarios.Domain.Aggregates;
using EsperaGo.Modules.Usuarios.Domain.ValueObjects;
using EsperaGo.Application.DTOs.Usuarios;
namespace EsperaGo.Application.DTOs;
public static class UsuarioMappings
{
    public static UsuarioDto ToUsuarioDto(this Usuario u) => new(u.Id, u.Nombre, u.Email, u.Rol, u.Activo);
    public static UsuarioResponse ToUsuarioResponse(this Usuario u) => new(u.Id, u.Nombre, u.Email.Valor, u.Rol, u.Activo);
}
