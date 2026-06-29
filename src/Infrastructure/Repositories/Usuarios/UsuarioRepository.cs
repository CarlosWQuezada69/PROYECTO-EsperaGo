using Microsoft.EntityFrameworkCore;
using EsperaGo.Infrastructure.Data;
using EsperaGo.Modules.Usuarios.Domain.Aggregates;
namespace EsperaGo.Infrastructure.Repositories.Usuarios;
public class UsuarioRepository : IUsuarioRepository
{
    private readonly EsperaGoDbContext _context;
    public UsuarioRepository(EsperaGoDbContext context) { _context = context; }
    public async Task<Usuario?> ObtenerPorIdAsync(Guid id, CancellationToken ct = default) => await _context.Set<Usuario>().FindAsync(id, ct);
    public async Task<IEnumerable<Usuario>> ObtenerTodosAsync(bool? activo = null, CancellationToken ct = default)
    {
        var q = _context.Set<Usuario>().AsQueryable();
        if (activo.HasValue) q = activo.Value ? q.Where(u => u.Activo) : q.Where(u => !u.Activo);
        return await q.ToListAsync(ct);
    }
    public async Task<IEnumerable<Usuario>> BuscarPorNombreAsync(string nombre, CancellationToken ct = default)
    {
        var lower = nombre.ToLower();
        return await _context.Set<Usuario>().Where(u => u.Nombre.ToLower().Contains(lower)).ToListAsync(ct);
    }
    public async Task AgregarAsync(Usuario usuario, CancellationToken cancellationToken = default)
    {
        await _context.Set<Usuario>().AddAsync(usuario, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
    }
    public async Task ActualizarAsync(Usuario usuario, CancellationToken cancellationToken = default)
    {
        _context.Set<Usuario>().Update(usuario);
        await _context.SaveChangesAsync(cancellationToken);
    }
}
