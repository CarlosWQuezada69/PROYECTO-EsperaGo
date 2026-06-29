using Microsoft.EntityFrameworkCore;
using EsperaGo.Infrastructure.Data;
using EsperaGo.Modules.Pantallas.Domain.Aggregates;
namespace EsperaGo.Infrastructure.Repositories.Pantallas;
public class PantallaRepository : IPantallaRepository
{
    private readonly EsperaGoDbContext _context;
    public PantallaRepository(EsperaGoDbContext context) { _context = context; }
    public async Task<Pantalla?> ObtenerPorIdAsync(Guid id, CancellationToken ct = default) => await _context.Set<Pantalla>().FindAsync(id, ct);
    public async Task<IEnumerable<Pantalla>> ObtenerTodosAsync(bool? activo = null, CancellationToken ct = default)
    {
        var q = _context.Set<Pantalla>().AsQueryable();
        if (activo.HasValue) q = activo.Value ? q.Where(p => p.Activo) : q.Where(p => !p.Activo);
        return await q.ToListAsync(ct);
    }
    public async Task<IEnumerable<Pantalla>> ObtenerPorSucursalAsync(Guid sucursalId, CancellationToken ct = default) =>
        await _context.Set<Pantalla>().Where(p => p.SucursalId == sucursalId).ToListAsync(ct);
    public async Task AgregarAsync(Pantalla pantalla, CancellationToken ct = default)
    {
        await _context.Set<Pantalla>().AddAsync(pantalla, ct);
        await _context.SaveChangesAsync(ct);
    }
    public async Task ActualizarAsync(Pantalla pantalla, CancellationToken ct = default)
    {
        _context.Set<Pantalla>().Update(pantalla);
        await _context.SaveChangesAsync(ct);
    }
}
