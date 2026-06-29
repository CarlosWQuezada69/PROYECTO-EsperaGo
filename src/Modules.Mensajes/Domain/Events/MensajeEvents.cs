using EsperaGo.BuildingBlocks.Domain;
namespace EsperaGo.Modules.Mensajes.Domain.Events;
public record MensajeCreadoEvent(Guid MensajeId, DateTime FechaCreacion) : DomainEvent(FechaCreacion, MensajeId);
public record MensajeLeidoEvent(Guid MensajeId, DateTime FechaLeido) : DomainEvent(FechaLeido, MensajeId);
