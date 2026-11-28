namespace SGICE.Entidades.DTOs;


/// DTO para solicitud de mantenimiento.

public class SolicitudMantenimientoDTO
{
    public int IdSolicitudMantenimiento { get; set; }
    public DateTime FechaSolicitud { get; set; }
    public int EstadoId { get; set; }
    public string Estado { get; set; } = string.Empty;
    public int UsuarioRegistroId { get; set; }
    public string? ObservacionGeneral { get; set; }
}
