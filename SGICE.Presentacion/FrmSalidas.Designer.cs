namespace SGICE.Presentacion;

partial class FrmSalidas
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
        lblRazon = new Label();
        txtRazon = new TextBox();
        lblObservaciones = new Label();
        txtObservaciones = new TextBox();
        pnlActivoContainer = new Panel();
        grpActivo = new GroupBox();
        lblActivo = new Label();
        cmbActivosDisponibles = new ComboBox();
        lblMotivoSalida = new Label();
        cmbMotivoSalida = new ComboBox();
        btnAgregar = new Button();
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
        lblTitulo.Text = "SALIDAS Y BAJAS DE ACTIVOS";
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
        pnlCabeceraContainer.Size = new Size(1060, 124);
        pnlCabeceraContainer.TabIndex = 1;
        // 
        // grpCabecera
        // 
        grpCabecera.BackColor = SystemColors.Control;
        grpCabecera.Controls.Add(lblRazon);
        grpCabecera.Controls.Add(txtRazon);
        grpCabecera.Controls.Add(lblObservaciones);
        grpCabecera.Controls.Add(txtObservaciones);
        grpCabecera.Dock = DockStyle.Fill;
        grpCabecera.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        grpCabecera.ForeColor = Color.Black;
        grpCabecera.Location = new Point(8, 6);
        grpCabecera.Name = "grpCabecera";
        grpCabecera.Size = new Size(1044, 116);
        grpCabecera.TabIndex = 0;
        grpCabecera.TabStop = false;
        grpCabecera.Text = "Datos Generales de la Salida";
        // 
        // lblRazon
        // 
        lblRazon.AutoSize = true;
        lblRazon.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblRazon.ForeColor = Color.Black;
        lblRazon.Location = new Point(12, 26);
        lblRazon.Name = "lblRazon";
        lblRazon.Size = new Size(105, 15);
        lblRazon.TabIndex = 0;
        lblRazon.Text = "Razón de Salida:";
        // 
        // txtRazon
        // 
        txtRazon.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        txtRazon.BackColor = SystemColors.Window;
        txtRazon.BorderStyle = BorderStyle.FixedSingle;
        txtRazon.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
        txtRazon.Location = new Point(128, 23);
        txtRazon.Name = "txtRazon";
        txtRazon.PlaceholderText = "Ej. Descargo por obsolescencia, daño irreparable o donación...";
        txtRazon.Size = new Size(902, 23);
        txtRazon.TabIndex = 1;
        // 
        // lblObservaciones
        // 
        lblObservaciones.AutoSize = true;
        lblObservaciones.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblObservaciones.ForeColor = Color.Black;
        lblObservaciones.Location = new Point(12, 62);
        lblObservaciones.Name = "lblObservaciones";
        lblObservaciones.Size = new Size(92, 15);
        lblObservaciones.TabIndex = 2;
        lblObservaciones.Text = "Observaciones:";
        // 
        // txtObservaciones
        // 
        txtObservaciones.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        txtObservaciones.BackColor = SystemColors.Window;
        txtObservaciones.BorderStyle = BorderStyle.FixedSingle;
        txtObservaciones.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
        txtObservaciones.Location = new Point(128, 58);
        txtObservaciones.MaxLength = 300;
        txtObservaciones.Multiline = true;
        txtObservaciones.Name = "txtObservaciones";
        txtObservaciones.PlaceholderText = "Observaciones adicionales (máximo 300 caracteres)...";
        txtObservaciones.Size = new Size(902, 45);
        txtObservaciones.TabIndex = 3;
        // 
        // pnlActivoContainer
        // 
        pnlActivoContainer.BackColor = SystemColors.Control;
        pnlActivoContainer.Controls.Add(grpActivo);
        pnlActivoContainer.Dock = DockStyle.Top;
        pnlActivoContainer.Location = new Point(0, 156);
        pnlActivoContainer.Name = "pnlActivoContainer";
        pnlActivoContainer.Padding = new Padding(8, 2, 8, 2);
        pnlActivoContainer.Size = new Size(1060, 66);
        pnlActivoContainer.TabIndex = 2;
        // 
        // grpActivo
        // 
        grpActivo.BackColor = SystemColors.Control;
        grpActivo.Controls.Add(lblActivo);
        grpActivo.Controls.Add(cmbActivosDisponibles);
        grpActivo.Controls.Add(lblMotivoSalida);
        grpActivo.Controls.Add(cmbMotivoSalida);
        grpActivo.Controls.Add(btnAgregar);
        grpActivo.Dock = DockStyle.Fill;
        grpActivo.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        grpActivo.ForeColor = Color.Black;
        grpActivo.Location = new Point(8, 2);
        grpActivo.Name = "grpActivo";
        grpActivo.Size = new Size(1044, 62);
        grpActivo.TabIndex = 0;
        grpActivo.TabStop = false;
        grpActivo.Text = "Selección de Activo y Motivo de Descargo";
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
        cmbActivosDisponibles.Location = new Point(134, 23);
        cmbActivosDisponibles.Name = "cmbActivosDisponibles";
        cmbActivosDisponibles.Size = new Size(490, 23);
        cmbActivosDisponibles.TabIndex = 1;
        // 
        // lblMotivoSalida
        // 
        lblMotivoSalida.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        lblMotivoSalida.AutoSize = true;
        lblMotivoSalida.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblMotivoSalida.ForeColor = Color.Black;
        lblMotivoSalida.Location = new Point(638, 26);
        lblMotivoSalida.Name = "lblMotivoSalida";
        lblMotivoSalida.Size = new Size(52, 15);
        lblMotivoSalida.TabIndex = 2;
        lblMotivoSalida.Text = "Motivo:";
        // 
        // cmbMotivoSalida
        // 
        cmbMotivoSalida.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        cmbMotivoSalida.BackColor = SystemColors.Window;
        cmbMotivoSalida.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbMotivoSalida.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
        cmbMotivoSalida.FormattingEnabled = true;
        cmbMotivoSalida.Location = new Point(696, 23);
        cmbMotivoSalida.Name = "cmbMotivoSalida";
        cmbMotivoSalida.Size = new Size(205, 23);
        cmbMotivoSalida.TabIndex = 3;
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
        btnAgregar.TabIndex = 4;
        btnAgregar.Text = "Agregar";
        btnAgregar.UseVisualStyleBackColor = false;
        btnAgregar.Click += BtnAgregar_Click;
        // 
        // pnlDetalleContainer
        // 
        pnlDetalleContainer.BackColor = SystemColors.Control;
        pnlDetalleContainer.Controls.Add(grpDetalle);
        pnlDetalleContainer.Dock = DockStyle.Fill;
        pnlDetalleContainer.Location = new Point(0, 222);
        pnlDetalleContainer.Name = "pnlDetalleContainer";
        pnlDetalleContainer.Padding = new Padding(8, 2, 8, 2);
        pnlDetalleContainer.Size = new Size(1060, 356);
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
        grpDetalle.Size = new Size(1044, 352);
        grpDetalle.TabIndex = 0;
        grpDetalle.TabStop = false;
        grpDetalle.Text = "Detalle de Activos para Salida / Baja";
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
        dgvDetalle.Size = new Size(1028, 286);
        dgvDetalle.TabIndex = 0;
        // 
        // pnlDetalleFooter
        // 
        pnlDetalleFooter.BackColor = SystemColors.Control;
        pnlDetalleFooter.Controls.Add(lblTotalItems);
        pnlDetalleFooter.Controls.Add(btnQuitar);
        pnlDetalleFooter.Dock = DockStyle.Bottom;
        pnlDetalleFooter.Location = new Point(8, 308);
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
        lblTotalItems.Size = new Size(216, 15);
        lblTotalItems.TabIndex = 0;
        lblTotalItems.Text = "Activos seleccionados para salida: 0";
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
        btnProcesar.Text = "Guardar Salida";
        btnProcesar.UseVisualStyleBackColor = false;
        btnProcesar.Click += BtnProcesar_Click;
        // 
        // FrmSalidas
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
        Name = "FrmSalidas";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Salidas y Bajas de Activos";
        Load += FrmSalidas_Load;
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
    private Label lblRazon;
    private TextBox txtRazon;
    private Label lblObservaciones;
    private TextBox txtObservaciones;
    private Panel pnlActivoContainer;
    private GroupBox grpActivo;
    private Label lblActivo;
    private ComboBox cmbActivosDisponibles;
    private Label lblMotivoSalida;
    private ComboBox cmbMotivoSalida;
    private Button btnAgregar;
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
