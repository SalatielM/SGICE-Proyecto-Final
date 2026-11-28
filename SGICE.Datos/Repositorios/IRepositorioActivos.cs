using SGICE.Entidades;

namespace SGICE.Datos.Repositorios;



public interface IRepositorioActivos : IRepositorioGenerico<ActivoFisico>
{
    
    
    bool AsignarActivoConTransaccion(int activoFisicoId, int nuevaUbicacionId, int nuevoEncargadoId, int usuarioRegistroId, string observaciones);

    
    /// Versión asíncrona de asignación de activo con transacción explícita.
    
    Task<bool> AsignarActivoConTransaccionAsync(int activoFisicoId, int nuevaUbicacionId, int nuevoEncargadoId, int usuarioRegistroId, string observaciones);

    
    /// Registra el traslado formal de múltiples activos físicos hacia una nueva ubicación mediante una transacción explícita.
    
    bool TrasladarActivosConTransaccion(Traslado traslado, IEnumerable<DetalleTraslado> detalles);

    
    /// Versión asíncrona de traslado de activos con transacción explícita.
    
    Task<bool> TrasladarActivosConTransaccionAsync(Traslado traslado, IEnumerable<DetalleTraslado> detalles);

    
    /// Registra la salida / descargo definitivo de activos físicos mediante una transacción explícita.
    
    bool DescargarActivosConTransaccion(Salida salida, IEnumerable<DetalleSalida> detalles);

    
    /// Versión asíncrona de descargo de activos con transacción explícita.
    
    Task<bool> DescargarActivosConTransaccionAsync(Salida salida, IEnumerable<DetalleSalida> detalles);
}
