using EsperaGo.Modules.Pantallas.Domain.ValueObjects;
namespace EsperaGo.Application.DTOs.Pantallas;
public record PantallaDto(Guid Id, InformacionPantalla Informacion, Guid SucursalId, bool Activo);
public record PantallaResponse(Guid Id, string Nombre, string Ubicacion, Guid SucursalId, bool Activo);
