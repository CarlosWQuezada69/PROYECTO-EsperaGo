using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using EsperaGo.Infrastructure.Data;
using EsperaGo.Modules.Empleados.Domain.Aggregates;

namespace EsperaGo.Infrastructure.Repositories.Empleados
{
    public class EmpleadoRepository : IEmpleadoRepository
    {
        private readonly EsperaGoDbContext _context;

        public EmpleadoRepository(EsperaGoDbContext context)
        {
            _context = context;
        }

        public async Task<Empleado?> ObtenerPorIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return await _context.Empleados.FindAsync(id, cancellationToken);
        }

        public async Task<IEnumerable<Empleado>> ObtenerTodosAsync(bool? activo = null, Guid? sucursalId = null, CancellationToken cancellationToken = default)
        {
            var query = _context.Empleados.AsQueryable();

            if (activo.HasValue)
                query = activo.Value ? query.Where(e => e.Activo) : query.Where(e => !e.Activo);

            if (sucursalId.HasValue)
                query = query.Where(e => e.SucursalId == sucursalId.Value);

            return await query.ToListAsync(cancellationToken);
        }

        public async Task<IEnumerable<Empleado>> BuscarPorNombreAsync(string nombre, CancellationToken cancellationToken = default)
        {
            var lowerNombre = nombre.ToLower();
            return await _context.Empleados
                .Where(e => e.NombreCompleto.Valor.ToLower().Contains(lowerNombre))
                .ToListAsync(cancellationToken);
        }

        public async Task AgregarAsync(Empleado empleado, CancellationToken cancellationToken = default)
        {
            await _context.Empleados.AddAsync(empleado, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);
        }

        public async Task ActualizarAsync(Empleado empleado, CancellationToken cancellationToken = default)
        {
            _context.Empleados.Update(empleado);
            await _context.SaveChangesAsync(cancellationToken);
        }
    }
}
