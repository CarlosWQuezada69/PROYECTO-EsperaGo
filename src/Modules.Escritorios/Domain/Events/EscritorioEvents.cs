using EsperaGo.BuildingBlocks.Domain;

namespace EsperaGo.Modules.Escritorios.Domain.Events
{
    public record EscritorioCreadoEvent(Guid EscritorioId, DateTime FechaCreacion) : DomainEvent(FechaCreacion, EscritorioId);
    public record EscritorioEstadoCambiadoEvent(Guid EscritorioId, bool Activo, DateTime FechaCambio) : DomainEvent(FechaCambio, EscritorioId);
    public record EscritorioDisponibilidadCambiadaEvent(Guid EscritorioId, bool Disponible, DateTime FechaCambio) : DomainEvent(FechaCambio, EscritorioId);
}
