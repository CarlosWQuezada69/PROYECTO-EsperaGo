using MediatR;

namespace EsperaGo.Application.Commands.Servicios
{
    public class CrearServicioCommand : IRequest<Guid>
    {
        public string Nombre { get; set; } = default!;
        public string Descripcion { get; set; } = default!;
        public decimal Precio { get; set; }
        public string Categoria { get; set; } = default!;
        public Guid EmpleadoId { get; set; }
    }

    public class ActualizarServicioCommand : IRequest
    {
        public Guid ServicioId { get; set; }
        public string? Nombre { get; set; }
        public string? Descripcion { get; set; }
        public decimal? Precio { get; set; }
        public string? Categoria { get; set; }
    }

    public class DesactivarServicioCommand : IRequest { public Guid ServicioId { get; set; } }
    public class ActivarServicioCommand : IRequest { public Guid ServicioId { get; set; } }
}
