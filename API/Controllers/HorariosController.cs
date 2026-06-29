using Microsoft.AspNetCore.Mvc;
using MediatR;
using EsperaGo.Application.Commands.Horarios;
using EsperaGo.Application.Queries.Horarios;
using EsperaGo.Application.DTOs.Horarios;
namespace API.Controllers.Horarios;
[ApiController]
[Route("api/[controller]")]
public class HorariosController : ControllerBase
{
    private readonly IMediator _m;
    public HorariosController(IMediator m) { _m = m; }
    [HttpGet("{id}")] public async Task<ActionResult<HorarioDto>> Obtener(Guid id) { var r = await _m.Send(new ObtenerHorarioQuery { HorarioId = id }); if (r == null) return NotFound(); return Ok(r); }
    [HttpGet] public async Task<ActionResult<IEnumerable<HorarioDto>>> ObtenerTodos(bool? activo = null) => Ok(await _m.Send(new ObtenerTodosLosHorariosQuery { Activo = activo }));
    [HttpGet("por-dia/{diaSemana}")] public async Task<ActionResult<IEnumerable<HorarioDto>>> ObtenerPorDia(string diaSemana) => Ok(await _m.Send(new ObtenerHorariosPorDiaQuery { DiaSemana = diaSemana }));
    [HttpPost] public async Task<ActionResult<Guid>> Crear([FromBody] CrearHorarioCommand cmd) { var id = await _m.Send(cmd); return CreatedAtAction(nameof(Obtener), new { id }, id); }
    [HttpPut("{id}")] public async Task<IActionResult> Actualizar(Guid id, [FromBody] ActualizarHorarioCommand cmd) { if (cmd.HorarioId != id) return BadRequest(); await _m.Send(cmd); return NoContent(); }
    [HttpPut("{id}/activar")] public async Task<IActionResult> Activar(Guid id) { await _m.Send(new ActivarHorarioCommand { HorarioId = id }); return NoContent(); }
    [HttpPut("{id}/desactivar")] public async Task<IActionResult> Desactivar(Guid id) { await _m.Send(new DesactivarHorarioCommand { HorarioId = id }); return NoContent(); }
}
