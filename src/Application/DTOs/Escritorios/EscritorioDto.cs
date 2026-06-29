using EsperaGo.Modules.Escritorios.Domain.ValueObjects;

namespace EsperaGo.Application.DTOs.Escritorios
{
    public record EscritorioDto(Guid Id, Informacion Informacion, Nivel Nivel, Categoria Categoria, Guid EmpleadoId, bool Activo, bool Descanso, bool EstaDisponible, Guid SucursalId, Guid ServicioId);
    public record CrearEscritorioRequest(string nombre, string descripcion, string ubicacion, string nivel, string categoria, Guid empleadoId, Guid sucursalId, Guid servicioId);
    public record EscritorioResponse(Guid Id, string Nombre, string Descripcion, string Ubicacion, string Nivel, string Categoria, Guid EmpleadoId, bool Activo, bool Descanso, bool EstaDisponible, Guid SucursalId, Guid ServicioId);
}
