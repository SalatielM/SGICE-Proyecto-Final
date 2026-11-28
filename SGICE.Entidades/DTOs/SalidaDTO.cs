namespace SGICE.Entidades.DTOs;


/// DTO para cabecera de salida o descargo de activos.

public class SalidaDTO
{
    public int IdSalida { get; set; }
    public int NumSalida { get; set; }
    public DateTime FechaSalida { get; set; }
    public string? RazonSalida { get; set; }
}
