using SGICE.Entidades;
using SGICE.Entidades.DTOs;
using SGICE.Entidades.Enums;
using SGICE.Negocio.Excepciones;
using SGICE.Negocio.Operaciones;

namespace SGICE.Presentacion;

public partial class FrmSolicitudesMantenimiento : Form
{
    private readonly SolicitudMantenimientoServicios _solicitudServicios = new();
    private readonly ActivoFisicoServicios _activoFisicoServicios = new();

    private readonly List<DetalleSolicitudMantenimientoDTO> _detalles = new();

    private sealed class ComboItem
    {
        public int Id { get; init; }
        public string Descripcion { get; init; } = string.Empty;
    }

    public FrmSolicitudesMantenimiento()
    {
        InitializeComponent();
        Activated += (_, _) => CargarDatosIniciales();
        VisibleChanged += (_, _) => { if (Visible) CargarDatosIniciales(); };
    }

    private void FrmSolicitudesMantenimiento_Load(object? sender, EventArgs e)
    {
        dtpFechaSolicitud.Value = DateTime.Today;
        CargarDatosIniciales();
        RefrescarGridDetalle();
    }

    private void CargarDatosIniciales()
    {
        try
        {
            int proximoNumero = _solicitudServicios.ObtenerProximoNumeroSolicitud();
            txtNoSolicitud.Text = proximoNumero.ToString("D6");

            CargarActivosElegibles();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error al cargar datos de solicitud de mantenimiento: {ExcepcionHelper.ObtenerMensajeDetallado(ex)}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void CargarActivosElegibles()
    {
        var activos = _activoFisicoServicios.Listar()
            .Where(a => a.EstadoId != (int)EstadoActivoFisico.Prestado &&
                        a.EstadoId != (int)EstadoActivoFisico.PendienteDeMantenimiento &&
                        a.EstadoId != (int)EstadoActivoFisico.DadoDeBaja)
            .OrderBy(a => a.CodEtiquetaQR)
            .ToList();

        var items = activos
            .Select(a => new ComboItem
            {
                Id = a.IdActivoFisico,
                Descripcion = $"{a.CodEtiquetaQR} - {a.Activo} ({a.Estado})"
            })
            .ToList();

        cmbActivos.DataSource = null;
        cmbActivos.DataSource = items;
        cmbActivos.DisplayMember = nameof(ComboItem.Descripcion);
        cmbActivos.ValueMember = nameof(ComboItem.Id);
    }

    private void BtnAgregar_Click(object? sender, EventArgs e)
    {
        errorProvider.Clear();

        if (cmbActivos.SelectedValue is not int activoFisicoId || activoFisicoId <= 0)
        {
            MessageBox.Show("No hay un activo físico seleccionado para agregar.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (string.IsNullOrWhiteSpace(txtProblema.Text))
        {
            errorProvider.SetError(txtProblema, "Describa el problema o falla presentada por el activo.");
            return;
        }

        try
        {
            var detalle = _solicitudServicios.ObtenerActivoParaSolicitud(activoFisicoId);
            if (detalle == null)
            {
                MessageBox.Show("No se pudo obtener la información técnica del activo seleccionado.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            detalle.DescripcionProblema = txtProblema.Text.Trim();
            _solicitudServicios.AgregarDetalle(_detalles, detalle);

            RefrescarGridDetalle();
            txtProblema.Clear();
        }
        catch (NegocioExcepcion ex)
        {
            MessageBox.Show(ExcepcionHelper.ObtenerMensajeDetallado(ex), "Validación de Negocio", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error al agregar activo a la solicitud: {ExcepcionHelper.ObtenerMensajeDetallado(ex)}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void BtnQuitar_Click(object? sender, EventArgs e)
    {
        if (dgvDetalle.CurrentRow?.DataBoundItem is DetalleSolicitudMantenimientoDTO seleccionado)
        {
            try
            {
                _solicitudServicios.EliminarDetalle(_detalles, seleccionado.ActivoFisicoId);
                RefrescarGridDetalle();
            }
            catch (NegocioExcepcion ex)
            {
                MessageBox.Show(ExcepcionHelper.ObtenerMensajeDetallado(ex), "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        else
        {
            MessageBox.Show("Seleccione un renglón del detalle para quitarlo.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }

    private void RefrescarGridDetalle()
    {
        dgvDetalle.DataSource = null;
        dgvDetalle.DataSource = _detalles.ToList();

        if (dgvDetalle.Columns["CodEtiquetaQR"] != null)
            dgvDetalle.Columns["CodEtiquetaQR"].HeaderText = "Etiqueta QR";
        if (dgvDetalle.Columns["Activo"] != null)
            dgvDetalle.Columns["Activo"].HeaderText = "Activo";
        if (dgvDetalle.Columns["SubCategoria"] != null)
            dgvDetalle.Columns["SubCategoria"].HeaderText = "Subcategoría";
        if (dgvDetalle.Columns["Marca"] != null)
            dgvDetalle.Columns["Marca"].HeaderText = "Marca";
        if (dgvDetalle.Columns["NumSerie"] != null)
            dgvDetalle.Columns["NumSerie"].HeaderText = "No. Serie";
        if (dgvDetalle.Columns["DescripcionProblema"] != null)
            dgvDetalle.Columns["DescripcionProblema"].HeaderText = "Descripción del Problema";

        foreach (var col in new[]
        {
            "ActivoFisicoId", "ActivoId", "CategoriaId", "Categoria",
            "SubCategoriaId", "EstadoId", "Estado", "MarcaId",
            "UbicacionId", "Ubicacion"
        })
        {
            if (dgvDetalle.Columns[col] != null)
                dgvDetalle.Columns[col].Visible = false;
        }

        lblTotalItems.Text = $"Activos incluidos en la solicitud: {_detalles.Count}";
    }

    private void BtnProcesar_Click(object? sender, EventArgs e)
    {
        errorProvider.Clear();

        if (dtpFechaSolicitud.Value.Date > DateTime.Today)
        {
            errorProvider.SetError(dtpFechaSolicitud, "La fecha de solicitud no puede ser posterior al día de hoy.");
            return;
        }

        if (_detalles.Count == 0)
        {
            MessageBox.Show("Debe agregar al menos un activo físico a la solicitud de mantenimiento.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var confirmacion = MessageBox.Show(
            $"¿Está seguro de registrar la solicitud de mantenimiento con {_detalles.Count} activo(s)?\n\nLos activos reportados pasarán a estado 'Pendiente de Mantenimiento'.",
            "Confirmar Solicitud",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        if (confirmacion != DialogResult.Yes) return;

        try
        {
            Cursor = Cursors.WaitCursor;
            btnProcesar.Enabled = false;

            var solicitud = new SolicitudMantenimiento
            {
                FechaSolicitud = dtpFechaSolicitud.Value,
                ObservacionGeneral = txtObservacion.Text.Trim()
            };

            int idGenerado = _solicitudServicios.RegistrarSolicitud(solicitud, _detalles);

            MessageBox.Show(
                $"Solicitud de mantenimiento #{idGenerado:D6} registrada exitosamente.",
                "Solicitud Registrada",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            LimpiarTodo();
            CargarDatosIniciales();
        }
        catch (NegocioExcepcion ex)
        {
            MessageBox.Show(ExcepcionHelper.ObtenerMensajeDetallado(ex), "Validación de Regla de Negocio", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error al registrar la solicitud de mantenimiento: {ExcepcionHelper.ObtenerMensajeDetallado(ex)}", "Error Crítico", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            Cursor = Cursors.Default;
            btnProcesar.Enabled = true;
        }
    }

    private void BtnLimpiar_Click(object? sender, EventArgs e)
    {
        LimpiarTodo();
    }

    private void LimpiarTodo()
    {
        _detalles.Clear();
        RefrescarGridDetalle();
        dtpFechaSolicitud.Value = DateTime.Today;
        txtObservacion.Clear();
        txtProblema.Clear();
        errorProvider.Clear();
    }
}
