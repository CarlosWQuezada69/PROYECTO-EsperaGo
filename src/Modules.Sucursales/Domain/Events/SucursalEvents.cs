using System;
using EsperaGo.BuildingBlocks.Domain;

namespace EsperaGo.Modules.Sucursales.Domain.Events
{
    public record SucursalCreadaEvent(
        Guid SucursalId,
        DateTime FechaCreacion) : DomainEvent(FechaCreacion, SucursalId);

    public record EstadoSucursalCambiadoEvent(
        Guid SucursalId,
        bool NuevoEstado,
        DateTime FechaCambio) : DomainEvent(FechaCambio, SucursalId);

    public record SucursalPrincipalCambiadaEvent(
        Guid SucursalId,
        bool NuevoPrincipal,
        DateTime FechaCambio) : DomainEvent(FechaCambio, SucursalId);
}
