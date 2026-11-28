using SGICE.Entidades;
using SGICE.Negocio.Excepciones;

namespace SGICE.Negocio.Seguridad;


/// Administra el estado global de la sesión del usuario autenticado en la aplicación.

public static class SesionActual
{
    private static Usuario? _usuario;

    
    /// Indica si se requiere reiniciar la aplicación tras un cambio de configuración o cierre de sesión.
    
    public static bool ReiniciarSesion { get; set; } = false;

    
    /// Usuario que actualmente tiene una sesión activa en el sistema.
    
    public static Usuario Usuario
    {
        get => _usuario ?? new Usuario { Id = 1, NombreUsuario = "AdminDEV", Nombre = "Administrador", RolId = 1 };
    }

    
    /// Indica si existe una sesión de usuario válida activa.
    
    public static bool ExisteSesion => _usuario != null;

    
    /// Inicia la sesión asociando el usuario autenticado.
    
    public static void IniciarSesion(Usuario usuario)
    {
        if (usuario == null) throw new ArgumentNullException(nameof(usuario));

        _usuario = usuario;
    }

    
    /// Cierra la sesión activa actual.
    
    public static void CerrarSesion()
    {
        _usuario = null;
    }
}
