using EsperaGo.Modules.Pantallas.Domain.Aggregates;
namespace EsperaGo.Infrastructure.Repositories.Pantallas;
public interface IPantallaRepository
{
    Task<Pantalla?> ObtenerPorIdAsync(Guid id, CancellationToken ct = default);
    Task<IEnumerable<Pantalla>> ObtenerTodosAsync(bool? activo = null, CancellationToken ct = default);
    Task<IEnumerable<Pantalla>> ObtenerPorSucursalAsync(Guid sucursalId, CancellationToken ct = default);
    Task AgregarAsync(Pantalla pantalla, CancellationToken ct = default);
    Task ActualizarAsync(Pantalla pantalla, CancellationToken ct = default);
}
