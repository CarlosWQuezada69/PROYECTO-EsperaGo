using Microsoft.AspNetCore.Mvc;
using MediatR;
using EsperaGo.Application.Commands.Reportes;
using EsperaGo.Application.Queries.Reportes;
using EsperaGo.Application.DTOs.Reportes;
using EsperaGo.Modules.Reportes.Domain.Enums;
namespace API.Controllers.Reportes;
[ApiController]
[Route("api/[controller]")]
public class ReportesController : ControllerBase
{
    private readonly IMediator _m;
    public ReportesController(IMediator m) { _m = m; }
    [HttpGet("{id}")] public async Task<ActionResult<ReporteDto>> Obtener(Guid id) { var r = await _m.Send(new ObtenerReporteQuery { ReporteId = id }); if (r == null) return NotFound(); return Ok(r); }
    [HttpGet] public async Task<ActionResult<IEnumerable<ReporteDto>>> ObtenerTodos(TipoReporte? tipo = null) => Ok(await _m.Send(new ObtenerTodosLosReportesQuery { Tipo = tipo }));
    [HttpPost] public async Task<ActionResult<Guid>> Crear([FromBody] CrearReporteCommand cmd) { var id = await _m.Send(cmd); return CreatedAtAction(nameof(Obtener), new { id }, id); }
    [HttpPut("{id}/regenerar")] public async Task<IActionResult> Regenerar(Guid id, [FromBody] RegenerarReporteCommand cmd) { if (cmd.ReporteId != id) return BadRequest(); await _m.Send(cmd); return NoContent(); }
}
