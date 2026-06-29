using System;
using EsperaGo.BuildingBlocks.Domain;
using EsperaGo.Modules.Empleados.Domain.ValueObjects;

namespace EsperaGo.Modules.Empleados.Domain.Events
{
    public record EmpleadoCreadoEvent(
        Guid EmpleadoId,
        DateTime FechaCreacion) : DomainEvent(FechaCreacion, EmpleadoId);

    public record EstadoEmpleadoCambiadoEvent(
        Guid EmpleadoId,
        bool NuevoEstado,
        DateTime FechaCambio) : DomainEvent(FechaCambio, EmpleadoId);

    public record CorreoCambiadoEvent(
        Guid EmpleadoId,
        Correo NuevoCorreo,
        DateTime FechaCambio) : DomainEvent(FechaCambio, EmpleadoId);

    public record TelefonoCambiadoEvent(
        Guid EmpleadoId,
        Telefono NuevoTelefono,
        DateTime FechaCambio) : DomainEvent(FechaCambio, EmpleadoId);

    public record EspecialidadCambiadaEvent(
        Guid EmpleadoId,
        Especialidad NuevaEspecialidad,
        DateTime FechaCambio) : DomainEvent(FechaCambio, EmpleadoId);

    public record AreaCambiadaEvent(
        Guid EmpleadoId,
        Area NuevaArea,
        DateTime FechaCambio) : DomainEvent(FechaCambio, EmpleadoId);

    public record SucursalAsignadaEvent(
        Guid EmpleadoId,
        Guid SucursalId,
        DateTime FechaCambio) : DomainEvent(FechaCambio, EmpleadoId);
}
