using Microsoft.AspNetCore.Mvc;
using MediatR;
using EsperaGo.Application.Commands.Clientes;
using EsperaGo.Application.Queries.Clientes;
using EsperaGo.Application.DTOs.Clientes;
namespace API.Controllers.Clientes;
[ApiController]
[Route("api/[controller]")]
public class ClientesController : ControllerBase
{
    private readonly IMediator _m;
    public ClientesController(IMediator m) { _m = m; }
    [HttpGet("{id}")] public async Task<ActionResult<ClienteDto>> Obtener(Guid id) { var r = await _m.Send(new ObtenerClienteQuery { ClienteId = id }); if (r == null) return NotFound(); return Ok(r); }
    [HttpGet] public async Task<ActionResult<IEnumerable<ClienteDto>>> ObtenerTodos(bool? activo = null) => Ok(await _m.Send(new ObtenerTodosLosClientesQuery { Activo = activo }));
    [HttpPost] public async Task<ActionResult<Guid>> Crear([FromBody] CrearClienteCommand cmd) { var id = await _m.Send(cmd); return CreatedAtAction(nameof(Obtener), new { id }, id); }
    [HttpPut("{id}/activar")] public async Task<IActionResult> Activar(Guid id) { await _m.Send(new ActivarClienteCommand { ClienteId = id }); return NoContent(); }
    [HttpPut("{id}/desactivar")] public async Task<IActionResult> Desactivar(Guid id) { await _m.Send(new DesactivarClienteCommand { ClienteId = id }); return NoContent(); }
}
