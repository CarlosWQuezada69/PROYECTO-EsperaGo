using Microsoft.EntityFrameworkCore;
using EsperaGo.Infrastructure.Data;
using EsperaGo.Modules.Escritorios.Domain.Aggregates;

namespace EsperaGo.Infrastructure.Repositories.Escritorios
{
    public class EscritorioRepository : IEscritorioRepository
    {
        private readonly EsperaGoDbContext _context;

        public EscritorioRepository(EsperaGoDbContext context) { _context = context; }

        public async Task<Escritorio?> ObtenerPorIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return await _context.Set<Escritorio>().FindAsync(new object[] { id }, cancellationToken);
        }

        public async Task<IEnumerable<Escritorio>> ObtenerTodosAsync(bool? activo = null, bool? disponible = null, CancellationToken cancellationToken = default)
        {
            var q = _context.Set<Escritorio>().AsQueryable();
            if (activo.HasValue) q = activo.Value ? q.Where(e => e.Activo) : q.Where(e => !e.Activo);
            if (disponible.HasValue) q = disponible.Value ? q.Where(e => e.EstaDisponible) : q.Where(e => !e.EstaDisponible);
            return await q.ToListAsync(cancellationToken);
        }

        public async Task<IEnumerable<Escritorio>> ObtenerPorSucursalAsync(Guid sucursalId, CancellationToken cancellationToken = default)
        {
            return await _context.Set<Escritorio>().Where(e => e.SucursalId == sucursalId).ToListAsync(cancellationToken);
        }

        public async Task AgregarAsync(Escritorio escritorio, CancellationToken cancellationToken = default)
        {
            await _context.Set<Escritorio>().AddAsync(escritorio, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);
        }

        public async Task ActualizarAsync(Escritorio escritorio, CancellationToken cancellationToken = default)
        {
            _context.Set<Escritorio>().Update(escritorio);
            await _context.SaveChangesAsync(cancellationToken);
        }
    }
}
