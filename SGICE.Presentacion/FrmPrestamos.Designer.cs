namespace SGICE.Presentacion;

partial class FrmPrestamos
{
    private System.ComponentModel.IContainer components = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        DataGridViewCellStyle dgvHeaderStyle = new DataGridViewCellStyle();
        DataGridViewCellStyle dgvCellStyle = new DataGridViewCellStyle();
        errorProvider = new ErrorProvider(components);
        pnlTop = new Panel();
        lblTitulo = new Label();
        pnlCabeceraContainer = new Panel();
        grpCabecera = new GroupBox();
        lblSolicitante = new Label();
        cmbSolicitante = new ComboBox();
        lblFechaPrestamo = new Label();
        dtpFechaPrestamo = new DateTimePicker();
        lblFechaLimite = new Label();
        dtpFechaLimite = new DateTimePicker();
        pnlActivoContainer = new Panel();
        grpActivo = new GroupBox();
        lblActivo = new Label();
        cmbActivosDisponibles = new ComboBox();
        btnAgregar = new Button();
        lblBuscarQR = new Label();
        txtBuscarQR = new TextBox();
        btnBuscarQR = new Button();
        pnlDetalleContainer = new Panel();
        grpDetalle = new GroupBox();
        dgvDetalle = new DataGridView();
        pnlDetalleFooter = new Panel();
        lblTotalItems = new Label();
        btnQuitar = new Button();
        pnlAcciones = new Panel();
        btnLimpiar = new Button();
        btnProcesar = new Button();
        ((System.ComponentModel.ISupportInitialize)errorProvider).BeginInit();
        pnlTop.SuspendLayout();
        pnlCabeceraContainer.SuspendLayout();
        grpCabecera.SuspendLayout();
        pnlActivoContainer.SuspendLayout();
        grpActivo.SuspendLayout();
        pnlDetalleContainer.SuspendLayout();
        grpDetalle.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvDetalle).BeginInit();
        pnlDetalleFooter.SuspendLayout();
        pnlAcciones.SuspendLayout();
        SuspendLayout();
        // 
        // errorProvider
        // 
        errorProvider.ContainerControl = this;
        // 
        // pnlTop
        // 
        pnlTop.BackColor = Color.FromArgb(142, 177, 209);
        pnlTop.Controls.Add(lblTitulo);
        pnlTop.Dock = DockStyle.Top;
        pnlTop.Location = new Point(0, 0);
        pnlTop.Name = "pnlTop";
        pnlTop.Size = new Size(1060, 32);
        pnlTop.TabIndex = 0;
        // 
        // lblTitulo
        // 
        lblTitulo.Dock = DockStyle.Fill;
        lblTitulo.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblTitulo.ForeColor = Color.Black;
        lblTitulo.Location = new Point(0, 0);
        lblTitulo.Name = "lblTitulo";
        lblTitulo.Size = new Size(1060, 32);
        lblTitulo.TabIndex = 0;
        lblTitulo.Text = "PRÉSTAMO DE ACTIVOS FÍSICOS";
        lblTitulo.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // pnlCabeceraContainer
        // 
        pnlCabeceraContainer.BackColor = SystemColors.Control;
        pnlCabeceraContainer.Controls.Add(grpCabecera);
        pnlCabeceraContainer.Dock = DockStyle.Top;
        pnlCabeceraContainer.Location = new Point(0, 32);
        pnlCabeceraContainer.Name = "pnlCabeceraContainer";
        pnlCabeceraContainer.Padding = new Padding(8, 6, 8, 2);
        pnlCabeceraContainer.Size = new Size(1060, 76);
        pnlCabeceraContainer.TabIndex = 1;
        // 
        // grpCabecera
        // 
        grpCabecera.BackColor = SystemColors.Control;
        grpCabecera.Controls.Add(lblSolicitante);
        grpCabecera.Controls.Add(cmbSolicitante);
        grpCabecera.Controls.Add(lblFechaPrestamo);
        grpCabecera.Controls.Add(dtpFechaPrestamo);
        grpCabecera.Controls.Add(lblFechaLimite);
        grpCabecera.Controls.Add(dtpFechaLimite);
        grpCabecera.Dock = DockStyle.Fill;
        grpCabecera.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        grpCabecera.ForeColor = Color.Black;
        grpCabecera.Location = new Point(8, 6);
        grpCabecera.Name = "grpCabecera";
        grpCabecera.Size = new Size(1044, 68);
        grpCabecera.TabIndex = 0;
        grpCabecera.TabStop = false;
        grpCabecera.Text = "Datos Generales del Préstamo";
        // 
        // lblSolicitante
        // 
        lblSolicitante.AutoSize = true;
        lblSolicitante.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblSolicitante.ForeColor = Color.Black;
        lblSolicitante.Location = new Point(12, 28);
        lblSolicitante.Name = "lblSolicitante";
        lblSolicitante.Size = new Size(74, 15);
        lblSolicitante.TabIndex = 0;
        lblSolicitante.Text = "Solicitante:";
        // 
        // cmbSolicitante
        // 
        cmbSolicitante.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        cmbSolicitante.BackColor = SystemColors.Window;
        cmbSolicitante.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbSolicitante.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
        cmbSolicitante.FormattingEnabled = true;
        cmbSolicitante.Location = new Point(92, 25);
        cmbSolicitante.Name = "cmbSolicitante";
        cmbSolicitante.Size = new Size(410, 23);
        cmbSolicitante.TabIndex = 1;
        // 
        // lblFechaPrestamo
        // 
        lblFechaPrestamo.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        lblFechaPrestamo.AutoSize = true;
        lblFechaPrestamo.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblFechaPrestamo.ForeColor = Color.Black;
        lblFechaPrestamo.Location = new Point(522, 28);
        lblFechaPrestamo.Name = "lblFechaPrestamo";
        lblFechaPrestamo.Size = new Size(99, 15);
        lblFechaPrestamo.TabIndex = 2;
        lblFechaPrestamo.Text = "Fecha Préstamo:";
        // 
        // dtpFechaPrestamo
        // 
        dtpFechaPrestamo.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        dtpFechaPrestamo.CustomFormat = "dd/MM/yyyy";
        dtpFechaPrestamo.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
        dtpFechaPrestamo.Format = DateTimePickerFormat.Custom;
        dtpFechaPrestamo.Location = new Point(627, 25);
        dtpFechaPrestamo.Name = "dtpFechaPrestamo";
        dtpFechaPrestamo.Size = new Size(135, 23);
        dtpFechaPrestamo.TabIndex = 3;
        // 
        // lblFechaLimite
        // 
        lblFechaLimite.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        lblFechaLimite.AutoSize = true;
        lblFechaLimite.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblFechaLimite.ForeColor = Color.Black;
        lblFechaLimite.Location = new Point(780, 28);
        lblFechaLimite.Name = "lblFechaLimite";
        lblFechaLimite.Size = new Size(109, 15);
        lblFechaLimite.TabIndex = 4;
        lblFechaLimite.Text = "Fecha Devolución:";
        // 
        // dtpFechaLimite
        // 
        dtpFechaLimite.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        dtpFechaLimite.CustomFormat = "dd/MM/yyyy";
        dtpFechaLimite.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
        dtpFechaLimite.Format = DateTimePickerFormat.Custom;
        dtpFechaLimite.Location = new Point(895, 25);
        dtpFechaLimite.Name = "dtpFechaLimite";
        dtpFechaLimite.Size = new Size(135, 23);
        dtpFechaLimite.TabIndex = 5;
        // 
        // pnlActivoContainer
        // 
        pnlActivoContainer.BackColor = SystemColors.Control;
        pnlActivoContainer.Controls.Add(grpActivo);
        pnlActivoContainer.Dock = DockStyle.Top;
        pnlActivoContainer.Location = new Point(0, 108);
        pnlActivoContainer.Name = "pnlActivoContainer";
        pnlActivoContainer.Padding = new Padding(8, 2, 8, 2);
        pnlActivoContainer.Size = new Size(1060, 96);
        pnlActivoContainer.TabIndex = 2;
        // 
        // grpActivo
        // 
        grpActivo.BackColor = SystemColors.Control;
        grpActivo.Controls.Add(lblActivo);
        grpActivo.Controls.Add(cmbActivosDisponibles);
        grpActivo.Controls.Add(btnAgregar);
        grpActivo.Controls.Add(lblBuscarQR);
        grpActivo.Controls.Add(txtBuscarQR);
        grpActivo.Controls.Add(btnBuscarQR);
        grpActivo.Dock = DockStyle.Fill;
        grpActivo.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        grpActivo.ForeColor = Color.Black;
        grpActivo.Location = new Point(8, 2);
        grpActivo.Name = "grpActivo";
        grpActivo.Size = new Size(1044, 92);
        grpActivo.TabIndex = 0;
        grpActivo.TabStop = false;
        grpActivo.Text = "Selección de Activos Disponibles";
        // 
        // lblActivo
        // 
        lblActivo.AutoSize = true;
        lblActivo.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblActivo.ForeColor = Color.Black;
        lblActivo.Location = new Point(12, 26);
        lblActivo.Name = "lblActivo";
        lblActivo.Size = new Size(116, 15);
        lblActivo.TabIndex = 0;
        lblActivo.Text = "Activo Disponible:";
        // 
        // cmbActivosDisponibles
        // 
        cmbActivosDisponibles.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        cmbActivosDisponibles.BackColor = SystemColors.Window;
        cmbActivosDisponibles.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbActivosDisponibles.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
        cmbActivosDisponibles.FormattingEnabled = true;
        cmbActivosDisponibles.Location = new Point(136, 23);
        cmbActivosDisponibles.Name = "cmbActivosDisponibles";
        cmbActivosDisponibles.Size = new Size(766, 23);
        cmbActivosDisponibles.TabIndex = 1;
        // 
        // btnAgregar
        // 
        btnAgregar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnAgregar.BackColor = Color.FromArgb(232, 245, 233);
        btnAgregar.FlatStyle = FlatStyle.Standard;
        btnAgregar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnAgregar.ForeColor = Color.Black;
        btnAgregar.Location = new Point(915, 20);
        btnAgregar.Name = "btnAgregar";
        btnAgregar.Size = new Size(115, 28);
        btnAgregar.TabIndex = 2;
        btnAgregar.Text = "Agregar";
        btnAgregar.UseVisualStyleBackColor = false;
        btnAgregar.Click += BtnAgregar_Click;
        // 
        // lblBuscarQR
        // 
        lblBuscarQR.AutoSize = true;
        lblBuscarQR.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblBuscarQR.ForeColor = Color.Black;
        lblBuscarQR.Location = new Point(12, 59);
        lblBuscarQR.Name = "lblBuscarQR";
        lblBuscarQR.Size = new Size(118, 15);
        lblBuscarQR.TabIndex = 3;
        lblBuscarQR.Text = "Buscar QR / Serie:";
        // 
        // txtBuscarQR
        // 
        txtBuscarQR.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        txtBuscarQR.BackColor = SystemColors.Window;
        txtBuscarQR.BorderStyle = BorderStyle.FixedSingle;
        txtBuscarQR.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
        txtBuscarQR.Location = new Point(136, 56);
        txtBuscarQR.Name = "txtBuscarQR";
        txtBuscarQR.PlaceholderText = "AF-0000001 o número de serie...";
        txtBuscarQR.Size = new Size(766, 23);
        txtBuscarQR.TabIndex = 4;
        // 
        // btnBuscarQR
        // 
        btnBuscarQR.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnBuscarQR.BackColor = Color.FromArgb(224, 247, 250);
        btnBuscarQR.FlatStyle = FlatStyle.Standard;
        btnBuscarQR.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnBuscarQR.ForeColor = Color.Black;
        btnBuscarQR.Location = new Point(915, 53);
        btnBuscarQR.Name = "btnBuscarQR";
        btnBuscarQR.Size = new Size(115, 28);
        btnBuscarQR.TabIndex = 5;
        btnBuscarQR.Text = "Agregar QR";
        btnBuscarQR.UseVisualStyleBackColor = false;
        btnBuscarQR.Click += BtnBuscarQR_Click;
        // 
        // pnlDetalleContainer
        // 
        pnlDetalleContainer.BackColor = SystemColors.Control;
        pnlDetalleContainer.Controls.Add(grpDetalle);
        pnlDetalleContainer.Dock = DockStyle.Fill;
        pnlDetalleContainer.Location = new Point(0, 204);
        pnlDetalleContainer.Name = "pnlDetalleContainer";
        pnlDetalleContainer.Padding = new Padding(8, 2, 8, 2);
        pnlDetalleContainer.Size = new Size(1060, 374);
        pnlDetalleContainer.TabIndex = 3;
        // 
        // grpDetalle
        // 
        grpDetalle.BackColor = SystemColors.Control;
        grpDetalle.Controls.Add(dgvDetalle);
        grpDetalle.Controls.Add(pnlDetalleFooter);
        grpDetalle.Dock = DockStyle.Fill;
        grpDetalle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        grpDetalle.ForeColor = Color.Black;
        grpDetalle.Location = new Point(8, 2);
        grpDetalle.Name = "grpDetalle";
        grpDetalle.Padding = new Padding(8);
        grpDetalle.Size = new Size(1044, 370);
        grpDetalle.TabIndex = 0;
        grpDetalle.TabStop = false;
        grpDetalle.Text = "Detalle de Activos a Prestar";
        // 
        // dgvDetalle
        // 
        dgvDetalle.AllowUserToAddRows = false;
        dgvDetalle.AllowUserToDeleteRows = false;
        dgvDetalle.AllowUserToResizeRows = false;
        dgvDetalle.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvDetalle.BackgroundColor = Color.White;
        dgvDetalle.BorderStyle = BorderStyle.FixedSingle;
        dgvHeaderStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dgvHeaderStyle.BackColor = SystemColors.Control;
        dgvHeaderStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        dgvHeaderStyle.ForeColor = Color.Black;
        dgvHeaderStyle.SelectionBackColor = SystemColors.Highlight;
        dgvHeaderStyle.SelectionForeColor = SystemColors.HighlightText;
        dgvHeaderStyle.WrapMode = DataGridViewTriState.True;
        dgvDetalle.ColumnHeadersDefaultCellStyle = dgvHeaderStyle;
        dgvDetalle.ColumnHeadersHeight = 26;
        dgvCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dgvCellStyle.BackColor = SystemColors.Window;
        dgvCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
        dgvCellStyle.ForeColor = Color.Black;
        dgvCellStyle.SelectionBackColor = SystemColors.Highlight;
        dgvCellStyle.SelectionForeColor = SystemColors.HighlightText;
        dgvCellStyle.WrapMode = DataGridViewTriState.False;
        dgvDetalle.DefaultCellStyle = dgvCellStyle;
        dgvDetalle.Dock = DockStyle.Fill;
        dgvDetalle.EnableHeadersVisualStyles = true;
        dgvDetalle.Location = new Point(8, 22);
        dgvDetalle.MultiSelect = false;
        dgvDetalle.Name = "dgvDetalle";
        dgvDetalle.ReadOnly = true;
        dgvDetalle.RowHeadersVisible = true;
        dgvDetalle.RowHeadersWidth = 25;
        dgvDetalle.RowTemplate.Height = 24;
        dgvDetalle.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvDetalle.Size = new Size(1028, 304);
        dgvDetalle.TabIndex = 0;
        // 
        // pnlDetalleFooter
        // 
        pnlDetalleFooter.BackColor = SystemColors.Control;
        pnlDetalleFooter.Controls.Add(lblTotalItems);
        pnlDetalleFooter.Controls.Add(btnQuitar);
        pnlDetalleFooter.Dock = DockStyle.Bottom;
        pnlDetalleFooter.Location = new Point(8, 326);
        pnlDetalleFooter.Name = "pnlDetalleFooter";
        pnlDetalleFooter.Size = new Size(1028, 36);
        pnlDetalleFooter.TabIndex = 1;
        // 
        // lblTotalItems
        // 
        lblTotalItems.AutoSize = true;
        lblTotalItems.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblTotalItems.ForeColor = Color.Black;
        lblTotalItems.Location = new Point(2, 10);
        lblTotalItems.Name = "lblTotalItems";
        lblTotalItems.Size = new Size(227, 15);
        lblTotalItems.TabIndex = 0;
        lblTotalItems.Text = "Activos seleccionados para préstamo: 0";
        // 
        // btnQuitar
        // 
        btnQuitar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnQuitar.BackColor = Color.FromArgb(255, 235, 238);
        btnQuitar.FlatStyle = FlatStyle.Standard;
        btnQuitar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnQuitar.ForeColor = Color.Black;
        btnQuitar.Location = new Point(913, 5);
        btnQuitar.Name = "btnQuitar";
        btnQuitar.Size = new Size(115, 28);
        btnQuitar.TabIndex = 1;
        btnQuitar.Text = "Eliminar Fila";
        btnQuitar.UseVisualStyleBackColor = false;
        btnQuitar.Click += BtnQuitar_Click;
        // 
        // pnlAcciones
        // 
        pnlAcciones.BackColor = SystemColors.Control;
        pnlAcciones.Controls.Add(btnLimpiar);
        pnlAcciones.Controls.Add(btnProcesar);
        pnlAcciones.Dock = DockStyle.Bottom;
        pnlAcciones.Location = new Point(0, 578);
        pnlAcciones.Name = "pnlAcciones";
        pnlAcciones.Size = new Size(1060, 42);
        pnlAcciones.TabIndex = 4;
        // 
        // btnLimpiar
        // 
        btnLimpiar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnLimpiar.BackColor = Color.FromArgb(224, 247, 250);
        btnLimpiar.FlatStyle = FlatStyle.Standard;
        btnLimpiar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnLimpiar.ForeColor = Color.Black;
        btnLimpiar.Location = new Point(780, 7);
        btnLimpiar.Name = "btnLimpiar";
        btnLimpiar.Size = new Size(125, 28);
        btnLimpiar.TabIndex = 0;
        btnLimpiar.Text = "Limpiar Campos";
        btnLimpiar.UseVisualStyleBackColor = false;
        btnLimpiar.Click += BtnLimpiar_Click;
        // 
        // btnProcesar
        // 
        btnProcesar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnProcesar.BackColor = Color.FromArgb(232, 245, 233);
        btnProcesar.FlatStyle = FlatStyle.Standard;
        btnProcesar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnProcesar.ForeColor = Color.Black;
        btnProcesar.Location = new Point(912, 7);
        btnProcesar.Name = "btnProcesar";
        btnProcesar.Size = new Size(140, 28);
        btnProcesar.TabIndex = 1;
        btnProcesar.Text = "Guardar Préstamo";
        btnProcesar.UseVisualStyleBackColor = false;
        btnProcesar.Click += BtnProcesar_Click;
        // 
        // FrmPrestamos
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = SystemColors.Control;
        ClientSize = new Size(1060, 620);
        Controls.Add(pnlDetalleContainer);
        Controls.Add(pnlAcciones);
        Controls.Add(pnlActivoContainer);
        Controls.Add(pnlCabeceraContainer);
        Controls.Add(pnlTop);
        Name = "FrmPrestamos";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Préstamo de Activos Físicos";
        Load += FrmPrestamos_Load;
        ((System.ComponentModel.ISupportInitialize)errorProvider).EndInit();
        pnlTop.ResumeLayout(false);
        pnlCabeceraContainer.ResumeLayout(false);
        grpCabecera.ResumeLayout(false);
        grpCabecera.PerformLayout();
        pnlActivoContainer.ResumeLayout(false);
        grpActivo.ResumeLayout(false);
        grpActivo.PerformLayout();
        pnlDetalleContainer.ResumeLayout(false);
        grpDetalle.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dgvDetalle).EndInit();
        pnlDetalleFooter.ResumeLayout(false);
        pnlDetalleFooter.PerformLayout();
        pnlAcciones.ResumeLayout(false);
        ResumeLayout(false);
    }

    #endregion

    private ErrorProvider errorProvider;
    private Panel pnlTop;
    private Label lblTitulo;
    private Panel pnlCabeceraContainer;
    private GroupBox grpCabecera;
    private Label lblSolicitante;
    private ComboBox cmbSolicitante;
    private Label lblFechaPrestamo;
    private DateTimePicker dtpFechaPrestamo;
    private Label lblFechaLimite;
    private DateTimePicker dtpFechaLimite;
    private Panel pnlActivoContainer;
    private GroupBox grpActivo;
    private Label lblActivo;
    private ComboBox cmbActivosDisponibles;
    private Button btnAgregar;
    private Label lblBuscarQR;
    private TextBox txtBuscarQR;
    private Button btnBuscarQR;
    private Panel pnlDetalleContainer;
    private GroupBox grpDetalle;
    private DataGridView dgvDetalle;
    private Panel pnlDetalleFooter;
    private Label lblTotalItems;
    private Button btnQuitar;
    private Panel pnlAcciones;
    private Button btnLimpiar;
    private Button btnProcesar;
}
