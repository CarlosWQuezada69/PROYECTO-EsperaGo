using EsperaGo.Modules.Escritorios.Domain.Aggregates;
using EsperaGo.Modules.Escritorios.Domain.ValueObjects;
using EsperaGo.Application.DTOs.Escritorios;

namespace EsperaGo.Application.DTOs
{
    public static class EscritorioMappings
    {
        public static EscritorioDto ToEscritorioDto(this Escritorio e) => new(e.Id, e.Informacion, e.Nivel, e.Categoria, e.EmpleadoId, e.Activo, e.Descanso, e.EstaDisponible, e.SucursalId, e.ServicioId);
        public static EscritorioResponse ToEscritorioResponse(this Escritorio e) => new(e.Id, e.Informacion.Nombre, e.Informacion.Descripcion, e.Informacion.Ubicacion, e.Nivel.Valor, e.Categoria.Valor, e.EmpleadoId, e.Activo, e.Descanso, e.EstaDisponible, e.SucursalId, e.ServicioId);
    }
}
