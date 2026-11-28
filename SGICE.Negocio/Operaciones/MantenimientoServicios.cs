using Microsoft.EntityFrameworkCore;
using SGICE.Datos;
using SGICE.Datos.Repositorios;
using SGICE.Entidades;
using SGICE.Entidades.DTOs;
using SGICE.Entidades.Enums;
using SGICE.Negocio.Excepciones;
using SGICE.Negocio.Seguridad;
using SGICE.Negocio.Validaciones;

namespace SGICE.Negocio.Operaciones;


/// Gestiona la atención técnica, cierre o rechazo de solicitudes y ejecución de intervenciones de mantenimiento en los bienes del centro.

public class MantenimientoServicios
{
    
    /// Inicializa una nueva instancia de la clase <see cref="MantenimientoServicios"/>.
    
    public MantenimientoServicios()
    {
    }

    
    /// Obtiene un mantenimiento por su identificador primario.
    
    public Mantenimiento ObtenerPorId(int idMantenimiento)
    {
        Validador.ValidarIdPositivo(idMantenimiento, nameof(idMantenimiento));

        using var ctx = new AppDbContext();
        var repo = new RepositorioGenerico<Mantenimiento>(ctx);
        var mantenimiento = repo.ObtenerPorId(idMantenimiento);

        if (mantenimiento == null)
        {
            throw new EntidadNoEncontradaNegocioExcepcion(nameof(Mantenimiento), idMantenimiento);
        }

        return mantenimiento;
    }

    
    /// Lista las solicitudes de mantenimiento que están pendientes de atención técnica.
    
    public List<SolicitudMantenimientoDTO> ListarSolicitudesPendientes()
    {
        using var ctx = new AppDbContext();
        return ctx.SolicitudMantenimiento
            .Include(s => s.Estado)
            .Where(s => s.EstadoId == (int)EstadoSolicitudMantenimiento.Pendiente)
            .Select(s => new SolicitudMantenimientoDTO
            {
                IdSolicitudMantenimiento = s.Id,
                FechaSolicitud = s.FechaSolicitud,
                EstadoId = s.EstadoId.GetValueOrDefault(),
                Estado = s.Estado != null ? s.Estado.Nombre : string.Empty
            })
            .OrderBy(s => s.IdSolicitudMantenimiento)
            .ToList();
    }

    
    /// Obtiene los ítems de detalle de una solicitud de mantenimiento listos para ser procesados como intervención.
    
    public List<DetalleMantenimientoDTO> ObtenerDetalleSolicitud(int idSolicitud)
    {
        Validador.ValidarIdPositivo(idSolicitud, nameof(idSolicitud));

        using var ctx = new AppDbContext();
        return ctx.DetalleSolicitudMantenimiento
            .Include(d => d.ActivoFisico)
                .ThenInclude(a => a!.Activo)
                    .ThenInclude(a => a!.SubCategoria)
                        .ThenInclude(s => s!.Categoria)
            .Include(d => d.ActivoFisico)
                .ThenInclude(a => a!.Activo)
                    .ThenInclude(a => a!.Marca)
            .Where(d => d.SolicitudMantenimientoId == idSolicitud)
            .Select(d => new DetalleMantenimientoDTO
            {
                ActivoFisicoId = d.ActivoFisicoId,
                ActivoId = d.ActivoFisico != null ? d.ActivoFisico.ActivoId : 0,
                Activo = d.ActivoFisico != null && d.ActivoFisico.Activo != null ? d.ActivoFisico.Activo.Nombre : string.Empty,
                CodEtiquetaQR = d.ActivoFisico != null ? d.ActivoFisico.CodEtiquetaQR : string.Empty,
                NumSerie = d.ActivoFisico != null && d.ActivoFisico.NumSerie != null ? d.ActivoFisico.NumSerie : string.Empty,
                MarcaId = d.ActivoFisico != null && d.ActivoFisico.Activo != null ? d.ActivoFisico.Activo.MarcaId : 0,
                Marca = d.ActivoFisico != null && d.ActivoFisico.Activo != null && d.ActivoFisico.Activo.Marca != null ? d.ActivoFisico.Activo.Marca.Nombre : string.Empty,
                CategoriaId = d.ActivoFisico != null && d.ActivoFisico.Activo != null && d.ActivoFisico.Activo.SubCategoria != null ? d.ActivoFisico.Activo.SubCategoria.CategoriaId : 0,
                Categoria = d.ActivoFisico != null && d.ActivoFisico.Activo != null && d.ActivoFisico.Activo.SubCategoria != null && d.ActivoFisico.Activo.SubCategoria.Categoria != null ? d.ActivoFisico.Activo.SubCategoria.Categoria.Nombre : string.Empty,
                SubCategoriaId = d.ActivoFisico != null && d.ActivoFisico.Activo != null ? d.ActivoFisico.Activo.SubCategoriaId : 0,
                SubCategoria = d.ActivoFisico != null && d.ActivoFisico.Activo != null && d.ActivoFisico.Activo.SubCategoria != null ? d.ActivoFisico.Activo.SubCategoria.Nombre : string.Empty,
                ProblemaReportado = d.DescripcionProblema ?? string.Empty,
                EstadoDetalleId = (int)EstadoDetalleMantenimiento.EnProceso,
                EstadoDetalle = "En Proceso",
                Solucion = string.Empty
            }).ToList();
    }

    
    /// Actualiza el estado del activo intervenido según el resultado reportado (Reparado -> Disponible; NoReparado -> Dañado).
    
