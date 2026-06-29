using EsperaGo.Modules.Sucursales.Domain.Aggregates;
using EsperaGo.Modules.Sucursales.Domain.ValueObjects;
using EsperaGo.Application.DTOs.Sucursales;

namespace EsperaGo.Application.DTOs
{
    public static class SucursalMappings
    {
        public static SucursalDto ToSucursalDto(this Sucursal sucursal)
        {
            return new SucursalDto(
                sucursal.Id,
                sucursal.Nombre,
                sucursal.Direccion,
                sucursal.Telefono,
                sucursal.Principal,
                sucursal.Activo);
        }

        public static SucursalResponse ToSucursalResponse(this Sucursal sucursal)
        {
            return new SucursalResponse(
                sucursal.Id,
                sucursal.Nombre.Valor,
                $"{sucursal.Direccion.Calle} {sucursal.Direccion.Numero}, {sucursal.Direccion.Colonia}, {sucursal.Direccion.Ciudad}",
                sucursal.Direccion.Numero,
                sucursal.Direccion.Colonia,
                sucursal.Direccion.Ciudad,
                sucursal.Telefono.Valor,
                sucursal.Principal,
                sucursal.Activo);
        }
    }
}
