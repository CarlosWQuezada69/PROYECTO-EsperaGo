using EsperaGo.Modules.Clientes.Domain.Aggregates;
using EsperaGo.Modules.Clientes.Domain.ValueObjects;
using EsperaGo.Application.DTOs.Clientes;
namespace EsperaGo.Application.DTOs;
public static class ClienteMappings
{
    public static ClienteDto ToClienteDto(this Cliente c) => new(c.Id, c.Nombre, c.Email, c.Telefono, c.Activo);
    public static ClienteResponse ToClienteResponse(this Cliente c) => new(c.Id, c.Nombre.Valor, c.Email.Valor, c.Telefono.Valor, c.Activo);
}
