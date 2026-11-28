using SGICE.Entidades;
using SGICE.Entidades.DTOs;
using SGICE.Entidades.Enums;
using SGICE.Negocio.Excepciones;
using SGICE.Negocio.Operaciones;
using SGICE.Negocio.Seguridad;

namespace SGICE.Presentacion;

public partial class FrmDevoluciones : Form
{
    private readonly DevolucionServicios _devolucionServicios = new();
    private readonly PrestamoServicios _prestamoServicios = new();
    private readonly PersonalServicios _personalServicios = new();

    private readonly List<DetalleDevolucionDTO> _detallesDevolucion = new();
    private List<DetalleDevolucionDTO> _activosPendientesPrestamo = new();
    private bool _cargandoCombos;

    private sealed class ComboItem
    {
        public int Id { get; init; }
        public string Descripcion { get; init; } = string.Empty;
    }

    public FrmDevoluciones()
    {
        InitializeComponent();
        Activated += (_, _) => RecargarPendientesAlMostrar();
        VisibleChanged += (_, _) => { if (Visible) RecargarPendientesAlMostrar(); };
    }

    private void RecargarPendientesAlMostrar()
    {
        if (cmbSolicitante.DataSource == null)
        {
            CargarCombosIniciales();
            return;
        }
        try
        {
            CargarTodosLosPrestamosPendientes();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error al recargar préstamos pendientes: {ExcepcionHelper.ObtenerMensajeDetallado(ex)}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void FrmDevoluciones_Load(object? sender, EventArgs e)
    {
        dtpFechaDevolucion.Value = DateTime.Today;
        CargarCombosIniciales();
        RefrescarGridDetalle();
    }

    private void CargarCombosIniciales()
    {
        try
        {
            _cargandoCombos = true;

            cmbEstadoDevolucion.DataSource = Enum.GetValues<EstadoDetalleDevolucion>();
            cmbEstadoDevolucion.SelectedItem = EstadoDetalleDevolucion.Bueno;

            var personal = _personalServicios.Listar()
                .Where(p => p.EstadoId == (int)EstadoGenerico.Activo)
                .ToList();

            if (personal.Count == 0)
            {
                personal = _personalServicios.Listar().ToList();
            }

            var itemsPersonal = personal
                .Select(p => new ComboItem
                {
                    Id = p.IdPersonal,
                    Descripcion = $"{p.CodPersonal} - {p.Nombre} {p.Apellido}"
                })
                .ToList();

            cmbSolicitante.DataSource = itemsPersonal;
            cmbSolicitante.DisplayMember = nameof(ComboItem.Descripcion);
            cmbSolicitante.ValueMember = nameof(ComboItem.Id);

            _cargandoCombos = false;
            CargarTodosLosPrestamosPendientes();
        }
        catch (Exception ex)
        {
            _cargandoCombos = false;
            MessageBox.Show($"Error al cargar catálogos para devoluciones: {ExcepcionHelper.ObtenerMensajeDetallado(ex)}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void CargarTodosLosPrestamosPendientes()
    {
        var pendientes = _prestamoServicios.Listar()
            .Where(p => p.EstadoId == (int)EstadoPrestamo.Vigente || p.EstadoId == (int)EstadoPrestamo.DevueltoParcial)
            .OrderByDescending(p => p.IdPrestamo)
            .ToList();

        EnlazarPrestamos(pendientes);
    }

    private void BtnBuscarPrestamos_Click(object? sender, EventArgs e)
    {
        errorProvider.Clear();

        if (cmbSolicitante.SelectedValue is not int personalId || personalId <= 0)
        {
            errorProvider.SetError(cmbSolicitante, "Seleccione un miembro del personal.");
            return;
        }

        try
        {
            var prestamos = _prestamoServicios.ObtenerPrestamosPendientes(personalId);
            EnlazarPrestamos(prestamos);
        }
        catch (NegocioExcepcion ex)
        {
            EnlazarPrestamos(new List<PrestamoDTO>());
            MessageBox.Show(ExcepcionHelper.ObtenerMensajeDetallado(ex), "Consulta de Préstamos", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error al consultar préstamos pendientes: {ExcepcionHelper.ObtenerMensajeDetallado(ex)}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void EnlazarPrestamos(List<PrestamoDTO> prestamos)
    {
        _cargandoCombos = true;

        var items = prestamos
            .Select(p => new ComboItem
            {
                Id = p.IdPrestamo,
                Descripcion = $"Préstamo #{p.IdPrestamo} - {p.PersonalSolicitante} ({p.FechaPrestamo:dd/MM/yyyy} | {p.Estado})"
            })
            .ToList();

        cmbPrestamo.DataSource = null;
        cmbPrestamo.DataSource = items;
        cmbPrestamo.DisplayMember = nameof(ComboItem.Descripcion);
        cmbPrestamo.ValueMember = nameof(ComboItem.Id);

        _cargandoCombos = false;
        CargarDetalleDelPrestamoSeleccionado();
    }

    private void CmbPrestamo_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (_cargandoCombos) return;
        CargarDetalleDelPrestamoSeleccionado();
    }

    private void CargarDetalleDelPrestamoSeleccionado()
    {
        _detallesDevolucion.Clear();
        RefrescarGridDetalle();

        if (cmbPrestamo.SelectedValue is not int prestamoId || prestamoId <= 0)
        {
            _activosPendientesPrestamo.Clear();
            cmbActivosPrestamo.DataSource = null;
            lblPendientesInfo.Text = "Pendientes por devolver: 0";
            return;
        }

        try
        {
            _activosPendientesPrestamo = _devolucionServicios.ObtenerDetallePrestamo(prestamoId);
            int pendientes = _devolucionServicios.ObtenerCantidadPendiente(prestamoId);
            lblPendientesInfo.Text = $"Pendientes por devolver: {pendientes}";

            var itemsActivos = _activosPendientesPrestamo
                .Select(a => new ComboItem
                {
                    Id = a.ActivoFisicoId,
                    Descripcion = $"{a.CodEtiquetaQR} - {a.Activo}"
                })
                .ToList();

            cmbActivosPrestamo.DataSource = null;
            cmbActivosPrestamo.DataSource = itemsActivos;
            cmbActivosPrestamo.DisplayMember = nameof(ComboItem.Descripcion);
            cmbActivosPrestamo.ValueMember = nameof(ComboItem.Id);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error al cargar activos pendientes del préstamo: {ExcepcionHelper.ObtenerMensajeDetallado(ex)}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void BtnAgregar_Click(object? sender, EventArgs e)
    {
        errorProvider.Clear();

        if (cmbActivosPrestamo.SelectedValue is not int activoFisicoId || activoFisicoId <= 0)
        {
            MessageBox.Show("No hay un activo pendiente seleccionado para devolver.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (cmbEstadoDevolucion.SelectedItem is not EstadoDetalleDevolucion estadoSeleccionado)
        {
            errorProvider.SetError(cmbEstadoDevolucion, "Seleccione el estado de recepción del activo.");
            return;
        }

        var baseItem = _activosPendientesPrestamo.FirstOrDefault(a => a.ActivoFisicoId == activoFisicoId);
        if (baseItem == null)
        {
            MessageBox.Show("El activo seleccionado no corresponde al préstamo.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            var nuevo = new DetalleDevolucionDTO
            {
                ActivoFisicoId = baseItem.ActivoFisicoId,
                ActivoId = baseItem.ActivoId,
                Activo = baseItem.Activo,
                CodEtiquetaQR = baseItem.CodEtiquetaQR,
                NumSerie = baseItem.NumSerie,
                MarcaId = baseItem.MarcaId,
                Marca = baseItem.Marca,
                SubCategoriaId = baseItem.SubCategoriaId,
                SubCategoria = baseItem.SubCategoria,
                EstadoDevolucionId = (int)estadoSeleccionado,
                EstadoDevolucion = estadoSeleccionado.ToString(),
                Obervacion = txtObservacionItem.Text.Trim()
            };

            _devolucionServicios.AgregarDetalle(_detallesDevolucion, nuevo);
            RefrescarGridDetalle();
            txtObservacionItem.Clear();
        }
        catch (NegocioExcepcion ex)
        {
            MessageBox.Show(ExcepcionHelper.ObtenerMensajeDetallado(ex), "Validación de Negocio", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void BtnAgregarTodos_Click(object? sender, EventArgs e)
    {
        if (_activosPendientesPrestamo.Count == 0)
        {
            MessageBox.Show("El préstamo seleccionado no tiene activos pendientes por devolver.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var estadoSeleccionado = cmbEstadoDevolucion.SelectedItem is EstadoDetalleDevolucion estado
            ? estado
            : EstadoDetalleDevolucion.Bueno;

        int agregados = 0;
        foreach (var baseItem in _activosPendientesPrestamo)
        {
            if (_devolucionServicios.ExisteActivoEnDetalle(_detallesDevolucion, baseItem.ActivoFisicoId))
            {
                continue;
            }

            var nuevo = new DetalleDevolucionDTO
            {
                ActivoFisicoId = baseItem.ActivoFisicoId,
                ActivoId = baseItem.ActivoId,
                Activo = baseItem.Activo,
                CodEtiquetaQR = baseItem.CodEtiquetaQR,
                NumSerie = baseItem.NumSerie,
                MarcaId = baseItem.MarcaId,
                Marca = baseItem.Marca,
                SubCategoriaId = baseItem.SubCategoriaId,
                SubCategoria = baseItem.SubCategoria,
                EstadoDevolucionId = (int)estadoSeleccionado,
                EstadoDevolucion = estadoSeleccionado.ToString(),
                Obervacion = txtObservacionItem.Text.Trim()
            };

            _devolucionServicios.AgregarDetalle(_detallesDevolucion, nuevo);
            agregados++;
        }

        if (agregados > 0)
        {
            RefrescarGridDetalle();
            txtObservacionItem.Clear();
        }
        else
        {
            MessageBox.Show("Todos los activos pendientes ya fueron agregados a la devolución.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }

    private void BtnQuitar_Click(object? sender, EventArgs e)
    {
        if (dgvDetalle.CurrentRow?.DataBoundItem is DetalleDevolucionDTO seleccionado)
        {
            try
            {
                _devolucionServicios.EliminarDetalle(_detallesDevolucion, seleccionado.ActivoFisicoId);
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
        dgvDetalle.DataSource = _detallesDevolucion.ToList();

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
        if (dgvDetalle.Columns["EstadoDevolucion"] != null)
            dgvDetalle.Columns["EstadoDevolucion"].HeaderText = "Estado Recepción";
        if (dgvDetalle.Columns["Obervacion"] != null)
            dgvDetalle.Columns["Obervacion"].HeaderText = "Observación";

        foreach (var col in new[]
        {
            "IdDetalleDevolucion", "DevolucionId", "ActivoFisicoId", "ActivoId",
            "MarcaId", "SubCategoriaId", "EstadoDevolucionId", "IdDevolucion",
            "PrestamoId", "PersonalId", "Solicitante", "CodPersonal",
            "FechaPrestamo", "FechaDevolucion"
        })
        {
            if (dgvDetalle.Columns[col] != null)
                dgvDetalle.Columns[col].Visible = false;
        }

        lblTotalItems.Text = $"Activos a devolver en esta operación: {_detallesDevolucion.Count}";
    }

    private void BtnProcesar_Click(object? sender, EventArgs e)
    {
        errorProvider.Clear();

        if (cmbPrestamo.SelectedValue is not int prestamoId || prestamoId <= 0)
        {
            errorProvider.SetError(cmbPrestamo, "Seleccione un préstamo pendiente de devolución.");
            return;
        }

        if (dtpFechaDevolucion.Value.Date > DateTime.Today)
        {
            errorProvider.SetError(dtpFechaDevolucion, "La fecha de devolución no puede ser posterior al día de hoy.");
            return;
        }

        if (_detallesDevolucion.Count == 0)
        {
            MessageBox.Show("Debe agregar al menos un activo físico a devolver.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var confirmacion = MessageBox.Show(
            $"¿Está seguro de registrar la devolución de {_detallesDevolucion.Count} activo(s) del Préstamo #{prestamoId}?\n\nSe actualizará el estado de cada activo y del préstamo.",
            "Confirmar Devolución",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        if (confirmacion != DialogResult.Yes) return;

        try
        {
            Cursor = Cursors.WaitCursor;
            btnProcesar.Enabled = false;

            var devolucion = new Devolucion
            {
                PrestamoId = prestamoId,
                FechaDevolucion = dtpFechaDevolucion.Value,
                ObervacioneGeneral = txtObservacionGeneral.Text.Trim()
            };

            _devolucionServicios.RegistrarDevolucion(devolucion, _detallesDevolucion);

            MessageBox.Show(
                $"Devolución registrada exitosamente con {_detallesDevolucion.Count} activo(s) recibido(s).",
                "Devolución Completada",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            LimpiarTodo();
            CargarTodosLosPrestamosPendientes();
        }
        catch (NegocioExcepcion ex)
        {
            MessageBox.Show(ExcepcionHelper.ObtenerMensajeDetallado(ex), "Validación de Regla de Negocio", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error al registrar la devolución transaccional: {ExcepcionHelper.ObtenerMensajeDetallado(ex)}", "Error Crítico", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
        CargarTodosLosPrestamosPendientes();
    }

    private void LimpiarTodo()
    {
        _detallesDevolucion.Clear();
        RefrescarGridDetalle();
        dtpFechaDevolucion.Value = DateTime.Today;
        txtObservacionGeneral.Clear();
        txtObservacionItem.Clear();
        cmbEstadoDevolucion.SelectedItem = EstadoDetalleDevolucion.Bueno;
        errorProvider.Clear();
    }
}
