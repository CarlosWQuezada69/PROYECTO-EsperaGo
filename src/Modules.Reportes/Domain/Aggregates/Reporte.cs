using EsperaGo.BuildingBlocks.Domain;
using EsperaGo.Modules.Reportes.Domain.Enums;
using EsperaGo.Modules.Reportes.Domain.Events;
namespace EsperaGo.Modules.Reportes.Domain.Aggregates;
public class Reporte : AggregateRoot<Guid>
{
    public string Nombre { get; private set; } = default!;
    public TipoReporte Tipo { get; private set; }
    public DateTime FechaGeneracion { get; private set; }
    public string Datos { get; private set; } = default!;
    public bool Activo { get; private set; }
    protected Reporte() {}
    public Reporte(string nombre, TipoReporte tipo, string datos)
    {
        if (string.IsNullOrWhiteSpace(nombre)) throw new ArgumentNullException(nameof(nombre));
        Id = Guid.NewGuid();
        Nombre = nombre.Trim();
        Tipo = tipo;
        Datos = datos ?? "";
        FechaGeneracion = DateTime.UtcNow;
        Activo = true;
        AddDomainEvent(new ReporteGeneradoEvent(Id, DateTime.UtcNow));
    }
    public void Generar(string nuevosDatos)
    {
        Datos = nuevosDatos ?? "";
        FechaGeneracion = DateTime.UtcNow;
        AddDomainEvent(new ReporteGeneradoEvent(Id, DateTime.UtcNow));
    }
}
