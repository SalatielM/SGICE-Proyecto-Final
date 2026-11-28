namespace SGICE.Entidades.DTOs;


/// DTO para información de estados del sistema.

public class EstadoDTO
{
    public int IdEstado { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public int TipoEstadoId { get; set; }
    public string TipoEstado { get; set; } = string.Empty;
}
