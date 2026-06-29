using EsperaGo.BuildingBlocks.Domain;

namespace EsperaGo.Modules.Servicios.Domain.Events
{
    public record ServicioCreadoEvent(Guid ServicioId, DateTime FechaCreacion) : DomainEvent(FechaCreacion, ServicioId);
    public record ServicioActualizadoEvent(Guid ServicioId, DateTime FechaActualizacion) : DomainEvent(FechaActualizacion, ServicioId);
    public record ServicioEstadoCambiadoEvent(Guid ServicioId, bool NuevoEstado, DateTime FechaCambio) : DomainEvent(FechaCambio, ServicioId);
}
