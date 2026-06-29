using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using EsperaGo.Infrastructure.Data;
using EsperaGo.Modules.Turnos.Domain.Aggregates;
using EsperaGo.Modules.Turnos.Domain.Enums;

namespace EsperaGo.Infrastructure.Repositories.Turnos
{
    public class TurnoRepository : ITurnoRepository
    {
        private readonly EsperaGoDbContext _context;

        public TurnoRepository(EsperaGoDbContext context)
        {
            _context = context;
        }

        public async Task<Turno?> ObtenerPorIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return await _context.Turnos.FindAsync(id, cancellationToken);
        }

        public async Task<IEnumerable<Turno>> ObtenerTodosAsync(bool? estado = null, Guid? sucursalId = null, Guid? empleadoId = null, DateTime? fechaDesde = null, DateTime? fechaHasta = null, CancellationToken cancellationToken = default)
        {
            var query = _context.Turnos.AsQueryable();

            if (estado.HasValue)
                query = estado.Value ? query.Where(t => t.Estado.Current == EstadoTurnoEnum.Atendiendo) : query.Where(t => t.Estado.Current != EstadoTurnoEnum.Atendiendo);

            if (sucursalId.HasValue)
                query = query.Where(t => t.SucursalId == sucursalId.Value);

            if (empleadoId.HasValue)
                query = query.Where(t => t.EmpleadoId == empleadoId.Value);

            if (fechaDesde.HasValue)
                query = query.Where(t => t.FechaCreacion >= fechaDesde.Value);

            if (fechaHasta.HasValue)
                query = query.Where(t => t.FechaCreacion <= fechaHasta.Value);

            return await query.ToListAsync(cancellationToken);
        }

        public async Task<IEnumerable<Turno>> BuscarPorNumeroAsync(int numero, CancellationToken cancellationToken = default)
        {
            return await _context.Turnos
                .Where(t => t.Numero.Value == numero)
                .ToListAsync(cancellationToken);
        }

        public async Task<IEnumerable<Turno>> ObtenerAtendiendoAsync(Guid? empleadoId = null, DateTime? fechaDesde = null, DateTime? fechaHasta = null, CancellationToken cancellationToken = default)
        {
            var query = _context.Turnos.Where(t => t.Estado.Current == EstadoTurnoEnum.Atendiendo);

            if (empleadoId.HasValue)
                query = query.Where(t => t.EmpleadoId == empleadoId.Value);

            if (fechaDesde.HasValue)
                query = query.Where(t => t.FechaInicioAtencion >= fechaDesde.Value);

            if (fechaHasta.HasValue)
                query = query.Where(t => t.FechaInicioAtencion <= fechaHasta.Value);

            return await query.ToListAsync(cancellationToken);
        }

        public async Task<IEnumerable<Turno>> ObtenerPorSucursalAsync(Guid sucursalId, DateTime? fechaDesde = null, DateTime? fechaHasta = null, CancellationToken cancellationToken = default)
        {
            var query = _context.Turnos.Where(t => t.SucursalId == sucursalId);

            if (fechaDesde.HasValue)
                query = query.Where(t => t.FechaCreacion >= fechaDesde.Value);

            if (fechaHasta.HasValue)
                query = query.Where(t => t.FechaCreacion <= fechaHasta.Value);

            return await query.ToListAsync(cancellationToken);
        }

        public async Task AgregarAsync(Turno turno, CancellationToken cancellationToken = default)
        {
            await _context.Turnos.AddAsync(turno, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);
        }

        public async Task ActualizarAsync(Turno turno, CancellationToken cancellationToken = default)
        {
            _context.Turnos.Update(turno);
            await _context.SaveChangesAsync(cancellationToken);
        }
    }
}
