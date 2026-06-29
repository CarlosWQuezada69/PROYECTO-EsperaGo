using EsperaGo.Modules.Servicios.Domain.ValueObjects;

namespace EsperaGo.Application.DTOs.Servicios
{
    public record ServicioDto(Guid Id, Informacion Informacion, Precio Precio, Categoria Categoria, Guid EmpleadoId, bool Activo);
    public record CrearServicioRequest(string nombre, string descripcion, decimal precio, string categoria, Guid empleadoId);
    public record ActualizarServicioRequest(string? nombre = null, string? descripcion = null, decimal? precio = null, string? categoria = null);
    public record ServicioResponse(Guid Id, string Nombre, string Descripcion, decimal Precio, string Categoria, Guid EmpleadoId, bool Activo);
}