    private void ActualizarEstadoActivo(RepositorioGenerico<ActivoFisico> repoActivoFisico, DetalleMantenimientoDTO item)
    {
        var activo = repoActivoFisico.ObtenerPorId(item.ActivoFisicoId);
        if (activo == null)
        {
            throw new EntidadNoEncontradaNegocioExcepcion(nameof(ActivoFisico), item.ActivoFisicoId);
        }

        switch (item.EstadoDetalleId)
        {
            case (int)EstadoDetalleMantenimiento.Reparado:
                activo.EstadoId = (int)EstadoActivoFisico.Disponible;
                break;
            case (int)EstadoDetalleMantenimiento.NoReparado:
                activo.EstadoId = (int)EstadoActivoFisico.Dañado;
                break;
        }

        repoActivoFisico.Actualizar(activo);
    }

    
    /// Rechaza formalmente una solicitud de mantenimiento pendiente, marcando sus activos como 'Dañado' y auditando la acción.
    
    public void RechazarSolicitud(int idSolicitud)
    {
        Validador.ValidarIdPositivo(idSolicitud, nameof(idSolicitud));

        using var ctx = new AppDbContext();
        using var transaccion = ctx.Database.BeginTransaction();
        try
        {
            var repoSolicitud = new RepositorioGenerico<SolicitudMantenimiento>(ctx);
            var repoActivoFisico = new RepositorioGenerico<ActivoFisico>(ctx);

            var solicitud = repoSolicitud.ObtenerPorId(idSolicitud);
            if (solicitud == null)
            {
                throw new EntidadNoEncontradaNegocioExcepcion(nameof(SolicitudMantenimiento), idSolicitud);
            }

            if (solicitud.EstadoId != (int)EstadoSolicitudMantenimiento.Pendiente)
            {
                throw new ReglaNegocioExcepcion("La solicitud ya fue procesada previamente.");
            }

            solicitud.EstadoId = (int)EstadoSolicitudMantenimiento.Rechazada;
            repoSolicitud.Actualizar(solicitud);

            var activos = ctx.DetalleSolicitudMantenimiento
                .Where(d => d.SolicitudMantenimientoId == idSolicitud)
                .Select(d => d.ActivoFisicoId)
                .ToList();

            foreach (var id in activos)
            {
                var activo = repoActivoFisico.ObtenerPorId(id);
                if (activo != null)
                {
                    activo.EstadoId = (int)EstadoActivoFisico.Dañado;
                    repoActivoFisico.Actualizar(activo);
                }
            }

            string valoresNuevos = $"SolicitudId: {solicitud.Id}, Estado: {solicitud.EstadoId} (Rechazada)";

            var auditoriaServicios = new AuditoriaServicios();
            auditoriaServicios.Registrar(ctx, "Mantenimiento", solicitud.Id, TipoAccionAuditoria.Actualizar, string.Empty, valoresNuevos);

            transaccion.Commit();
        }
        catch (NegocioExcepcion)
        {
            transaccion.Rollback();
            throw;
        }
        catch (Exception ex)
        {
            transaccion.Rollback();
            throw new ReglaNegocioExcepcion(ExcepcionHelper.FormatearError("Error al rechazar la solicitud de mantenimiento.", ex), ex);
        }
    }

    
    /// Valida los datos esenciales del mantenimiento y su detalle técnico.
    
