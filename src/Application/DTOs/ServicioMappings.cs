using EsperaGo.Modules.Servicios.Domain.Aggregates;
using EsperaGo.Modules.Servicios.Domain.ValueObjects;
using EsperaGo.Application.DTOs.Servicios;

namespace EsperaGo.Application.DTOs
{
    public static class ServicioMappings
    {
        public static ServicioDto ToServicioDto(this Servicio servicio) => new(servicio.Id, servicio.Informacion, servicio.Precio, servicio.Categoria, servicio.EmpleadoId, servicio.Activo);
        public static ServicioResponse ToServicioResponse(this Servicio servicio) => new(servicio.Id, servicio.Informacion.Nombre, servicio.Informacion.Descripcion, servicio.Precio.Valor, servicio.Categoria.Valor, servicio.EmpleadoId, servicio.Activo);
    }
}
