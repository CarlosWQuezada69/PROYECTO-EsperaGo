using Microsoft.AspNetCore.Mvc;
using MediatR;
using EsperaGo.Application.Commands.Mensajes;
using EsperaGo.Application.Queries.Mensajes;
using EsperaGo.Application.DTOs.Mensajes;
namespace API.Controllers.Mensajes;
[ApiController]
[Route("api/[controller]")]
public class MensajesController : ControllerBase
{
    private readonly IMediator _m;
    public MensajesController(IMediator m) { _m = m; }
    [HttpGet("{id}")] public async Task<ActionResult<MensajeDto>> Obtener(Guid id) { var r = await _m.Send(new ObtenerMensajeQuery { MensajeId = id }); if (r == null) return NotFound(); return Ok(r); }
    [HttpGet] public async Task<ActionResult<IEnumerable<MensajeDto>>> ObtenerTodos(bool? leido = null) => Ok(await _m.Send(new ObtenerTodosLosMensajesQuery { Leido = leido }));
    [HttpGet("por-usuario/{usuarioId}")] public async Task<ActionResult<IEnumerable<MensajeDto>>> ObtenerPorUsuario(Guid usuarioId, bool? leido = null) => Ok(await _m.Send(new ObtenerMensajesPorUsuarioQuery { UsuarioId = usuarioId, Leido = leido }));
    [HttpPost] public async Task<ActionResult<Guid>> Crear([FromBody] CrearMensajeCommand cmd) { var id = await _m.Send(cmd); return CreatedAtAction(nameof(Obtener), new { id }, id); }
    [HttpPut("{id}/leido")] public async Task<IActionResult> MarcarLeido(Guid id) { await _m.Send(new MarcarMensajeLeidoCommand { MensajeId = id }); return NoContent(); }
}
