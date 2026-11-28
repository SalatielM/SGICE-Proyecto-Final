using SGICE.Entidades;
using SGICE.Entidades.DTOs;
using SGICE.Entidades.Enums;
using SGICE.Negocio.Excepciones;
using SGICE.Negocio.Operaciones;

namespace SGICE.Presentacion;

public partial class FrmSalidas : Form
{
    private readonly SalidaServicios _salidaServicios = new();
    private readonly ActivoFisicoServicios _activoFisicoServicios = new();

    private readonly List<DetalleSalidaDTO> _detalles = new();
    private List<ActivoFisicoDTO> _activosDisponibles = new();

    private sealed class ComboItem
    {
        public int Id { get; init; }
        public string Descripcion { get; init; } = string.Empty;
    }

    public FrmSalidas()
    {
        InitializeComponent();
        Activated += (_, _) => CargarCombos();
        VisibleChanged += (_, _) => { if (Visible) CargarCombos(); };
    }

    private void FrmSalidas_Load(object? sender, EventArgs e)
    {
        CargarCombos();
        RefrescarGridDetalle();
    }

    private void CargarCombos()
    {
        try
        {
            object? motivoSel = cmbMotivoSalida.SelectedItem;
            if (cmbMotivoSalida.DataSource == null)
            {
                cmbMotivoSalida.DataSource = Enum.GetValues<MotivoSalida>();
            }
            if (motivoSel is MotivoSalida m)
            {
                cmbMotivoSalida.SelectedItem = m;
            }
            CargarActivosDisponibles();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error al cargar catálogos para salidas: {ExcepcionHelper.ObtenerMensajeDetallado(ex)}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void CargarActivosDisponibles()
    {
        _activosDisponibles = _activoFisicoServicios.Listar()
            .Where(a => a.EstadoId == (int)EstadoActivoFisico.Disponible)
            .OrderBy(a => a.CodEtiquetaQR)
            .ToList();

        var items = _activosDisponibles
            .Select(a => new ComboItem
            {
                Id = a.IdActivoFisico,
                Descripcion = $"{a.CodEtiquetaQR} - {a.Activo} ({a.Ubicacion})"
            })
            .ToList();

        cmbActivosDisponibles.DataSource = null;
        cmbActivosDisponibles.DataSource = items;
        cmbActivosDisponibles.DisplayMember = nameof(ComboItem.Descripcion);
        cmbActivosDisponibles.ValueMember = nameof(ComboItem.Id);
    }

    private void BtnAgregar_Click(object? sender, EventArgs e)
    {
        errorProvider.Clear();

        if (cmbActivosDisponibles.SelectedValue is not int activoFisicoId || activoFisicoId <= 0)
        {
            MessageBox.Show("No hay un activo físico disponible seleccionado para agregar.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (cmbMotivoSalida.SelectedItem is not MotivoSalida motivo)
        {
            errorProvider.SetError(cmbMotivoSalida, "Seleccione el motivo de salida.");
            return;
        }

        var activo = _activosDisponibles.FirstOrDefault(a => a.IdActivoFisico == activoFisicoId);
        if (activo == null)
        {
            MessageBox.Show("No se encontró el activo físico seleccionado.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            var nuevoDetalle = new DetalleSalidaDTO
            {
                ActivoFisicoId = activo.IdActivoFisico,
                ActivoFisico = activo.Activo,
                CodEtiquetaQR = activo.CodEtiquetaQR,
                NumSerie = activo.NumSerie,
                UbicacionId = activo.UbicacionId,
                Ubicacion = activo.Ubicacion,
                EstadoId = activo.EstadoId,
                Estado = activo.Estado,
                EstadoDestilo = EstadoActivoFisico.DadoDeBaja,
                MotivoSalida = motivo
            };

            _salidaServicios.AgregarDetalle(_detalles, nuevoDetalle);
            RefrescarGridDetalle();
        }
        catch (NegocioExcepcion ex)
        {
            MessageBox.Show(ExcepcionHelper.ObtenerMensajeDetallado(ex), "Validación de Negocio", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error al agregar activo a la salida: {ExcepcionHelper.ObtenerMensajeDetallado(ex)}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void BtnQuitar_Click(object? sender, EventArgs e)
    {
        if (dgvDetalle.CurrentRow?.DataBoundItem is DetalleSalidaDTO seleccionado)
        {
            try
            {
                _salidaServicios.EliminarDetalle(_detalles, seleccionado.ActivoFisicoId);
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
        if (dgvDetalle.Columns["ActivoFisico"] != null)
            dgvDetalle.Columns["ActivoFisico"].HeaderText = "Activo";
        if (dgvDetalle.Columns["NumSerie"] != null)
            dgvDetalle.Columns["NumSerie"].HeaderText = "No. Serie";
        if (dgvDetalle.Columns["Ubicacion"] != null)
            dgvDetalle.Columns["Ubicacion"].HeaderText = "Ubicación";
        if (dgvDetalle.Columns["Estado"] != null)
            dgvDetalle.Columns["Estado"].HeaderText = "Estado Actual";
        if (dgvDetalle.Columns["MotivoSalida"] != null)
            dgvDetalle.Columns["MotivoSalida"].HeaderText = "Motivo de Salida";

        foreach (var col in new[] { "IdDetalleSalida", "SalidaId", "ActivoFisicoId", "UbicacionId", "EstadoId", "EstadoDestilo" })
        {
            if (dgvDetalle.Columns[col] != null)
                dgvDetalle.Columns[col].Visible = false;
        }

        lblTotalItems.Text = $"Activos seleccionados para salida: {_detalles.Count}";
    }

    private void BtnProcesar_Click(object? sender, EventArgs e)
    {
        errorProvider.Clear();

        if (_detalles.Count == 0)
        {
            MessageBox.Show("Debe agregar al menos un activo físico al detalle de la salida.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (string.IsNullOrWhiteSpace(txtRazon.Text))
        {
            errorProvider.SetError(txtRazon, "Ingrese la razón general de la salida o baja.");
            return;
        }

        var confirmacion = MessageBox.Show(
            $"¿Está seguro de registrar la salida / baja de {_detalles.Count} activo(s)?\n\nEsta operación cambiará el estado de los activos a 'Dado de Baja'.",
            "Confirmar Salida",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        if (confirmacion != DialogResult.Yes) return;

        try
        {
            Cursor = Cursors.WaitCursor;
            btnProcesar.Enabled = false;

            var salida = new Salida
            {
                RazonSalida = txtRazon.Text.Trim(),
                Observaciones = txtObservaciones.Text.Trim(),
                EstadoId = (int)EstadoGenerico.Activo
            };

            _salidaServicios.RegistrarSalida(salida, _detalles);

            MessageBox.Show(
                $"Salida #{salida.NumSalida} registrada exitosamente con {_detalles.Count} activo(s) dado(s) de baja.",
                "Salida Registrada",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            LimpiarTodo();
            CargarActivosDisponibles();
        }
        catch (NegocioExcepcion ex)
        {
            MessageBox.Show(ExcepcionHelper.ObtenerMensajeDetallado(ex), "Validación de Regla de Negocio", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error al registrar la salida transaccional: {ExcepcionHelper.ObtenerMensajeDetallado(ex)}", "Error Crítico", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
        txtRazon.Clear();
        txtObservaciones.Clear();
        errorProvider.Clear();
    }
}
