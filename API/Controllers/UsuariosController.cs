using Microsoft.AspNetCore.Mvc;
using MediatR;
using EsperaGo.Application.Commands.Usuarios;
using EsperaGo.Application.Queries.Usuarios;
using EsperaGo.Application.DTOs.Usuarios;
namespace API.Controllers.Usuarios;
[ApiController]
[Route("api/[controller]")]
public class UsuariosController : ControllerBase
{
    private readonly IMediator _m;
    public UsuariosController(IMediator m) { _m = m; }
    [HttpGet("{id}")] public async Task<ActionResult<UsuarioDto>> Obtener(Guid id) { var r = await _m.Send(new ObtenerUsuarioQuery { UsuarioId = id }); if (r == null) return NotFound(); return Ok(r); }
    [HttpGet] public async Task<ActionResult<IEnumerable<UsuarioDto>>> ObtenerTodos(bool? activo = null) => Ok(await _m.Send(new ObtenerTodosLosUsuariosQuery { Activo = activo }));
    [HttpGet("buscar/nombre/{nombre}")] public async Task<ActionResult<IEnumerable<UsuarioDto>>> BuscarPorNombre(string nombre) => Ok(await _m.Send(new BuscarUsuariosPorNombreQuery { Nombre = nombre }));
    [HttpPost] public async Task<ActionResult<Guid>> Crear([FromBody] CrearUsuarioCommand cmd) { var id = await _m.Send(cmd); return CreatedAtAction(nameof(Obtener), new { id }, id); }
    [HttpPut("{id}")] public async Task<IActionResult> Actualizar(Guid id, [FromBody] ActualizarUsuarioCommand cmd) { if (cmd.UsuarioId != id) return BadRequest(); await _m.Send(cmd); return NoContent(); }
    [HttpPut("{id}/activar")] public async Task<IActionResult> Activar(Guid id) { await _m.Send(new ActivarUsuarioCommand { UsuarioId = id }); return NoContent(); }
    [HttpPut("{id}/desactivar")] public async Task<IActionResult> Desactivar(Guid id) { await _m.Send(new DesactivarUsuarioCommand { UsuarioId = id }); return NoContent(); }
}
