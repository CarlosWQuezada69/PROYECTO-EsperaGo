using EsperaGo.Modules.Empleados.Domain.ValueObjects;

namespace EsperaGo.Application.DTOs.Empleados
{
    public record EmpleadoDto(
        Guid Id,
        NombreCompleto NombreCompleto,
        Correo Email,
        Telefono Telefono,
        Especialidad Especialidad,
        Area Area,
        bool Activo,
        Guid SucursalId);

    public record CrearEmpleadoRequest(
        string nombreCompleto,
        string email,
        string telefono,
        string especialidad,
        string area,
        Guid sucursalId);

    public record ActualizarEmpleadoRequest(
        string? nombreCompleto = null,
        string? email = null,
        string? telefono = null,
        string? especialidad = null,
        string? area = null);

    public record EmpleadoResponse(
        Guid Id,
        string NombreCompleto,
        string Email,
        string Telefono,
        string Especialidad,
        string Area,
        bool Activo,
        Guid SucursalId);
}
