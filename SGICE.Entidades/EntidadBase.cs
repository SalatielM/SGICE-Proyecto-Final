namespace SGICE.Entidades;


/// Clase base abstracta que encapsula las propiedades y comportamientos comunes de todas las entidades
/// del dominio de SGICE (identificador único, fecha de registro y estado).
/// Aplica los pilares de Programación Orientada a Objetos: Abstracción, Herencia y Encapsulamiento.

public abstract class EntidadBase
{
    private int _id;
    private DateTime _fechaRegistro = DateTime.Now;

    
    /// Identificador único (Clave Primaria) de la entidad.
    
    public virtual int Id
    {
        get => _id;
        set => _id = value;
    }

    
    /// Fecha y hora de creación o registro de la entidad en el sistema.
    
    public virtual DateTime FechaRegistro
    {
        get => _fechaRegistro;
        set => _fechaRegistro = value;
    }

    
    /// Identificador foráneo del estado de la entidad (si aplica).
    
    public virtual int? EstadoId { get; set; }

    
    /// Entidad de navegación asociada al estado del registro.
    
    public virtual Estado? Estado { get; set; }
}
