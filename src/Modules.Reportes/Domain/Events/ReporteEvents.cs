using EsperaGo.BuildingBlocks.Domain;
namespace EsperaGo.Modules.Reportes.Domain.Events;
public record ReporteGeneradoEvent(Guid ReporteId, DateTime FechaGeneracion) : DomainEvent(FechaGeneracion, ReporteId);
