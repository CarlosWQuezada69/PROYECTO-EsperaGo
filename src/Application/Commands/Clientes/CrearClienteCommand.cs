using MediatR;
namespace EsperaGo.Application.Commands.Clientes;
public class CrearClienteCommand : IRequest<Guid>
{
    public string Nombre { get; set; } = default!;
    public string Email { get; set; } = default!;
    public string Telefono { get; set; } = default!;
}
public class DesactivarClienteCommand : IRequest { public Guid ClienteId { get; set; } }
public class ActivarClienteCommand : IRequest { public Guid ClienteId { get; set; } }