    private void Validar(Mantenimiento mantenimiento, List<DetalleMantenimientoDTO> detalle)
    {
        if (mantenimiento == null)
            throw new ArgumentNullException(nameof(mantenimiento));

        Validador.ValidarIdPositivo(mantenimiento.SolicitudMantenimientoId, nameof(mantenimiento.SolicitudMantenimientoId));
        Validador.ValidarIdPositivo(mantenimiento.PersonalTecnicoId, nameof(mantenimiento.PersonalTecnicoId));

        if (detalle == null || detalle.Count == 0)
        {
            throw new ReglaNegocioExcepcion("No existen activos para registrar en el mantenimiento.");
        }

        var estadoServicios = new SGICE.Negocio.Utilidades.EstadoServicios();
        foreach (var item in detalle)
        {
            Validador.ValidarIdPositivo(item.EstadoDetalleId, nameof(item.EstadoDetalleId));
            estadoServicios.ValidarEstado(item.EstadoDetalleId, TipoEstadoEnum.DetalleMantenimiento);
            Validador.ValidarRequerido(item.Solucion, "Solución aplicada");
            Validador.ValidarLongitudMaxima(item.Solucion, 300, "Solución aplicada");
        }
    }

    
    /// Actualiza el estado de la solicitud de mantenimiento a 'Atendida'.
    
    private void ActualizarEstadoSolicitud(RepositorioGenerico<SolicitudMantenimiento> repoSolicitud, int idSolicitud)
    {
        var solicitud = repoSolicitud.ObtenerPorId(idSolicitud);
        if (solicitud == null)
        {
            throw new EntidadNoEncontradaNegocioExcepcion(nameof(SolicitudMantenimiento), idSolicitud);
        }

        if (solicitud.EstadoId != (int)EstadoSolicitudMantenimiento.Pendiente)
        {
            throw new ReglaNegocioExcepcion("La solicitud de mantenimiento ya fue procesada previamente.");
        }

        solicitud.EstadoId = (int)EstadoSolicitudMantenimiento.Atendida;
        repoSolicitud.Actualizar(solicitud);
    }

    
    /// Registra el proceso de mantenimiento finalizado, actualizando el estado de cada activo intervenido y la solicitud asociada.
    
    public void RegistrarMantenimiento(Mantenimiento mantenimiento, List<DetalleMantenimientoDTO> detalle)
    {
        Validar(mantenimiento, detalle);

        mantenimiento.UsuarioRegistroId = SesionActual.Usuario?.Id ?? 1;
        mantenimiento.EstadoId = (int)EstadoMantenimiento.Finalizado;
        mantenimiento.FechaInicioAtencion = DateTime.Now;
        mantenimiento.FechaCierre = DateTime.Now;
        mantenimiento.FechaRegistro = mantenimiento.FechaInicioAtencion;

        using var ctx = new AppDbContext();
        using var transaccion = ctx.Database.BeginTransaction();
        try
        {
            var repo = new RepositorioGenerico<Mantenimiento>(ctx);
            var detalleRepo = new RepositorioGenerico<DetalleMantenimiento>(ctx);
            var repoActivoFisico = new RepositorioGenerico<ActivoFisico>(ctx);
            var repoSolicitud = new RepositorioGenerico<SolicitudMantenimiento>(ctx);

            ActualizarEstadoSolicitud(repoSolicitud, mantenimiento.SolicitudMantenimientoId);

            repo.Agregar(mantenimiento);

            foreach (var activo in detalle)
            {
                var nuevoDetalle = new DetalleMantenimiento
                {
                    MantenimientoId = mantenimiento.Id,
                    ActivoFisicoId = activo.ActivoFisicoId,
                    EstadoId = activo.EstadoDetalleId,
                    Solucion = activo.Solucion
                };

                detalleRepo.Agregar(nuevoDetalle);
                ActualizarEstadoActivo(repoActivoFisico, activo);
            }

            string valoresNuevos = $"MantenimientoId: {mantenimiento.Id}, SolicitudId: {mantenimiento.SolicitudMantenimientoId}, Técnico: {mantenimiento.PersonalTecnicoId}";

            var auditoriaServicios = new AuditoriaServicios();
            auditoriaServicios.Registrar(ctx, "Mantenimiento", mantenimiento.Id, TipoAccionAuditoria.Crear, string.Empty, valoresNuevos);

            transaccion.Commit();
        }
        catch (NegocioExcepcion)
        {
            transaccion.Rollback();
            throw;
        }
        catch (Exception ex)
        {
            transaccion.Rollback();
            throw new ReglaNegocioExcepcion(ExcepcionHelper.FormatearError("Error al registrar la ejecución del mantenimiento.", ex), ex);
        }
    }
}
