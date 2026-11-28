namespace SGICE.Presentacion;

partial class FrmEntradas
{
    private System.ComponentModel.IContainer components = null;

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
        DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
        errorProvider = new ErrorProvider(components);
        pnlTop = new Panel();
        lblTitulo = new Label();
        pnlCabeceraContainer = new Panel();
        grpCabecera = new GroupBox();
        lblTipoDoc = new Label();
        cmbTipoDoc = new ComboBox();
        lblNoDoc = new Label();
        txtNoDoc = new TextBox();
        lblObservacion = new Label();
        txtObservacion = new TextBox();
        pnlGeneracionContainer = new Panel();
        grpGeneracion = new GroupBox();
        lblActivo = new Label();
        cmbActivo = new ComboBox();
        lblCantidad = new Label();
        txtCantidad = new TextBox();
        btnGenerar = new Button();
        pnlDetalleContainer = new Panel();
        grpDetalle = new GroupBox();
        dgvActivosFisicos = new DataGridView();
        pnlDetalleFooter = new Panel();
        lblTotalActivos = new Label();
        btnQuitar = new Button();
        pnlAcciones = new Panel();
        btnLimpiar = new Button();
        btnProcesar = new Button();
        ((System.ComponentModel.ISupportInitialize)errorProvider).BeginInit();
        pnlTop.SuspendLayout();
        pnlCabeceraContainer.SuspendLayout();
        grpCabecera.SuspendLayout();
        pnlGeneracionContainer.SuspendLayout();
        grpGeneracion.SuspendLayout();
        pnlDetalleContainer.SuspendLayout();
        grpDetalle.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvActivosFisicos).BeginInit();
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
        pnlTop.Margin = new Padding(3, 4, 3, 4);
        pnlTop.Name = "pnlTop";
        pnlTop.Size = new Size(1211, 43);
        pnlTop.TabIndex = 0;
        // 
        // lblTitulo
        // 
        lblTitulo.Dock = DockStyle.Fill;
        lblTitulo.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblTitulo.ForeColor = Color.Black;
        lblTitulo.Location = new Point(0, 0);
        lblTitulo.Name = "lblTitulo";
        lblTitulo.Size = new Size(1211, 43);
        lblTitulo.TabIndex = 0;
        lblTitulo.Text = "ENTRADA DE ACTIVOS A INVENTARIO";
        lblTitulo.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // pnlCabeceraContainer
        // 
        pnlCabeceraContainer.BackColor = SystemColors.Control;
        pnlCabeceraContainer.Controls.Add(grpCabecera);
        pnlCabeceraContainer.Dock = DockStyle.Top;
        pnlCabeceraContainer.Location = new Point(0, 43);
        pnlCabeceraContainer.Margin = new Padding(3, 4, 3, 4);
        pnlCabeceraContainer.Name = "pnlCabeceraContainer";
        pnlCabeceraContainer.Padding = new Padding(9, 8, 9, 3);
        pnlCabeceraContainer.Size = new Size(1211, 165);
        pnlCabeceraContainer.TabIndex = 1;
        // 
        // grpCabecera
        // 
        grpCabecera.BackColor = SystemColors.Control;
        grpCabecera.Controls.Add(lblTipoDoc);
        grpCabecera.Controls.Add(cmbTipoDoc);
        grpCabecera.Controls.Add(lblNoDoc);
        grpCabecera.Controls.Add(txtNoDoc);
        grpCabecera.Controls.Add(lblObservacion);
        grpCabecera.Controls.Add(txtObservacion);
        grpCabecera.Dock = DockStyle.Fill;
        grpCabecera.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        grpCabecera.ForeColor = Color.Black;
        grpCabecera.Location = new Point(9, 8);
        grpCabecera.Margin = new Padding(3, 4, 3, 4);
        grpCabecera.Name = "grpCabecera";
        grpCabecera.Padding = new Padding(3, 4, 3, 4);
        grpCabecera.Size = new Size(1193, 154);
        grpCabecera.TabIndex = 0;
        grpCabecera.TabStop = false;
        grpCabecera.Text = "Datos Generales de la Entrada";
        // 
        // lblTipoDoc
        // 
        lblTipoDoc.AutoSize = true;
        lblTipoDoc.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblTipoDoc.ForeColor = Color.Black;
        lblTipoDoc.Location = new Point(14, 35);
        lblTipoDoc.Name = "lblTipoDoc";
        lblTipoDoc.Size = new Size(167, 20);
        lblTipoDoc.TabIndex = 0;
        lblTipoDoc.Text = "Documento de Origen:";
        lblTipoDoc.Click += lblTipoDoc_Click;
        // 
        // cmbTipoDoc
        // 
        cmbTipoDoc.BackColor = SystemColors.Window;
        cmbTipoDoc.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbTipoDoc.Font = new Font("Segoe UI", 9F);
        cmbTipoDoc.FormattingEnabled = true;
        cmbTipoDoc.Location = new Point(187, 31);
        cmbTipoDoc.Margin = new Padding(3, 4, 3, 4);
        cmbTipoDoc.Name = "cmbTipoDoc";
        cmbTipoDoc.Size = new Size(251, 28);
        cmbTipoDoc.TabIndex = 1;
        // 
        // lblNoDoc
        // 
        lblNoDoc.AutoSize = true;
        lblNoDoc.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblNoDoc.ForeColor = Color.Black;
        lblNoDoc.Location = new Point(446, 35);
        lblNoDoc.Name = "lblNoDoc";
        lblNoDoc.Size = new Size(124, 20);
        lblNoDoc.TabIndex = 2;
        lblNoDoc.Text = "No. Documento:";
        // 
        // txtNoDoc
        // 
        txtNoDoc.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        txtNoDoc.BackColor = SystemColors.Window;
        txtNoDoc.BorderStyle = BorderStyle.FixedSingle;
        txtNoDoc.Font = new Font("Segoe UI", 9F);
        txtNoDoc.Location = new Point(567, 31);
        txtNoDoc.Margin = new Padding(3, 4, 3, 4);
        txtNoDoc.Name = "txtNoDoc";
        txtNoDoc.PlaceholderText = "FAC-98432";
        txtNoDoc.Size = new Size(610, 27);
        txtNoDoc.TabIndex = 3;
        // 
        // lblObservacion
        // 
        lblObservacion.AutoSize = true;
        lblObservacion.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblObservacion.ForeColor = Color.Black;
        lblObservacion.Location = new Point(14, 83);
        lblObservacion.Name = "lblObservacion";
        lblObservacion.Size = new Size(115, 20);
        lblObservacion.TabIndex = 4;
        lblObservacion.Text = "Observaciones:";
        // 
        // txtObservacion
        // 
        txtObservacion.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        txtObservacion.BackColor = SystemColors.Window;
        txtObservacion.BorderStyle = BorderStyle.FixedSingle;
        txtObservacion.Font = new Font("Segoe UI", 9F);
        txtObservacion.Location = new Point(174, 77);
        txtObservacion.Margin = new Padding(3, 4, 3, 4);
        txtObservacion.Multiline = true;
        txtObservacion.Name = "txtObservacion";
        txtObservacion.Size = new Size(1003, 59);
        txtObservacion.TabIndex = 5;
        // 
        // pnlGeneracionContainer
        // 
        pnlGeneracionContainer.BackColor = SystemColors.Control;
        pnlGeneracionContainer.Controls.Add(grpGeneracion);
        pnlGeneracionContainer.Dock = DockStyle.Top;
        pnlGeneracionContainer.Location = new Point(0, 208);
        pnlGeneracionContainer.Margin = new Padding(3, 4, 3, 4);
        pnlGeneracionContainer.Name = "pnlGeneracionContainer";
        pnlGeneracionContainer.Padding = new Padding(9, 3, 9, 3);
        pnlGeneracionContainer.Size = new Size(1211, 88);
        pnlGeneracionContainer.TabIndex = 2;
        // 
        // grpGeneracion
        // 
        grpGeneracion.BackColor = SystemColors.Control;
        grpGeneracion.Controls.Add(lblActivo);
        grpGeneracion.Controls.Add(cmbActivo);
        grpGeneracion.Controls.Add(lblCantidad);
        grpGeneracion.Controls.Add(txtCantidad);
        grpGeneracion.Controls.Add(btnGenerar);
        grpGeneracion.Dock = DockStyle.Fill;
        grpGeneracion.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        grpGeneracion.ForeColor = Color.Black;
        grpGeneracion.Location = new Point(9, 3);
        grpGeneracion.Margin = new Padding(3, 4, 3, 4);
        grpGeneracion.Name = "grpGeneracion";
        grpGeneracion.Padding = new Padding(3, 4, 3, 4);
        grpGeneracion.Size = new Size(1193, 82);
        grpGeneracion.TabIndex = 0;
        grpGeneracion.TabStop = false;
        grpGeneracion.Text = "Selección de Activo y Cantidad";
        // 
        // lblActivo
        // 
        lblActivo.AutoSize = true;
        lblActivo.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblActivo.ForeColor = Color.Black;
        lblActivo.Location = new Point(14, 35);
        lblActivo.Name = "lblActivo";
        lblActivo.Size = new Size(58, 20);
        lblActivo.TabIndex = 0;
        lblActivo.Text = "Activo:";
        // 
        // cmbActivo
        // 
        cmbActivo.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        cmbActivo.BackColor = SystemColors.Window;
        cmbActivo.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbActivo.Font = new Font("Segoe UI", 9F);
        cmbActivo.FormattingEnabled = true;
        cmbActivo.Location = new Point(78, 31);
        cmbActivo.Margin = new Padding(3, 4, 3, 4);
        cmbActivo.Name = "cmbActivo";
        cmbActivo.Size = new Size(742, 28);
        cmbActivo.TabIndex = 1;
        // 
        // lblCantidad
        // 
        lblCantidad.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        lblCantidad.AutoSize = true;
        lblCantidad.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblCantidad.ForeColor = Color.Black;
        lblCantidad.Location = new Point(839, 35);
        lblCantidad.Name = "lblCantidad";
        lblCantidad.Size = new Size(75, 20);
        lblCantidad.TabIndex = 2;
        lblCantidad.Text = "Cantidad:";
        // 
        // txtCantidad
        // 
        txtCantidad.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        txtCantidad.BackColor = SystemColors.Window;
        txtCantidad.BorderStyle = BorderStyle.FixedSingle;
        txtCantidad.Font = new Font("Segoe UI", 9F);
        txtCantidad.Location = new Point(915, 31);
        txtCantidad.Margin = new Padding(3, 4, 3, 4);
        txtCantidad.Name = "txtCantidad";
        txtCantidad.PlaceholderText = "1";
        txtCantidad.Size = new Size(114, 27);
        txtCantidad.TabIndex = 3;
        // 
        // btnGenerar
        // 
        btnGenerar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnGenerar.BackColor = Color.FromArgb(232, 245, 233);
        btnGenerar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnGenerar.ForeColor = Color.Black;
        btnGenerar.Location = new Point(1046, 27);
        btnGenerar.Margin = new Padding(3, 4, 3, 4);
        btnGenerar.Name = "btnGenerar";
        btnGenerar.Size = new Size(131, 37);
        btnGenerar.TabIndex = 4;
        btnGenerar.Text = "Agregar";
        btnGenerar.UseVisualStyleBackColor = false;
        btnGenerar.Click += BtnGenerar_Click;
        // 
        // pnlDetalleContainer
        // 
        pnlDetalleContainer.BackColor = SystemColors.Control;
        pnlDetalleContainer.Controls.Add(grpDetalle);
        pnlDetalleContainer.Dock = DockStyle.Fill;
        pnlDetalleContainer.Location = new Point(0, 296);
        pnlDetalleContainer.Margin = new Padding(3, 4, 3, 4);
        pnlDetalleContainer.Name = "pnlDetalleContainer";
        pnlDetalleContainer.Padding = new Padding(9, 3, 9, 3);
        pnlDetalleContainer.Size = new Size(1211, 475);
        pnlDetalleContainer.TabIndex = 3;
        // 
        // grpDetalle
        // 
        grpDetalle.BackColor = SystemColors.Control;
        grpDetalle.Controls.Add(dgvActivosFisicos);
        grpDetalle.Controls.Add(pnlDetalleFooter);
        grpDetalle.Dock = DockStyle.Fill;
        grpDetalle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        grpDetalle.ForeColor = Color.Black;
        grpDetalle.Location = new Point(9, 3);
        grpDetalle.Margin = new Padding(3, 4, 3, 4);
        grpDetalle.Name = "grpDetalle";
        grpDetalle.Padding = new Padding(9, 11, 9, 11);
        grpDetalle.Size = new Size(1193, 469);
        grpDetalle.TabIndex = 0;
        grpDetalle.TabStop = false;
        grpDetalle.Text = "Activos Físicos Generados (Etiquetas QR)";
        // 
        // dgvActivosFisicos
        // 
        dgvActivosFisicos.AllowUserToAddRows = false;
        dgvActivosFisicos.AllowUserToDeleteRows = false;
        dgvActivosFisicos.AllowUserToResizeRows = false;
        dgvActivosFisicos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvActivosFisicos.BackgroundColor = Color.White;
        dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle1.BackColor = SystemColors.Control;
        dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        dataGridViewCellStyle1.ForeColor = Color.Black;
        dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
        dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
        dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
        dgvActivosFisicos.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
        dgvActivosFisicos.ColumnHeadersHeight = 26;
        dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle2.BackColor = SystemColors.Window;
        dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F);
        dataGridViewCellStyle2.ForeColor = Color.Black;
        dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
        dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
        dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
        dgvActivosFisicos.DefaultCellStyle = dataGridViewCellStyle2;
        dgvActivosFisicos.Dock = DockStyle.Fill;
        dgvActivosFisicos.Location = new Point(9, 31);
        dgvActivosFisicos.Margin = new Padding(3, 4, 3, 4);
        dgvActivosFisicos.MultiSelect = false;
        dgvActivosFisicos.Name = "dgvActivosFisicos";
        dgvActivosFisicos.ReadOnly = true;
        dgvActivosFisicos.RowHeadersWidth = 25;
        dgvActivosFisicos.RowTemplate.Height = 24;
        dgvActivosFisicos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvActivosFisicos.Size = new Size(1175, 379);
        dgvActivosFisicos.TabIndex = 0;
        // 
        // pnlDetalleFooter
        // 
        pnlDetalleFooter.BackColor = SystemColors.Control;
        pnlDetalleFooter.Controls.Add(lblTotalActivos);
        pnlDetalleFooter.Controls.Add(btnQuitar);
        pnlDetalleFooter.Dock = DockStyle.Bottom;
        pnlDetalleFooter.Location = new Point(9, 410);
        pnlDetalleFooter.Margin = new Padding(3, 4, 3, 4);
        pnlDetalleFooter.Name = "pnlDetalleFooter";
        pnlDetalleFooter.Size = new Size(1175, 48);
        pnlDetalleFooter.TabIndex = 1;
        // 
        // lblTotalActivos
        // 
        lblTotalActivos.AutoSize = true;
        lblTotalActivos.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblTotalActivos.ForeColor = Color.Black;
        lblTotalActivos.Location = new Point(2, 13);
        lblTotalActivos.Name = "lblTotalActivos";
        lblTotalActivos.Size = new Size(295, 20);
        lblTotalActivos.TabIndex = 0;
        lblTotalActivos.Text = "Total de activos físicos generados (AF): 0";
        // 
        // btnQuitar
        // 
        btnQuitar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnQuitar.BackColor = Color.FromArgb(255, 235, 238);
        btnQuitar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnQuitar.ForeColor = Color.Black;
        btnQuitar.Location = new Point(1043, 7);
        btnQuitar.Margin = new Padding(3, 4, 3, 4);
        btnQuitar.Name = "btnQuitar";
        btnQuitar.Size = new Size(131, 37);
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
        pnlAcciones.Location = new Point(0, 771);
        pnlAcciones.Margin = new Padding(3, 4, 3, 4);
        pnlAcciones.Name = "pnlAcciones";
        pnlAcciones.Size = new Size(1211, 56);
        pnlAcciones.TabIndex = 4;
        // 
        // btnLimpiar
        // 
        btnLimpiar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnLimpiar.BackColor = Color.FromArgb(224, 247, 250);
        btnLimpiar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnLimpiar.ForeColor = Color.Black;
        btnLimpiar.Location = new Point(891, 9);
        btnLimpiar.Margin = new Padding(3, 4, 3, 4);
        btnLimpiar.Name = "btnLimpiar";
        btnLimpiar.Size = new Size(143, 37);
        btnLimpiar.TabIndex = 0;
        btnLimpiar.Text = "Limpiar Campos";
        btnLimpiar.UseVisualStyleBackColor = false;
        btnLimpiar.Click += BtnLimpiar_Click;
        // 
        // btnProcesar
        // 
        btnProcesar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnProcesar.BackColor = Color.FromArgb(232, 245, 233);
        btnProcesar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnProcesar.ForeColor = Color.Black;
        btnProcesar.Location = new Point(1042, 9);
        btnProcesar.Margin = new Padding(3, 4, 3, 4);
        btnProcesar.Name = "btnProcesar";
        btnProcesar.Size = new Size(160, 37);
        btnProcesar.TabIndex = 1;
        btnProcesar.Text = "Guardar Entrada";
        btnProcesar.UseVisualStyleBackColor = false;
        btnProcesar.Click += BtnProcesar_Click;
        // 
        // FrmEntradas
        // 
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = SystemColors.Control;
        ClientSize = new Size(1211, 827);
        Controls.Add(pnlDetalleContainer);
        Controls.Add(pnlAcciones);
        Controls.Add(pnlGeneracionContainer);
        Controls.Add(pnlCabeceraContainer);
        Controls.Add(pnlTop);
        Margin = new Padding(3, 4, 3, 4);
        Name = "FrmEntradas";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Recepción y Entrada de Activos";
        Load += FrmEntradas_Load;
        ((System.ComponentModel.ISupportInitialize)errorProvider).EndInit();
        pnlTop.ResumeLayout(false);
        pnlCabeceraContainer.ResumeLayout(false);
        grpCabecera.ResumeLayout(false);
        grpCabecera.PerformLayout();
        pnlGeneracionContainer.ResumeLayout(false);
        grpGeneracion.ResumeLayout(false);
        grpGeneracion.PerformLayout();
        pnlDetalleContainer.ResumeLayout(false);
        grpDetalle.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dgvActivosFisicos).EndInit();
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
    private Label lblTipoDoc;
    private ComboBox cmbTipoDoc;
    private Label lblNoDoc;
    private TextBox txtNoDoc;
    private Label lblObservacion;
    private TextBox txtObservacion;
    private Panel pnlGeneracionContainer;
    private GroupBox grpGeneracion;
    private Label lblActivo;
    private ComboBox cmbActivo;
    private Label lblCantidad;
    private TextBox txtCantidad;
    private Button btnGenerar;
    private Panel pnlDetalleContainer;
    private GroupBox grpDetalle;
    private DataGridView dgvActivosFisicos;
    private Panel pnlDetalleFooter;
    private Label lblTotalActivos;
    private Button btnQuitar;
    private Panel pnlAcciones;
    private Button btnProcesar;
    private Button btnLimpiar;
}
