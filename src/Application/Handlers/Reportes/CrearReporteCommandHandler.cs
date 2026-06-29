using MediatR;
using EsperaGo.Application.Commands.Reportes;
using EsperaGo.Modules.Reportes.Domain.Aggregates;
using EsperaGo.Modules.Reportes.Domain.Events;
using EsperaGo.Infrastructure.Repositories.Reportes;
namespace EsperaGo.Application.Handlers.Reportes;
public class CrearReporteCommandHandler : IRequestHandler<CrearReporteCommand, Guid>
{
    private readonly IMediator _m;
    private readonly IReporteRepository _repository;
    public CrearReporteCommandHandler(IMediator m, IReporteRepository repository) { _m = m; _repository = repository; }
    public async Task<Guid> Handle(CrearReporteCommand r, CancellationToken ct)
    {
        var reporte = new Reporte(r.Nombre, r.Tipo, r.Datos);
        await _repository.AgregarAsync(reporte, ct);
        await _m.Publish(new ReporteGeneradoEvent(reporte.Id, DateTime.UtcNow), ct);
        return reporte.Id;
    }
}
public class RegenerarReporteCommandHandler : IRequestHandler<RegenerarReporteCommand>
{
    private readonly IMediator _m;
    private readonly IReporteRepository _repository;
    public RegenerarReporteCommandHandler(IMediator m, IReporteRepository repository) { _m = m; _repository = repository; }
    public async Task Handle(RegenerarReporteCommand r, CancellationToken ct)
    {
        var reporte = await _repository.ObtenerPorIdAsync(r.ReporteId, ct) ?? throw new KeyNotFoundException("Reporte no encontrado");
        reporte.Generar(r.Datos);
        await _repository.ActualizarAsync(reporte, ct);
        await _m.Publish(r, ct);
    }
}
