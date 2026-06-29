namespace EsperaGo.Modules.Turnos.Domain.Enums
{
    /// <summary>
    /// Enumerates the kinds of domain events that a Turno can raise.
    /// </summary>
    public enum TipoEventTurno
    {
        Creado,
        Llamado,
        Iniciado,
        Finalizado,
        Cancelado,
        Ausente
    }
}
