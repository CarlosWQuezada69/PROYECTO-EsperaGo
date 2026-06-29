using Microsoft.AspNetCore.Mvc;
using MediatR;
using EsperaGo.Application.Commands.Pantallas;
using EsperaGo.Application.Queries.Pantallas;
using EsperaGo.Application.DTOs.Pantallas;
namespace API.Controllers.Pantallas;
[ApiController]
[Route("api/[controller]")]
public class PantallasController : ControllerBase
{
    private readonly IMediator _m;
    public PantallasController(IMediator m) { _m = m; }
    [HttpGet("{id}")] public async Task<ActionResult<PantallaDto>> Obtener(Guid id) { var r = await _m.Send(new ObtenerPantallaQuery { PantallaId = id }); if (r == null) return NotFound(); return Ok(r); }
    [HttpGet] public async Task<ActionResult<IEnumerable<PantallaDto>>> ObtenerTodos(bool? activo = null) => Ok(await _m.Send(new ObtenerTodasLasPantallasQuery { Activo = activo }));
    [HttpGet("por-sucursal/{sucursalId}")] public async Task<ActionResult<IEnumerable<PantallaDto>>> ObtenerPorSucursal(Guid sucursalId) => Ok(await _m.Send(new ObtenerPantallasPorSucursalQuery { SucursalId = sucursalId }));
    [HttpPost] public async Task<ActionResult<Guid>> Crear([FromBody] CrearPantallaCommand cmd) { var id = await _m.Send(cmd); return CreatedAtAction(nameof(Obtener), new { id }, id); }
    [HttpPut("{id}")] public async Task<IActionResult> Actualizar(Guid id, [FromBody] ActualizarPantallaCommand cmd) { if (cmd.PantallaId != id) return BadRequest(); await _m.Send(cmd); return NoContent(); }
    [HttpPut("{id}/activar")] public async Task<IActionResult> Activar(Guid id) { await _m.Send(new ActivarPantallaCommand { PantallaId = id }); return NoContent(); }
    [HttpPut("{id}/desactivar")] public async Task<IActionResult> Desactivar(Guid id) { await _m.Send(new DesactivarPantallaCommand { PantallaId = id }); return NoContent(); }
}
