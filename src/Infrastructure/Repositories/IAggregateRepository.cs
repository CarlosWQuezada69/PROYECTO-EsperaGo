using System.Collections.Generic;
using System.Threading.Tasks;
using EsperaGo.Modules.Empleados.Domain.Aggregates;
using EsperaGo.Modules.Sucursales.Domain.Aggregates;
using EsperaGo.Modules.Turnos.Domain.Aggregates;

namespace EsperaGo.Infrastructure.Repositories
{
    public interface IAggregateRepository<TAggregate> where TAggregate : class
    {
        Task<TAggregate?> ObtenerPorIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task<IEnumerable<TAggregate>> ObtenerTodosAsync(CancellationToken cancellationToken = default);
    }
}
