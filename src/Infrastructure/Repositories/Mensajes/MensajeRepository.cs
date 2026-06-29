using Microsoft.EntityFrameworkCore;
using EsperaGo.Infrastructure.Data;
using EsperaGo.Modules.Mensajes.Domain.Aggregates;
namespace EsperaGo.Infrastructure.Repositories.Mensajes;
public class MensajeRepository : IMensajeRepository
{
    private readonly EsperaGoDbContext _context;
    public MensajeRepository(EsperaGoDbContext context) { _context = context; }
    public async Task<Mensaje?> ObtenerPorIdAsync(Guid id, CancellationToken ct = default) => await _context.Set<Mensaje>().FindAsync(id, ct);
    public async Task<IEnumerable<Mensaje>> ObtenerTodosAsync(bool? leido = null, CancellationToken ct = default)
    {
        var q = _context.Set<Mensaje>().AsQueryable();
        if (leido.HasValue) q = leido.Value ? q.Where(m => m.Leido) : q.Where(m => !m.Leido);
        return await q.ToListAsync(ct);
    }
    public async Task<IEnumerable<Mensaje>> ObtenerPorUsuarioAsync(Guid usuarioId, bool? leido = null, CancellationToken ct = default)
    {
        var q = _context.Set<Mensaje>().Where(m => m.UsuarioId == usuarioId);
        if (leido.HasValue) q = leido.Value ? q.Where(m => m.Leido) : q.Where(m => !m.Leido);
        return await q.ToListAsync(ct);
    }
    public async Task AgregarAsync(Mensaje mensaje, CancellationToken cancellationToken = default)
    {
        await _context.Set<Mensaje>().AddAsync(mensaje, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
    }
    public async Task ActualizarAsync(Mensaje mensaje, CancellationToken cancellationToken = default)
    {
        _context.Set<Mensaje>().Update(mensaje);
        await _context.SaveChangesAsync(cancellationToken);
    }
}
