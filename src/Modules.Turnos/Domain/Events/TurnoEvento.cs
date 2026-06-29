using System;
using EsperaGo.BuildingBlocks.Domain;
using EsperaGo.Modules.Turnos.Domain.Enums;

namespace EsperaGo.Modules.Turnos.Domain.Events
{
    public record TurnoEvento(
        Guid TurnoId,
        TipoEventTurno Tipo) : DomainEvent(DateTime.UtcNow, TurnoId);
}
