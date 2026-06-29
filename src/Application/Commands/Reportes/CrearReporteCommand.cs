using MediatR;
using EsperaGo.Modules.Reportes.Domain.Enums;
namespace EsperaGo.Application.Commands.Reportes;
public class CrearReporteCommand : IRequest<Guid>
{
    public string Nombre { get; set; } = default!;
    public TipoReporte Tipo { get; set; }
    public string Datos { get; set; } = default!;
}
public class RegenerarReporteCommand : IRequest { public Guid ReporteId { get; set; } public string Datos { get; set; } = default!; }
