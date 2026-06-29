using EsperaGo.Modules.Escritorios.Domain.Aggregates;

namespace EsperaGo.Infrastructure.Repositories.Escritorios
{
    public interface IEscritorioRepository
    {
        Task<Escritorio?> ObtenerPorIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task<IEnumerable<Escritorio>> ObtenerTodosAsync(bool? activo = null, bool? disponible = null, CancellationToken cancellationToken = default);
        Task<IEnumerable<Escritorio>> ObtenerPorSucursalAsync(Guid sucursalId, CancellationToken cancellationToken = default);
        Task AgregarAsync(Escritorio escritorio, CancellationToken cancellationToken = default);
        Task ActualizarAsync(Escritorio escritorio, CancellationToken cancellationToken = default);
    }
}
