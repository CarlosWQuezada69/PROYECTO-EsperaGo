using System;
using MediatR;
using EsperaGo.Application.DTOs.Empleados;
using EsperaGo.Modules.Empleados.Domain.Aggregates;
using EsperaGo.Modules.Empleados.Domain.ValueObjects;

namespace EsperaGo.Application.Commands.Empleados
{
    public class CrearEmpleadoCommand : IRequest<Guid>
    {
        public string NombreCompleto { get; set; } = default!;
        public string Email { get; set; } = default!;
        public string Telefono { get; set; } = default!;
        public string Especialidad { get; set; } = default!;
        public string Area { get; set; } = default!;
        public Guid SucursalId { get; set; }
    }

    public class ActualizarEmpleadoCommand : IRequest
    {
        public Guid EmpleadoId { get; set; }
        public string? NombreCompleto { get; set; }
        public string? Email { get; set; }
        public string? Telefono { get; set; }
        public string? Especialidad { get; set; }
        public string? Area { get; set; }
    }

    public class DesactivarEmpleadoCommand : IRequest
    {
        public Guid EmpleadoId { get; set; }
    }

    public class ActivarEmpleadoCommand : IRequest
    {
        public Guid EmpleadoId { get; set; }
    }
}
