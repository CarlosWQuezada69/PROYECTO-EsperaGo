using Microsoft.EntityFrameworkCore;
using EsperaGo.Infrastructure.Data;
using EsperaGo.Modules.Clientes.Domain.Aggregates;
namespace EsperaGo.Infrastructure.Repositories.Clientes;
public class ClienteRepository : IClienteRepository
{
    private readonly EsperaGoDbContext _context;
    public ClienteRepository(EsperaGoDbContext context) { _context = context; }
    public async Task<Cliente?> ObtenerPorIdAsync(Guid id, CancellationToken ct = default) => await _context.Set<Cliente>().FindAsync(id, ct);
    public async Task<IEnumerable<Cliente>> ObtenerTodosAsync(bool? activo = null, CancellationToken ct = default)
    {
        var q = _context.Set<Cliente>().AsQueryable();
        if (activo.HasValue) q = activo.Value ? q.Where(c => c.Activo) : q.Where(c => !c.Activo);
        return await q.ToListAsync(ct);
    }
    public async Task AgregarAsync(Cliente cliente, CancellationToken cancellationToken = default)
    {
        await _context.Set<Cliente>().AddAsync(cliente, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
    }
    public async Task ActualizarAsync(Cliente cliente, CancellationToken cancellationToken = default)
    {
        _context.Set<Cliente>().Update(cliente);
        await _context.SaveChangesAsync(cancellationToken);
    }
}
