using EsperaGo.BuildingBlocks.Domain;
namespace EsperaGo.Modules.Pantallas.Domain.Events;
public record PantallaCreadaEvent(Guid PantallaId, DateTime FechaCreacion) : DomainEvent(FechaCreacion, PantallaId);
public record PantallaEstadoCambiadoEvent(Guid PantallaId, bool Activo, DateTime FechaCambio) : DomainEvent(FechaCambio, PantallaId);
