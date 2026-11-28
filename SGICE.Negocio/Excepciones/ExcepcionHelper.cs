using System.Text;

namespace SGICE.Negocio.Excepciones;


/// Utilidad para construir mensajes detallados recorriendo la cadena completa de InnerException.

public static class ExcepcionHelper
{
    
    /// Obtiene el mensaje completo de una excepción incluyendo todas sus excepciones internas.
    
    public static string ObtenerMensajeDetallado(Exception ex)
    {
        if (ex == null) return string.Empty;

        var mensajes = new List<string>();
        Exception? actual = ex;
        while (actual != null)
        {
            string msg = actual.Message?.Trim() ?? string.Empty;
            if (!string.IsNullOrEmpty(msg) && !mensajes.Contains(msg))
            {
                mensajes.Add(msg);
            }
            actual = actual.InnerException;
        }

        return string.Join(" -> ", mensajes);
    }

    
    /// Combina un mensaje contextual con el detalle real de la excepción y sus InnerException.
    
    public static string FormatearError(string contexto, Exception ex)
    {
        string detalle = ObtenerMensajeDetallado(ex);
        return string.IsNullOrWhiteSpace(detalle)
            ? contexto
            : $"{contexto} Detalle: {detalle}";
    }
}
