using MediatR;
namespace EsperaGo.Application.Commands.Pantallas;
public class CrearPantallaCommand : IRequest<Guid>
{
    public string Nombre { get; set; } = default!;
    public string Ubicacion { get; set; } = default!;
    public Guid SucursalId { get; set; }
}
public class ActualizarPantallaCommand : IRequest { public Guid PantallaId { get; set; } public string? Nombre { get; set; } public string? Ubicacion { get; set; } }
public class DesactivarPantallaCommand : IRequest { public Guid PantallaId { get; set; } }
public class ActivarPantallaCommand : IRequest { public Guid PantallaId { get; set; } }
