using EsperaGo.Modules.Pantallas.Domain.Aggregates;
using EsperaGo.Modules.Pantallas.Domain.ValueObjects;
using EsperaGo.Application.DTOs.Pantallas;
namespace EsperaGo.Application.DTOs;
public static class PantallaMappings
{
    public static PantallaDto ToPantallaDto(this Pantalla p) => new(p.Id, p.Informacion, p.SucursalId, p.Activo);
    public static PantallaResponse ToPantallaResponse(this Pantalla p) => new(p.Id, p.Informacion.Nombre, p.Informacion.Ubicacion, p.SucursalId, p.Activo);
}
