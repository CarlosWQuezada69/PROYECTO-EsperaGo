using EsperaGo.Modules.Clientes.Domain.Aggregates;
namespace EsperaGo.Infrastructure.Repositories.Clientes;
public interface IClienteRepository
{
    Task<Cliente?> ObtenerPorIdAsync(Guid id, CancellationToken ct = default);
    Task<IEnumerable<Cliente>> ObtenerTodosAsync(bool? activo = null, CancellationToken ct = default);
    Task AgregarAsync(Cliente cliente, CancellationToken cancellationToken = default);
    Task ActualizarAsync(Cliente cliente, CancellationToken cancellationToken = default);
}
