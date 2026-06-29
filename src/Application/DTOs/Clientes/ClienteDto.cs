using EsperaGo.Modules.Clientes.Domain.ValueObjects;
namespace EsperaGo.Application.DTOs.Clientes;
public record ClienteDto(Guid Id, NombreCliente Nombre, EmailCliente Email, TelefonoCliente Telefono, bool Activo);
public record ClienteResponse(Guid Id, string Nombre, string Email, string Telefono, bool Activo);
