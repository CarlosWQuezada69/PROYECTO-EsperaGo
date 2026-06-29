using EsperaGo.Modules.Sucursales.Domain.ValueObjects;

namespace EsperaGo.Application.DTOs.Sucursales
{
    public record SucursalDto(
        Guid Id,
        Nombre Nombre,
        Direccion Direccion,
        Telefono Telefono,
        bool Principal,
        bool Activo);

    public record CrearSucursalRequest(
        string nombre,
        string calle,
        int numero,
        string colonia,
        string ciudad,
        string telefono,
        bool principal = false);

    public record ActualizarSucursalRequest(
        string? nombre = null,
        string? calle = null,
        int? numero = null,
        string? colonia = null,
        string? ciudad = null,
        string? telefono = null,
        bool? principal = null);

    public record SucursalResponse(
        Guid Id,
        string Nombre,
        string Calle,
        int Numero,
        string Colonia,
        string Ciudad,
        string Telefono,
        bool Principal,
        bool Activo);
}
