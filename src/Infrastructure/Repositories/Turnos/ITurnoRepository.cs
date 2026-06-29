using System.Collections.Generic;
using System.Threading.Tasks;
using EsperaGo.Modules.Turnos.Domain.Aggregates;

namespace EsperaGo.Infrastructure.Repositories.Turnos
{
    public interface ITurnoRepository
    {
        Task<Turno?> ObtenerPorIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task<IEnumerable<Turno>> ObtenerTodosAsync(bool? estado = null, Guid? sucursalId = null, Guid? empleadoId = null, DateTime? fechaDesde = null, DateTime? fechaHasta = null, CancellationToken cancellationToken = default);
        Task<IEnumerable<Turno>> BuscarPorNumeroAsync(int numero, CancellationToken cancellationToken = default);
        Task<IEnumerable<Turno>> ObtenerAtendiendoAsync(Guid? empleadoId = null, DateTime? fechaDesde = null, DateTime? fechaHasta = null, CancellationToken cancellationToken = default);
        Task<IEnumerable<Turno>> ObtenerPorSucursalAsync(Guid sucursalId, DateTime? fechaDesde = null, DateTime? fechaHasta = null, CancellationToken cancellationToken = default);
    Task AgregarAsync(Turno turno, CancellationToken cancellationToken = default);
    Task ActualizarAsync(Turno turno, CancellationToken cancellationToken = default);
    }
}
