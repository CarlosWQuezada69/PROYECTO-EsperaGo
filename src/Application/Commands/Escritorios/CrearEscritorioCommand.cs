using MediatR;

namespace EsperaGo.Application.Commands.Escritorios
{
    public class CrearEscritorioCommand : IRequest<Guid>
    {
        public string Nombre { get; set; } = default!;
        public string Descripcion { get; set; } = default!;
        public string Ubicacion { get; set; } = default!;
        public string Nivel { get; set; } = default!;
        public string Categoria { get; set; } = default!;
        public Guid EmpleadoId { get; set; }
        public Guid SucursalId { get; set; }
        public Guid ServicioId { get; set; }
    }

    public class ActualizarEscritorioCommand : IRequest { public Guid EscritorioId { get; set; } public string? Nombre { get; set; } public string? Descripcion { get; set; } public string? Ubicacion { get; set; } public string? Nivel { get; set; } public string? Categoria { get; set; } }
    public class DesactivarEscritorioCommand : IRequest { public Guid EscritorioId { get; set; } }
    public class ActivarEscritorioCommand : IRequest { public Guid EscritorioId { get; set; } }
    public class PonerEnDescansoCommand : IRequest { public Guid EscritorioId { get; set; } }
    public class QuitarDescansoCommand : IRequest { public Guid EscritorioId { get; set; } }
    public class MarcarNoDisponibleCommand : IRequest { public Guid EscritorioId { get; set; } }
    public class MarcarDisponibleCommand : IRequest { public Guid EscritorioId { get; set; } }
}
