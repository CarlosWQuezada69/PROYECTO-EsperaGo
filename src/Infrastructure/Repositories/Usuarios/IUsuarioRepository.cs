using EsperaGo.Modules.Usuarios.Domain.Aggregates;
namespace EsperaGo.Infrastructure.Repositories.Usuarios;
public interface IUsuarioRepository
{
    Task<Usuario?> ObtenerPorIdAsync(Guid id, CancellationToken ct = default);
    Task<IEnumerable<Usuario>> ObtenerTodosAsync(bool? activo = null, CancellationToken ct = default);
    Task<IEnumerable<Usuario>> BuscarPorNombreAsync(string nombre, CancellationToken ct = default);
    Task AgregarAsync(Usuario usuario, CancellationToken cancellationToken = default);
    Task ActualizarAsync(Usuario usuario, CancellationToken cancellationToken = default);
}
