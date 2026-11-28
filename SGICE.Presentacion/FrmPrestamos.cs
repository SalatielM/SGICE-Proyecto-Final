using SGICE.Entidades;
using SGICE.Entidades.DTOs;
using SGICE.Entidades.Enums;
using SGICE.Negocio.Excepciones;
using SGICE.Negocio.Operaciones;
using SGICE.Negocio.Seguridad;

namespace SGICE.Presentacion;

public partial class FrmPrestamos : Form
{
    private readonly PrestamoServicios _prestamoServicios = new();
    private readonly PersonalServicios _personalServicios = new();
    private readonly ActivoFisicoServicios _activoFisicoServicios = new();

    private readonly List<DetallePrestamoDTO> _detalles = new();
    private List<ActivoFisicoDTO> _activosDisponibles = new();

    private sealed class ComboItem
    {
        public int Id { get; init; }
        public string Descripcion { get; init; } = string.Empty;
    }

    public FrmPrestamos()
    {
        InitializeComponent();
        Activated += (_, _) => CargarCombos();
        VisibleChanged += (_, _) => { if (Visible) CargarCombos(); };
    }

    private void FrmPrestamos_Load(object? sender, EventArgs e)
    {
        dtpFechaPrestamo.Value = DateTime.Today;
        dtpFechaLimite.Value = DateTime.Today.AddDays(7);
        CargarCombos();
        RefrescarGridDetalle();
    }

    private void CargarCombos()
    {
        try
        {
            object? solicitanteSel = cmbSolicitante.SelectedValue;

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
            if (solicitanteSel is int pId && itemsPersonal.Any(x => x.Id == pId))
            {
                cmbSolicitante.SelectedValue = pId;
            }

            CargarActivosDisponibles();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error al cargar catálogos para préstamos: {ExcepcionHelper.ObtenerMensajeDetallado(ex)}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void CargarActivosDisponibles()
    {
        _activosDisponibles = _activoFisicoServicios.Listar()
            .Where(a => a.EstadoId == (int)EstadoActivoFisico.Disponible)
            .OrderBy(a => a.CodEtiquetaQR)
            .ToList();

        var itemsActivos = _activosDisponibles
            .Select(a => new ComboItem
            {
                Id = a.IdActivoFisico,
                Descripcion = $"{a.CodEtiquetaQR} - {a.Activo} ({a.Ubicacion})"
            })
            .ToList();

        cmbActivosDisponibles.DataSource = null;
        cmbActivosDisponibles.DataSource = itemsActivos;
        cmbActivosDisponibles.DisplayMember = nameof(ComboItem.Descripcion);
        cmbActivosDisponibles.ValueMember = nameof(ComboItem.Id);
    }

    private void BtnBuscarQR_Click(object? sender, EventArgs e)
    {
        errorProvider.Clear();

        if (string.IsNullOrWhiteSpace(txtBuscarQR.Text))
        {
            errorProvider.SetError(txtBuscarQR, "Ingrese un código QR o número de serie para buscar.");
            return;
        }

        try
        {
            var dto = _activoFisicoServicios.ObtenerDtoPorEtiqueta(txtBuscarQR.Text.Trim());
            var detalle = _prestamoServicios.CrearDetalleDesdeActivo(dto.IdActivoFisico);
            _prestamoServicios.AgregarDetalle(_detalles, detalle);
            RefrescarGridDetalle();
            txtBuscarQR.Clear();
        }
        catch (NegocioExcepcion ex)
        {
            MessageBox.Show(ExcepcionHelper.ObtenerMensajeDetallado(ex), "Validación de Negocio", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error al buscar el activo físico: {ExcepcionHelper.ObtenerMensajeDetallado(ex)}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void BtnAgregar_Click(object? sender, EventArgs e)
    {
        errorProvider.Clear();

        if (cmbActivosDisponibles.SelectedValue is not int activoFisicoId || activoFisicoId <= 0)
        {
            MessageBox.Show("No hay un activo físico disponible seleccionado para agregar.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            var detalle = _prestamoServicios.CrearDetalleDesdeActivo(activoFisicoId);
            _prestamoServicios.AgregarDetalle(_detalles, detalle);
            RefrescarGridDetalle();
        }
        catch (NegocioExcepcion ex)
        {
            MessageBox.Show(ExcepcionHelper.ObtenerMensajeDetallado(ex), "Validación de Negocio", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error al agregar activo al préstamo: {ExcepcionHelper.ObtenerMensajeDetallado(ex)}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void BtnQuitar_Click(object? sender, EventArgs e)
    {
        if (dgvDetalle.CurrentRow?.DataBoundItem is DetallePrestamoDTO seleccionado)
        {
            try
            {
                _prestamoServicios.EliminarDetalle(_detalles, seleccionado.ActivoFisicoId);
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
        if (dgvDetalle.Columns["Estado"] != null)
            dgvDetalle.Columns["Estado"].HeaderText = "Estado";

        foreach (var col in new[] { "IdDetallePrestamo", "PrestamoId", "ActivoFisicoId", "ActivoId", "SubCategoriaId", "MarcaId", "EstadoId" })
        {
            if (dgvDetalle.Columns[col] != null)
                dgvDetalle.Columns[col].Visible = false;
        }

        lblTotalItems.Text = $"Activos seleccionados para préstamo: {_detalles.Count}";
    }

    private void BtnProcesar_Click(object? sender, EventArgs e)
    {
        errorProvider.Clear();

        if (cmbSolicitante.SelectedValue is not int solicitanteId || solicitanteId <= 0)
        {
            errorProvider.SetError(cmbSolicitante, "Seleccione el personal solicitante del préstamo.");
            return;
        }

        if (dtpFechaLimite.Value.Date < dtpFechaPrestamo.Value.Date)
        {
            errorProvider.SetError(dtpFechaLimite, "La fecha límite debe ser mayor o igual a la fecha de préstamo.");
            MessageBox.Show("La fecha límite de devolución debe ser mayor o igual a la fecha de inicio del préstamo.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (_detalles.Count == 0)
        {
            MessageBox.Show("Debe agregar al menos un activo físico al detalle del préstamo.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var confirmacion = MessageBox.Show(
            $"¿Está seguro de registrar el préstamo de {_detalles.Count} activo(s) para '{cmbSolicitante.Text}'?\n\nEsta operación cambiará el estado de los activos a 'Prestado'.",
            "Confirmar Préstamo",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        if (confirmacion != DialogResult.Yes) return;

        try
        {
            Cursor = Cursors.WaitCursor;
            btnProcesar.Enabled = false;

            var prestamo = new Prestamo
            {
                FechaPrestamo = dtpFechaPrestamo.Value,
                FechaLimite = dtpFechaLimite.Value,
                PersonalSolicitanteId = solicitanteId,
                EstadoId = (int)EstadoPrestamo.Vigente
            };

            var detalleEntidades = _detalles
                .Select(d => new DetallePrestamo { ActivoFisicoId = d.ActivoFisicoId })
                .ToList();

            _prestamoServicios.RegistrarPrestamo(prestamo, detalleEntidades);

            MessageBox.Show(
                $"Préstamo registrado exitosamente con {_detalles.Count} activo(s) asignado(s).",
                "Préstamo Registrado",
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
            MessageBox.Show($"Error al registrar el préstamo transaccional: {ExcepcionHelper.ObtenerMensajeDetallado(ex)}", "Error Crítico", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
        dtpFechaPrestamo.Value = DateTime.Today;
        dtpFechaLimite.Value = DateTime.Today.AddDays(7);
        txtBuscarQR.Clear();
        errorProvider.Clear();
    }
}
