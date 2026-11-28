namespace SGICE.Presentacion;

partial class FrmMantenimientos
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
        lblSolicitud = new Label();
        cmbSolicitudes = new ComboBox();
        btnRechazar = new Button();
        lblTecnico = new Label();
        cmbTecnico = new ComboBox();
        pnlActivoContainer = new Panel();
        grpEdicionDetalle = new GroupBox();
        lblActivoSeleccionado = new Label();
        txtActivoSeleccionado = new TextBox();
        lblEstadoDetalle = new Label();
        cmbEstadoDetalle = new ComboBox();
        lblSolucion = new Label();
        txtSolucion = new TextBox();
        btnAplicarItem = new Button();
        pnlDetalleContainer = new Panel();
        grpDetalle = new GroupBox();
        dgvDetalle = new DataGridView();
        pnlDetalleFooter = new Panel();
        lblTotalItems = new Label();
        pnlAcciones = new Panel();
        btnLimpiar = new Button();
        btnProcesar = new Button();
        ((System.ComponentModel.ISupportInitialize)errorProvider).BeginInit();
        pnlTop.SuspendLayout();
        pnlCabeceraContainer.SuspendLayout();
        grpCabecera.SuspendLayout();
        pnlActivoContainer.SuspendLayout();
        grpEdicionDetalle.SuspendLayout();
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
        lblTitulo.Text = "ÓRDENES DE MANTENIMIENTO";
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
        pnlCabeceraContainer.Size = new Size(1060, 102);
        pnlCabeceraContainer.TabIndex = 1;
        // 
        // grpCabecera
        // 
        grpCabecera.BackColor = SystemColors.Control;
        grpCabecera.Controls.Add(lblSolicitud);
        grpCabecera.Controls.Add(cmbSolicitudes);
        grpCabecera.Controls.Add(btnRechazar);
        grpCabecera.Controls.Add(lblTecnico);
        grpCabecera.Controls.Add(cmbTecnico);
        grpCabecera.Dock = DockStyle.Fill;
        grpCabecera.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        grpCabecera.ForeColor = Color.Black;
        grpCabecera.Location = new Point(8, 6);
        grpCabecera.Name = "grpCabecera";
        grpCabecera.Size = new Size(1044, 94);
        grpCabecera.TabIndex = 0;
        grpCabecera.TabStop = false;
        grpCabecera.Text = "Solicitud Pendiente y Técnico Asignado";
        // 
        // lblSolicitud
        // 
        lblSolicitud.AutoSize = true;
        lblSolicitud.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblSolicitud.ForeColor = Color.Black;
        lblSolicitud.Location = new Point(12, 26);
        lblSolicitud.Name = "lblSolicitud";
        lblSolicitud.Size = new Size(125, 15);
        lblSolicitud.TabIndex = 0;
        lblSolicitud.Text = "Solicitud Pendiente:";
        // 
        // cmbSolicitudes
        // 
        cmbSolicitudes.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        cmbSolicitudes.BackColor = SystemColors.Window;
        cmbSolicitudes.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbSolicitudes.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
        cmbSolicitudes.FormattingEnabled = true;
        cmbSolicitudes.Location = new Point(144, 23);
        cmbSolicitudes.Name = "cmbSolicitudes";
        cmbSolicitudes.Size = new Size(730, 23);
        cmbSolicitudes.TabIndex = 1;
        cmbSolicitudes.SelectedIndexChanged += CmbSolicitudes_SelectedIndexChanged;
        // 
        // btnRechazar
        // 
        btnRechazar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnRechazar.BackColor = Color.FromArgb(255, 235, 238);
        btnRechazar.FlatStyle = FlatStyle.Standard;
        btnRechazar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnRechazar.ForeColor = Color.Black;
        btnRechazar.Location = new Point(888, 20);
        btnRechazar.Name = "btnRechazar";
        btnRechazar.Size = new Size(142, 28);
        btnRechazar.TabIndex = 2;
        btnRechazar.Text = "Rechazar Solicitud";
        btnRechazar.UseVisualStyleBackColor = false;
        btnRechazar.Click += BtnRechazar_Click;
        // 
        // lblTecnico
        // 
        lblTecnico.AutoSize = true;
        lblTecnico.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblTecnico.ForeColor = Color.Black;
        lblTecnico.Location = new Point(12, 60);
        lblTecnico.Name = "lblTecnico";
        lblTecnico.Size = new Size(117, 15);
        lblTecnico.TabIndex = 3;
        lblTecnico.Text = "Técnico Asignado:";
        // 
        // cmbTecnico
        // 
        cmbTecnico.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        cmbTecnico.BackColor = SystemColors.Window;
        cmbTecnico.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbTecnico.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
        cmbTecnico.FormattingEnabled = true;
        cmbTecnico.Location = new Point(144, 57);
        cmbTecnico.Name = "cmbTecnico";
        cmbTecnico.Size = new Size(886, 23);
        cmbTecnico.TabIndex = 4;
        // 
        // pnlActivoContainer
        // 
        pnlActivoContainer.BackColor = SystemColors.Control;
        pnlActivoContainer.Controls.Add(grpEdicionDetalle);
        pnlActivoContainer.Dock = DockStyle.Top;
        pnlActivoContainer.Location = new Point(0, 134);
        pnlActivoContainer.Name = "pnlActivoContainer";
        pnlActivoContainer.Padding = new Padding(8, 2, 8, 2);
        pnlActivoContainer.Size = new Size(1060, 98);
        pnlActivoContainer.TabIndex = 2;
        // 
        // grpEdicionDetalle
        // 
        grpEdicionDetalle.BackColor = SystemColors.Control;
        grpEdicionDetalle.Controls.Add(lblActivoSeleccionado);
        grpEdicionDetalle.Controls.Add(txtActivoSeleccionado);
        grpEdicionDetalle.Controls.Add(lblEstadoDetalle);
        grpEdicionDetalle.Controls.Add(cmbEstadoDetalle);
        grpEdicionDetalle.Controls.Add(lblSolucion);
        grpEdicionDetalle.Controls.Add(txtSolucion);
        grpEdicionDetalle.Controls.Add(btnAplicarItem);
        grpEdicionDetalle.Dock = DockStyle.Fill;
        grpEdicionDetalle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        grpEdicionDetalle.ForeColor = Color.Black;
        grpEdicionDetalle.Location = new Point(8, 2);
        grpEdicionDetalle.Name = "grpEdicionDetalle";
        grpEdicionDetalle.Size = new Size(1044, 94);
        grpEdicionDetalle.TabIndex = 0;
        grpEdicionDetalle.TabStop = false;
        grpEdicionDetalle.Text = "Diagnóstico y Solución del Activo Seleccionado";
        // 
        // lblActivoSeleccionado
        // 
        lblActivoSeleccionado.AutoSize = true;
        lblActivoSeleccionado.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblActivoSeleccionado.ForeColor = Color.Black;
        lblActivoSeleccionado.Location = new Point(12, 26);
        lblActivoSeleccionado.Name = "lblActivoSeleccionado";
        lblActivoSeleccionado.Size = new Size(124, 15);
        lblActivoSeleccionado.TabIndex = 0;
        lblActivoSeleccionado.Text = "Activo Seleccionado:";
        // 
        // txtActivoSeleccionado
        // 
        txtActivoSeleccionado.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        txtActivoSeleccionado.BackColor = SystemColors.Window;
        txtActivoSeleccionado.BorderStyle = BorderStyle.FixedSingle;
        txtActivoSeleccionado.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
        txtActivoSeleccionado.Location = new Point(144, 23);
        txtActivoSeleccionado.Name = "txtActivoSeleccionado";
        txtActivoSeleccionado.ReadOnly = true;
        txtActivoSeleccionado.Size = new Size(460, 23);
        txtActivoSeleccionado.TabIndex = 1;
        // 
        // lblEstadoDetalle
        // 
        lblEstadoDetalle.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        lblEstadoDetalle.AutoSize = true;
        lblEstadoDetalle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblEstadoDetalle.ForeColor = Color.Black;
        lblEstadoDetalle.Location = new Point(620, 26);
        lblEstadoDetalle.Name = "lblEstadoDetalle";
        lblEstadoDetalle.Size = new Size(70, 15);
        lblEstadoDetalle.TabIndex = 2;
        lblEstadoDetalle.Text = "Resultado:";
        // 
        // cmbEstadoDetalle
        // 
        cmbEstadoDetalle.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        cmbEstadoDetalle.BackColor = SystemColors.Window;
        cmbEstadoDetalle.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbEstadoDetalle.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
        cmbEstadoDetalle.FormattingEnabled = true;
        cmbEstadoDetalle.Location = new Point(696, 23);
        cmbEstadoDetalle.Name = "cmbEstadoDetalle";
        cmbEstadoDetalle.Size = new Size(180, 23);
        cmbEstadoDetalle.TabIndex = 3;
        // 
        // lblSolucion
        // 
        lblSolucion.AutoSize = true;
        lblSolucion.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblSolucion.ForeColor = Color.Black;
        lblSolucion.Location = new Point(12, 60);
        lblSolucion.Name = "lblSolucion";
        lblSolucion.Size = new Size(115, 15);
        lblSolucion.TabIndex = 4;
        lblSolucion.Text = "Solución Aplicada:";
        // 
        // txtSolucion
        // 
        txtSolucion.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        txtSolucion.BackColor = SystemColors.Window;
        txtSolucion.BorderStyle = BorderStyle.FixedSingle;
        txtSolucion.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
        txtSolucion.Location = new Point(144, 57);
        txtSolucion.Name = "txtSolucion";
        txtSolucion.PlaceholderText = "Describa la intervención técnica o solución realizada...";
        txtSolucion.Size = new Size(732, 23);
        txtSolucion.TabIndex = 5;
        // 
        // btnAplicarItem
        // 
        btnAplicarItem.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnAplicarItem.BackColor = Color.FromArgb(224, 247, 250);
        btnAplicarItem.FlatStyle = FlatStyle.Standard;
        btnAplicarItem.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnAplicarItem.ForeColor = Color.Black;
        btnAplicarItem.Location = new Point(888, 54);
        btnAplicarItem.Name = "btnAplicarItem";
        btnAplicarItem.Size = new Size(142, 28);
        btnAplicarItem.TabIndex = 6;
        btnAplicarItem.Text = "Actualizar Fila";
        btnAplicarItem.UseVisualStyleBackColor = false;
        btnAplicarItem.Click += BtnAplicarItem_Click;
        // 
        // pnlDetalleContainer
        // 
        pnlDetalleContainer.BackColor = SystemColors.Control;
        pnlDetalleContainer.Controls.Add(grpDetalle);
        pnlDetalleContainer.Dock = DockStyle.Fill;
        pnlDetalleContainer.Location = new Point(0, 232);
        pnlDetalleContainer.Name = "pnlDetalleContainer";
        pnlDetalleContainer.Padding = new Padding(8, 2, 8, 2);
        pnlDetalleContainer.Size = new Size(1060, 346);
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
        grpDetalle.Size = new Size(1044, 342);
        grpDetalle.TabIndex = 0;
        grpDetalle.TabStop = false;
        grpDetalle.Text = "Activos de la Solicitud (Seleccione una fila para registrar solución)";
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
        dgvDetalle.Size = new Size(1028, 276);
        dgvDetalle.TabIndex = 0;
        dgvDetalle.SelectionChanged += DgvDetalle_SelectionChanged;
        // 
        // pnlDetalleFooter
        // 
        pnlDetalleFooter.BackColor = SystemColors.Control;
        pnlDetalleFooter.Controls.Add(lblTotalItems);
        pnlDetalleFooter.Dock = DockStyle.Bottom;
        pnlDetalleFooter.Location = new Point(8, 298);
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
        lblTotalItems.Size = new Size(253, 15);
        lblTotalItems.TabIndex = 0;
        lblTotalItems.Text = "Activos en la orden de mantenimiento: 0";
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
        btnLimpiar.Location = new Point(750, 7);
        btnLimpiar.Name = "btnLimpiar";
        btnLimpiar.Size = new Size(125, 28);
        btnLimpiar.TabIndex = 0;
        btnLimpiar.Text = "Recargar Lista";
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
        btnProcesar.Location = new Point(882, 7);
        btnProcesar.Name = "btnProcesar";
        btnProcesar.Size = new Size(170, 28);
        btnProcesar.TabIndex = 1;
        btnProcesar.Text = "Finalizar Mantenimiento";
        btnProcesar.UseVisualStyleBackColor = false;
        btnProcesar.Click += BtnProcesar_Click;
        // 
        // FrmMantenimientos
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
        Name = "FrmMantenimientos";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Órdenes de Mantenimiento";
        Load += FrmMantenimientos_Load;
        ((System.ComponentModel.ISupportInitialize)errorProvider).EndInit();
        pnlTop.ResumeLayout(false);
        pnlCabeceraContainer.ResumeLayout(false);
        grpCabecera.ResumeLayout(false);
        grpCabecera.PerformLayout();
        pnlActivoContainer.ResumeLayout(false);
        grpEdicionDetalle.ResumeLayout(false);
        grpEdicionDetalle.PerformLayout();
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
    private Label lblSolicitud;
    private ComboBox cmbSolicitudes;
    private Button btnRechazar;
    private Label lblTecnico;
    private ComboBox cmbTecnico;
    private Panel pnlActivoContainer;
    private GroupBox grpEdicionDetalle;
    private Label lblActivoSeleccionado;
    private TextBox txtActivoSeleccionado;
    private Label lblEstadoDetalle;
    private ComboBox cmbEstadoDetalle;
    private Label lblSolucion;
    private TextBox txtSolucion;
    private Button btnAplicarItem;
    private Panel pnlDetalleContainer;
    private GroupBox grpDetalle;
    private DataGridView dgvDetalle;
    private Panel pnlDetalleFooter;
    private Label lblTotalItems;
    private Panel pnlAcciones;
    private Button btnLimpiar;
    private Button btnProcesar;
}
