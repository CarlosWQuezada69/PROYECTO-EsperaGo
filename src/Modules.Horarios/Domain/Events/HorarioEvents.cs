using EsperaGo.BuildingBlocks.Domain;
namespace EsperaGo.Modules.Horarios.Domain.Events;
public record HorarioCreadoEvent(Guid HorarioId, DateTime FechaCreacion) : DomainEvent(FechaCreacion, HorarioId);
public record HorarioEstadoCambiadoEvent(Guid HorarioId, bool NuevoEstado, DateTime FechaCambio) : DomainEvent(FechaCambio, HorarioId);
public record HorarioActualizadoEvent(Guid HorarioId, DateTime FechaActualizacion) : DomainEvent(FechaActualizacion, HorarioId);
