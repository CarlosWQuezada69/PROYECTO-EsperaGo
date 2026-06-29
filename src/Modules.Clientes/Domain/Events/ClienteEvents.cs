using EsperaGo.BuildingBlocks.Domain;
namespace EsperaGo.Modules.Clientes.Domain.Events;
public record ClienteCreadoEvent(Guid ClienteId, DateTime FechaCreacion) : DomainEvent(FechaCreacion, ClienteId);
public record ClienteEstadoCambiadoEvent(Guid ClienteId, bool Activo, DateTime FechaCambio) : DomainEvent(FechaCambio, ClienteId);
