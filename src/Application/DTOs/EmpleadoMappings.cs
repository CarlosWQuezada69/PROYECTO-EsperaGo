using EsperaGo.Modules.Empleados.Domain.Aggregates;
using EsperaGo.Modules.Empleados.Domain.ValueObjects;
using EsperaGo.Application.DTOs.Empleados;

namespace EsperaGo.Application.DTOs
{
    public static class EmpleadoMappings
    {
        public static EmpleadoDto ToEmpleadoDto(this Empleado empleado)
        {
            return new EmpleadoDto(
                empleado.Id,
                empleado.NombreCompleto,
                empleado.Email,
                empleado.Telefono,
                empleado.Especialidad,
                empleado.Area,
                empleado.Activo,
                empleado.SucursalId);
        }

        public static EmpleadoResponse ToEmpleadoResponse(this Empleado empleado)
        {
            return new EmpleadoResponse(
                empleado.Id,
                empleado.NombreCompleto.Valor,
                empleado.Email.Valor,
                empleado.Telefono.Valor,
                empleado.Especialidad.Valor,
                empleado.Area.Valor,
                empleado.Activo,
                empleado.SucursalId);
        }
    }
}
