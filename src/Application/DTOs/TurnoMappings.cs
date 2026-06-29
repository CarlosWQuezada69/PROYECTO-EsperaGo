using EsperaGo.Modules.Turnos.Domain.Aggregates;
using EsperaGo.Modules.Turnos.Domain.ValueObjects;
using EsperaGo.Application.DTOs.Turnos;

namespace EsperaGo.Application.DTOs
{
    public static class TurnoMappings
    {
        public static TurnoDto ToTurnoDto(this Turno turno)
        {
            return new TurnoDto(
                turno.Id,
                turno.Numero,
                turno.Estado,
                turno.FechaCreacion,
                turno.FechaLLamado,
                turno.FechaInicioAtencion,
                turno.FechaFinalizacion,
                turno.SucursalId,
                turno.ServicioId,
                turno.EmpleadoId,
                turno.EscritorioId);
        }

        public static TurnoResponse ToTurnoResponse(this Turno turno)
        {
            return new TurnoResponse(
                turno.Id,
                turno.Numero.Value,
                turno.Estado.Current.ToString(),
                turno.FechaCreacion,
                turno.FechaLLamado,
                turno.FechaInicioAtencion,
                turno.FechaFinalizacion,
                turno.SucursalId,
                turno.ServicioId,
                turno.EmpleadoId,
                turno.EscritorioId);
        }
    }
}
