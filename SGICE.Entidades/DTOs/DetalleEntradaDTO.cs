namespace SGICE.Entidades.DTOs;


/// DTO para el detalle cuantitativo de activos en una entrada.

public class DetalleEntradaDTO
{
    public int ActivoId { get; set; }
    public string NombreActivo { get; set; } = string.Empty;
    public int Cantidad { get; set; }
}
