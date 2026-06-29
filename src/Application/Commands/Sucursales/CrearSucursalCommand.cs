using System;
using MediatR;
using EsperaGo.Application.DTOs.Sucursales;
using EsperaGo.Modules.Sucursales.Domain.Aggregates;
using EsperaGo.Modules.Sucursales.Domain.ValueObjects;

namespace EsperaGo.Application.Commands.Sucursales
{
    public class CrearSucursalCommand : IRequest<Guid>
    {
        public string Nombre { get; set; } = default!;
        public string Calle { get; set; } = default!;
        public int Numero { get; set; }
        public string Colonia { get; set; } = default!;
        public string Ciudad { get; set; } = default!;
        public string Telefono { get; set; } = default!;
        public bool Principal { get; set; }
    }

    public class ActualizarSucursalCommand : IRequest
    {
        public Guid SucursalId { get; set; }
        public string? Nombre { get; set; }
        public string? Calle { get; set; }
        public int? Numero { get; set; }
        public string? Colonia { get; set; }
        public string? Ciudad { get; set; }
        public string? Telefono { get; set; }
        public bool? Principal { get; set; }
    }

    public class DesactivarSucursalCommand : IRequest
    {
        public Guid SucursalId { get; set; }
    }

    public class ActivarSucursalCommand : IRequest
    {
        public Guid SucursalId { get; set; }
    }
}
