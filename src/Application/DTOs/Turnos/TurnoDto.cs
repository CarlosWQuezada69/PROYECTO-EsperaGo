using EsperaGo.Modules.Turnos.Domain.ValueObjects;

namespace EsperaGo.Application.DTOs.Turnos
{
    public record TurnoDto(
        Guid Id,
        Numero Numero,
        EstadoTurno Estado,
        DateTime FechaCreacion,
        DateTime? FechaLLamado,
        DateTime? FechaInicioAtencion,
        DateTime? FechaFinalizacion,
        Guid SucursalId,
        Guid ServicioId,
        Guid EmpleadoId,
        Guid EscritorioId);

    public record CrearTurnoRequest(
        int numero,
        Guid sucursalId,
        Guid servicioId,
        Guid empleadoId,
        Guid escritorioId);

    public record LlamarTurnoRequest(
        Guid turnoId,
        Guid clienteId);

    public record TurnoResponse(
        Guid Id,
        int Numero,
        string Estado,
        DateTime FechaCreacion,
        DateTime? FechaLLamado,
        DateTime? FechaInicioAtencion,
        DateTime? FechaFinalizacion,
        Guid SucursalId,
        Guid ServicioId,
        Guid EmpleadoId,
        Guid EscritorioId);
}
