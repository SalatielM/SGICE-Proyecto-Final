using SGICE.Entidades;
using SGICE.Entidades.DTOs;
using SGICE.Entidades.Enums;
using SGICE.Negocio.Excepciones;
using SGICE.Negocio.Operaciones;
using SGICE.Negocio.Seguridad;

namespace SGICE.Presentacion;

public partial class FrmMantenimientos : Form
{
    private readonly MantenimientoServicios _mantenimientoServicios = new();
    private readonly PersonalServicios _personalServicios = new();

    private List<DetalleMantenimientoDTO> _detalles = new();
    private bool _cargandoSolicitudes;

    private sealed class ComboItem
    {
        public int Id { get; init; }
        public string Descripcion { get; init; } = string.Empty;
    }

    public FrmMantenimientos()
    {
        InitializeComponent();
        Activated += (_, _) => CargarCombosIniciales();
        VisibleChanged += (_, _) => { if (Visible) CargarCombosIniciales(); };
    }

    private void FrmMantenimientos_Load(object? sender, EventArgs e)
    {
        CargarCombosIniciales();
    }

    private void CargarCombosIniciales()
    {
        try
        {
            object? tecnicoSel = cmbTecnico.SelectedValue;

            if (cmbEstadoDetalle.DataSource == null)
            {
                cmbEstadoDetalle.DataSource = new[]
                {
                    EstadoDetalleMantenimiento.Reparado,
                    EstadoDetalleMantenimiento.NoReparado,
                    EstadoDetalleMantenimiento.EnProceso
                };
            }

            var personal = _personalServicios.Listar()
                .Where(p => p.EstadoId == (int)EstadoGenerico.Activo)
                .ToList();

            if (personal.Count == 0)
            {
                personal = _personalServicios.Listar().ToList();
            }

            var itemsTecnicos = personal
                .Select(p => new ComboItem
                {
                    Id = p.IdPersonal,
                    Descripcion = $"{p.CodPersonal} - {p.Nombre} {p.Apellido} ({p.Puesto})"
                })
                .ToList();

            cmbTecnico.DataSource = itemsTecnicos;
            cmbTecnico.DisplayMember = nameof(ComboItem.Descripcion);
            cmbTecnico.ValueMember = nameof(ComboItem.Id);
            if (tecnicoSel is int tId && itemsTecnicos.Any(x => x.Id == tId))
            {
                cmbTecnico.SelectedValue = tId;
            }

            CargarSolicitudesPendientes();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error al cargar datos para órdenes de mantenimiento: {ExcepcionHelper.ObtenerMensajeDetallado(ex)}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void CargarSolicitudesPendientes()
    {
        _cargandoSolicitudes = true;

        var solicitudes = _mantenimientoServicios.ListarSolicitudesPendientes();
        var items = solicitudes
            .Select(s => new ComboItem
            {
                Id = s.IdSolicitudMantenimiento,
                Descripcion = $"Solicitud #{s.IdSolicitudMantenimiento:D6} - {s.FechaSolicitud:dd/MM/yyyy} ({s.Estado})"
            })
            .ToList();

        cmbSolicitudes.DataSource = null;
        cmbSolicitudes.DataSource = items;
        cmbSolicitudes.DisplayMember = nameof(ComboItem.Descripcion);
        cmbSolicitudes.ValueMember = nameof(ComboItem.Id);

        _cargandoSolicitudes = false;
        CargarDetalleSolicitudSeleccionada();
    }

    private void CmbSolicitudes_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (_cargandoSolicitudes) return;
        CargarDetalleSolicitudSeleccionada();
    }

    private void CargarDetalleSolicitudSeleccionada()
    {
        txtActivoSeleccionado.Clear();
        txtSolucion.Clear();
        errorProvider.Clear();

        if (cmbSolicitudes.SelectedValue is not int idSolicitud || idSolicitud <= 0)
        {
            _detalles = new List<DetalleMantenimientoDTO>();
            RefrescarGridDetalle();
            return;
        }

        try
        {
            _detalles = _mantenimientoServicios.ObtenerDetalleSolicitud(idSolicitud);
            RefrescarGridDetalle();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error al cargar detalle de la solicitud #{idSolicitud}: {ExcepcionHelper.ObtenerMensajeDetallado(ex)}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void DgvDetalle_SelectionChanged(object? sender, EventArgs e)
    {
        if (dgvDetalle.CurrentRow?.DataBoundItem is DetalleMantenimientoDTO item)
        {
            txtActivoSeleccionado.Text = $"{item.CodEtiquetaQR} - {item.Activo}";
            txtSolucion.Text = item.Solucion ?? string.Empty;

            if (Enum.IsDefined(typeof(EstadoDetalleMantenimiento), item.EstadoDetalleId))
            {
                var estado = (EstadoDetalleMantenimiento)item.EstadoDetalleId;
                cmbEstadoDetalle.SelectedItem = estado == EstadoDetalleMantenimiento.EnProceso
                    ? EstadoDetalleMantenimiento.Reparado
                    : estado;
            }
        }
    }

    private void BtnAplicarItem_Click(object? sender, EventArgs e)
    {
        errorProvider.Clear();

        var fila = dgvDetalle.CurrentRow ?? (dgvDetalle.Rows.Count > 0 ? dgvDetalle.Rows[0] : null);
        if (fila == null)
        {
            MessageBox.Show("Seleccione un activo en la tabla para registrar su diagnóstico y solución.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        if (cmbEstadoDetalle.SelectedItem is not EstadoDetalleMantenimiento estadoResultado)
        {
            errorProvider.SetError(cmbEstadoDetalle, "Seleccione el resultado técnico del activo.");
            return;
        }

        if (string.IsNullOrWhiteSpace(txtSolucion.Text))
        {
            errorProvider.SetError(txtSolucion, "Ingrese la solución o trabajo técnico aplicado.");
            return;
        }

        string textoResultado = estadoResultado == EstadoDetalleMantenimiento.NoReparado
            ? "No Reparado"
            : estadoResultado == EstadoDetalleMantenimiento.Reparado
                ? "Reparado"
                : estadoResultado.ToString();

        if (fila.DataBoundItem is DetalleMantenimientoDTO seleccionado)
        {
            seleccionado.EstadoDetalleId = (int)estadoResultado;
            seleccionado.EstadoDetalle = textoResultado;
            seleccionado.Solucion = txtSolucion.Text.Trim();
        }

        foreach (DataGridViewCell celda in fila.Cells)
        {
            string col = celda.OwningColumn?.Name ?? "";
            string header = celda.OwningColumn?.HeaderText ?? "";
            if (col.Contains("Estado", StringComparison.OrdinalIgnoreCase) || header.Contains("Resultado", StringComparison.OrdinalIgnoreCase))
                celda.Value = textoResultado;
            if (col.Contains("Solucion", StringComparison.OrdinalIgnoreCase) || header.Contains("Solución", StringComparison.OrdinalIgnoreCase))
                celda.Value = txtSolucion.Text.Trim();
        }

        dgvDetalle.Refresh();
        dgvDetalle.Refresh();
        RefrescarGridDetalle();
    
    }

   

    private void RefrescarGridDetalle()
    {
        dgvDetalle.DataSource = null;
        dgvDetalle.DataSource = _detalles.ToList();

        if (dgvDetalle.Columns["CodEtiquetaQR"] != null)
            dgvDetalle.Columns["CodEtiquetaQR"].HeaderText = "Etiqueta QR";
        if (dgvDetalle.Columns["Activo"] != null)
            dgvDetalle.Columns["Activo"].HeaderText = "Activo";
        if (dgvDetalle.Columns["NumSerie"] != null)
            dgvDetalle.Columns["NumSerie"].HeaderText = "No. Serie";
        if (dgvDetalle.Columns["ProblemaReportado"] != null)
            dgvDetalle.Columns["ProblemaReportado"].HeaderText = "Problema Reportado";
        if (dgvDetalle.Columns["EstadoDetalle"] != null)
            dgvDetalle.Columns["EstadoDetalle"].HeaderText = "Resultado";
        if (dgvDetalle.Columns["Solucion"] != null)
            dgvDetalle.Columns["Solucion"].HeaderText = "Solución Aplicada";

        foreach (var col in new[]
        {
            "ActivoFisicoId", "ActivoId", "MarcaId", "Marca",
            "CategoriaId", "Categoria", "SubCategoriaId", "SubCategoria", "EstadoDetalleId"
        })
        {
            if (dgvDetalle.Columns[col] != null)
                dgvDetalle.Columns[col].Visible = false;
        }

        lblTotalItems.Text = $"Activos en la orden de mantenimiento: {_detalles.Count}";
    }

    private void BtnRechazar_Click(object? sender, EventArgs e)
    {
        errorProvider.Clear();

        if (cmbSolicitudes.SelectedValue is not int idSolicitud || idSolicitud <= 0)
        {
            MessageBox.Show("No hay ninguna solicitud pendiente seleccionada para rechazar.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var confirmacion = MessageBox.Show(
            $"¿Está seguro de rechazar la Solicitud #{idSolicitud:D6}?\n\nLa solicitud pasará a estado 'Rechazada' y sus activos quedarán en estado 'Dañado'.",
            "Confirmar Rechazo",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning);

        if (confirmacion != DialogResult.Yes) return;

        try
        {
            Cursor = Cursors.WaitCursor;
            btnRechazar.Enabled = false;

            _mantenimientoServicios.RechazarSolicitud(idSolicitud);

            MessageBox.Show(
                $"Solicitud #{idSolicitud:D6} rechazada correctamente.",
                "Solicitud Rechazada",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            CargarSolicitudesPendientes();
        }
        catch (NegocioExcepcion ex)
        {
            MessageBox.Show(ExcepcionHelper.ObtenerMensajeDetallado(ex), "Validación de Regla de Negocio", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error al rechazar la solicitud: {ExcepcionHelper.ObtenerMensajeDetallado(ex)}", "Error Crítico", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            Cursor = Cursors.Default;
            btnRechazar.Enabled = true;
        }
    }

    private void BtnProcesar_Click(object? sender, EventArgs e)
    {
        errorProvider.Clear();

        if (cmbSolicitudes.SelectedValue is not int idSolicitud || idSolicitud <= 0)
        {
            errorProvider.SetError(cmbSolicitudes, "Seleccione una solicitud de mantenimiento pendiente.");
            return;
        }

        if (cmbTecnico.SelectedValue is not int tecnicoId || tecnicoId <= 0)
        {
            errorProvider.SetError(cmbTecnico, "Seleccione el personal técnico que ejecutó el mantenimiento.");
            return;
        }

        if (_detalles.Count == 0)
        {
            MessageBox.Show("No hay activos en la solicitud seleccionada para procesar.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var pendiente = _detalles.FirstOrDefault(d => string.IsNullOrWhiteSpace(d.Solucion));
        if (pendiente != null)
        {
            MessageBox.Show(
                $"Debe registrar la solución aplicada para el activo '{pendiente.CodEtiquetaQR} - {pendiente.Activo}' antes de finalizar el mantenimiento.",
                "Validación",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            return;
        }

        var confirmacion = MessageBox.Show(
            $"¿Está seguro de finalizar la orden de mantenimiento para la Solicitud #{idSolicitud:D6}?\n\nSe actualizará el estado de la solicitud a 'Atendida' y el estado de cada activo intervenido.",
            "Confirmar Mantenimiento",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        if (confirmacion != DialogResult.Yes) return;

        try
        {
            Cursor = Cursors.WaitCursor;
            btnProcesar.Enabled = false;

            var mantenimiento = new Mantenimiento
            {
                SolicitudMantenimientoId = idSolicitud,
                PersonalTecnicoId = tecnicoId
            };

            _mantenimientoServicios.RegistrarMantenimiento(mantenimiento, _detalles);

            MessageBox.Show(
                $"Orden de mantenimiento finalizada exitosamente para la Solicitud #{idSolicitud:D6}.",
                "Mantenimiento Finalizado",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            CargarSolicitudesPendientes();
        }
        catch (NegocioExcepcion ex)
        {
            MessageBox.Show(ExcepcionHelper.ObtenerMensajeDetallado(ex), "Validación de Regla de Negocio", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error al registrar la orden de mantenimiento: {ExcepcionHelper.ObtenerMensajeDetallado(ex)}", "Error Crítico", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            Cursor = Cursors.Default;
            btnProcesar.Enabled = true;
        }
    }

    private void BtnLimpiar_Click(object? sender, EventArgs e)
    {
        txtSolucion.Clear();
        errorProvider.Clear();
        CargarSolicitudesPendientes();
    }
}
