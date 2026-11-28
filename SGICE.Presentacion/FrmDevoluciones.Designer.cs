namespace SGICE.Presentacion;

partial class FrmDevoluciones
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
        btnBuscarPrestamos = new Button();
        lblPrestamo = new Label();
        cmbPrestamo = new ComboBox();
        lblFechaDevolucion = new Label();
        dtpFechaDevolucion = new DateTimePicker();
        lblPendientesInfo = new Label();
        lblObservacionGeneral = new Label();
        txtObservacionGeneral = new TextBox();
        pnlActivoContainer = new Panel();
        grpActivo = new GroupBox();
        lblActivo = new Label();
        cmbActivosPrestamo = new ComboBox();
        lblEstadoDevolucion = new Label();
        cmbEstadoDevolucion = new ComboBox();
        lblObservacionItem = new Label();
        txtObservacionItem = new TextBox();
        btnAgregar = new Button();
        btnAgregarTodos = new Button();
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
        lblTitulo.Text = "DEVOLUCIÓN DE ACTIVOS PRESTADOS";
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
        pnlCabeceraContainer.Size = new Size(1060, 146);
        pnlCabeceraContainer.TabIndex = 1;
        // 
        // grpCabecera
        // 
        grpCabecera.BackColor = SystemColors.Control;
        grpCabecera.Controls.Add(lblSolicitante);
        grpCabecera.Controls.Add(cmbSolicitante);
        grpCabecera.Controls.Add(btnBuscarPrestamos);
        grpCabecera.Controls.Add(lblPrestamo);
        grpCabecera.Controls.Add(cmbPrestamo);
        grpCabecera.Controls.Add(lblFechaDevolucion);
        grpCabecera.Controls.Add(dtpFechaDevolucion);
        grpCabecera.Controls.Add(lblPendientesInfo);
        grpCabecera.Controls.Add(lblObservacionGeneral);
        grpCabecera.Controls.Add(txtObservacionGeneral);
        grpCabecera.Dock = DockStyle.Fill;
        grpCabecera.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        grpCabecera.ForeColor = Color.Black;
        grpCabecera.Location = new Point(8, 6);
        grpCabecera.Name = "grpCabecera";
        grpCabecera.Size = new Size(1044, 138);
        grpCabecera.TabIndex = 0;
        grpCabecera.TabStop = false;
        grpCabecera.Text = "Préstamo Pendiente y Datos Generales de la Devolución";
        // 
        // lblSolicitante
        // 
        lblSolicitante.AutoSize = true;
        lblSolicitante.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblSolicitante.ForeColor = Color.Black;
        lblSolicitante.Location = new Point(12, 26);
        lblSolicitante.Name = "lblSolicitante";
        lblSolicitante.Size = new Size(74, 15);
        lblSolicitante.TabIndex = 0;
        lblSolicitante.Text = "Solicitante:";
        // 
        // cmbSolicitante
        // 
        cmbSolicitante.BackColor = SystemColors.Window;
        cmbSolicitante.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbSolicitante.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
        cmbSolicitante.FormattingEnabled = true;
        cmbSolicitante.Location = new Point(130, 23);
        cmbSolicitante.Name = "cmbSolicitante";
        cmbSolicitante.Size = new Size(270, 23);
        cmbSolicitante.TabIndex = 1;
        // 
        // btnBuscarPrestamos
        // 
        btnBuscarPrestamos.BackColor = Color.FromArgb(224, 247, 250);
        btnBuscarPrestamos.FlatStyle = FlatStyle.Standard;
        btnBuscarPrestamos.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnBuscarPrestamos.ForeColor = Color.Black;
        btnBuscarPrestamos.Location = new Point(406, 21);
        btnBuscarPrestamos.Name = "btnBuscarPrestamos";
        btnBuscarPrestamos.Size = new Size(95, 27);
        btnBuscarPrestamos.TabIndex = 2;
        btnBuscarPrestamos.Text = "Buscar";
        btnBuscarPrestamos.UseVisualStyleBackColor = false;
        btnBuscarPrestamos.Click += BtnBuscarPrestamos_Click;
        // 
        // lblPrestamo
        // 
        lblPrestamo.AutoSize = true;
        lblPrestamo.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblPrestamo.ForeColor = Color.Black;
        lblPrestamo.Location = new Point(516, 26);
        lblPrestamo.Name = "lblPrestamo";
        lblPrestamo.Size = new Size(65, 15);
        lblPrestamo.TabIndex = 3;
        lblPrestamo.Text = "Préstamo:";
        // 
        // cmbPrestamo
        // 
        cmbPrestamo.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        cmbPrestamo.BackColor = SystemColors.Window;
        cmbPrestamo.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbPrestamo.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
        cmbPrestamo.FormattingEnabled = true;
        cmbPrestamo.Location = new Point(587, 23);
        cmbPrestamo.Name = "cmbPrestamo";
        cmbPrestamo.Size = new Size(443, 23);
        cmbPrestamo.TabIndex = 4;
        cmbPrestamo.SelectedIndexChanged += CmbPrestamo_SelectedIndexChanged;
        // 
        // lblFechaDevolucion
        // 
        lblFechaDevolucion.AutoSize = true;
        lblFechaDevolucion.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblFechaDevolucion.ForeColor = Color.Black;
        lblFechaDevolucion.Location = new Point(12, 60);
        lblFechaDevolucion.Name = "lblFechaDevolucion";
        lblFechaDevolucion.Size = new Size(109, 15);
        lblFechaDevolucion.TabIndex = 5;
        lblFechaDevolucion.Text = "Fecha Devolución:";
        // 
        // dtpFechaDevolucion
        // 
        dtpFechaDevolucion.CustomFormat = "dd/MM/yyyy";
        dtpFechaDevolucion.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
        dtpFechaDevolucion.Format = DateTimePickerFormat.Custom;
        dtpFechaDevolucion.Location = new Point(130, 57);
        dtpFechaDevolucion.Name = "dtpFechaDevolucion";
        dtpFechaDevolucion.Size = new Size(135, 23);
        dtpFechaDevolucion.TabIndex = 6;
        // 
        // lblPendientesInfo
        // 
        lblPendientesInfo.AutoSize = true;
        lblPendientesInfo.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblPendientesInfo.ForeColor = Color.Black;
        lblPendientesInfo.Location = new Point(280, 60);
        lblPendientesInfo.Name = "lblPendientesInfo";
        lblPendientesInfo.Size = new Size(161, 15);
        lblPendientesInfo.TabIndex = 7;
        lblPendientesInfo.Text = "Pendientes por devolver: 0";
        // 
        // lblObservacionGeneral
        // 
        lblObservacionGeneral.AutoSize = true;
        lblObservacionGeneral.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblObservacionGeneral.ForeColor = Color.Black;
        lblObservacionGeneral.Location = new Point(12, 92);
        lblObservacionGeneral.Name = "lblObservacionGeneral";
        lblObservacionGeneral.Size = new Size(108, 15);
        lblObservacionGeneral.TabIndex = 8;
        lblObservacionGeneral.Text = "Obs. Generales:";
        // 
        // txtObservacionGeneral
        // 
        txtObservacionGeneral.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        txtObservacionGeneral.BackColor = SystemColors.Window;
        txtObservacionGeneral.BorderStyle = BorderStyle.FixedSingle;
        txtObservacionGeneral.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
        txtObservacionGeneral.Location = new Point(130, 88);
        txtObservacionGeneral.Multiline = true;
        txtObservacionGeneral.Name = "txtObservacionGeneral";
        txtObservacionGeneral.PlaceholderText = "Observaciones generales de la devolución...";
        txtObservacionGeneral.Size = new Size(900, 38);
        txtObservacionGeneral.TabIndex = 9;
        // 
        // pnlActivoContainer
        // 
        pnlActivoContainer.BackColor = SystemColors.Control;
        pnlActivoContainer.Controls.Add(grpActivo);
        pnlActivoContainer.Dock = DockStyle.Top;
        pnlActivoContainer.Location = new Point(0, 178);
        pnlActivoContainer.Name = "pnlActivoContainer";
        pnlActivoContainer.Padding = new Padding(8, 2, 8, 2);
        pnlActivoContainer.Size = new Size(1060, 96);
        pnlActivoContainer.TabIndex = 2;
        // 
        // grpActivo
        // 
        grpActivo.BackColor = SystemColors.Control;
        grpActivo.Controls.Add(lblActivo);
        grpActivo.Controls.Add(cmbActivosPrestamo);
        grpActivo.Controls.Add(lblEstadoDevolucion);
        grpActivo.Controls.Add(cmbEstadoDevolucion);
        grpActivo.Controls.Add(lblObservacionItem);
        grpActivo.Controls.Add(txtObservacionItem);
        grpActivo.Controls.Add(btnAgregar);
        grpActivo.Controls.Add(btnAgregarTodos);
        grpActivo.Dock = DockStyle.Fill;
        grpActivo.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        grpActivo.ForeColor = Color.Black;
        grpActivo.Location = new Point(8, 2);
        grpActivo.Name = "grpActivo";
        grpActivo.Size = new Size(1044, 92);
        grpActivo.TabIndex = 0;
        grpActivo.TabStop = false;
        grpActivo.Text = "Recepción de Activos del Préstamo";
        // 
        // lblActivo
        // 
        lblActivo.AutoSize = true;
        lblActivo.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblActivo.ForeColor = Color.Black;
        lblActivo.Location = new Point(12, 26);
        lblActivo.Name = "lblActivo";
        lblActivo.Size = new Size(108, 15);
        lblActivo.TabIndex = 0;
        lblActivo.Text = "Activo Prestado:";
        // 
        // cmbActivosPrestamo
        // 
        cmbActivosPrestamo.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        cmbActivosPrestamo.BackColor = SystemColors.Window;
        cmbActivosPrestamo.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbActivosPrestamo.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
        cmbActivosPrestamo.FormattingEnabled = true;
        cmbActivosPrestamo.Location = new Point(130, 23);
        cmbActivosPrestamo.Name = "cmbActivosPrestamo";
        cmbActivosPrestamo.Size = new Size(430, 23);
        cmbActivosPrestamo.TabIndex = 1;
        // 
        // lblEstadoDevolucion
        // 
        lblEstadoDevolucion.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        lblEstadoDevolucion.AutoSize = true;
        lblEstadoDevolucion.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblEstadoDevolucion.ForeColor = Color.Black;
        lblEstadoDevolucion.Location = new Point(575, 26);
        lblEstadoDevolucion.Name = "lblEstadoDevolucion";
        lblEstadoDevolucion.Size = new Size(109, 15);
        lblEstadoDevolucion.TabIndex = 2;
        lblEstadoDevolucion.Text = "Estado Recepción:";
        // 
        // cmbEstadoDevolucion
        // 
        cmbEstadoDevolucion.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        cmbEstadoDevolucion.BackColor = SystemColors.Window;
        cmbEstadoDevolucion.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbEstadoDevolucion.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
        cmbEstadoDevolucion.FormattingEnabled = true;
        cmbEstadoDevolucion.Location = new Point(690, 23);
        cmbEstadoDevolucion.Name = "cmbEstadoDevolucion";
        cmbEstadoDevolucion.Size = new Size(210, 23);
        cmbEstadoDevolucion.TabIndex = 3;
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
        // lblObservacionItem
        // 
        lblObservacionItem.AutoSize = true;
        lblObservacionItem.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblObservacionItem.ForeColor = Color.Black;
        lblObservacionItem.Location = new Point(12, 59);
        lblObservacionItem.Name = "lblObservacionItem";
        lblObservacionItem.Size = new Size(92, 15);
        lblObservacionItem.TabIndex = 5;
        lblObservacionItem.Text = "Obs. del Activo:";
        // 
        // txtObservacionItem
        // 
        txtObservacionItem.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        txtObservacionItem.BackColor = SystemColors.Window;
        txtObservacionItem.BorderStyle = BorderStyle.FixedSingle;
        txtObservacionItem.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
        txtObservacionItem.Location = new Point(130, 56);
        txtObservacionItem.Name = "txtObservacionItem";
        txtObservacionItem.PlaceholderText = "Detalle del estado físico o novedad al recibir el activo...";
        txtObservacionItem.Size = new Size(770, 23);
        txtObservacionItem.TabIndex = 6;
        // 
        // btnAgregarTodos
        // 
        btnAgregarTodos.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnAgregarTodos.BackColor = Color.FromArgb(224, 247, 250);
        btnAgregarTodos.FlatStyle = FlatStyle.Standard;
        btnAgregarTodos.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnAgregarTodos.ForeColor = Color.Black;
        btnAgregarTodos.Location = new Point(915, 53);
        btnAgregarTodos.Name = "btnAgregarTodos";
        btnAgregarTodos.Size = new Size(115, 28);
        btnAgregarTodos.TabIndex = 7;
        btnAgregarTodos.Text = "Agregar Todos";
        btnAgregarTodos.UseVisualStyleBackColor = false;
        btnAgregarTodos.Click += BtnAgregarTodos_Click;
        // 
        // pnlDetalleContainer
        // 
        pnlDetalleContainer.BackColor = SystemColors.Control;
        pnlDetalleContainer.Controls.Add(grpDetalle);
        pnlDetalleContainer.Dock = DockStyle.Fill;
        pnlDetalleContainer.Location = new Point(0, 274);
        pnlDetalleContainer.Name = "pnlDetalleContainer";
        pnlDetalleContainer.Padding = new Padding(8, 2, 8, 2);
        pnlDetalleContainer.Size = new Size(1060, 304);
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
        grpDetalle.Size = new Size(1044, 300);
        grpDetalle.TabIndex = 0;
        grpDetalle.TabStop = false;
        grpDetalle.Text = "Detalle de Activos a Devolver";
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
        dgvDetalle.Size = new Size(1028, 234);
        dgvDetalle.TabIndex = 0;
        // 
        // pnlDetalleFooter
        // 
        pnlDetalleFooter.BackColor = SystemColors.Control;
        pnlDetalleFooter.Controls.Add(lblTotalItems);
        pnlDetalleFooter.Controls.Add(btnQuitar);
        pnlDetalleFooter.Dock = DockStyle.Bottom;
        pnlDetalleFooter.Location = new Point(8, 256);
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
        lblTotalItems.Size = new Size(234, 15);
        lblTotalItems.TabIndex = 0;
        lblTotalItems.Text = "Activos a devolver en esta operación: 0";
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
        btnProcesar.Text = "Guardar Devolución";
        btnProcesar.UseVisualStyleBackColor = false;
        btnProcesar.Click += BtnProcesar_Click;
        // 
        // FrmDevoluciones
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
        Name = "FrmDevoluciones";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Devolución de Activos Prestados";
        Load += FrmDevoluciones_Load;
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
    private Button btnBuscarPrestamos;
    private Label lblPrestamo;
    private ComboBox cmbPrestamo;
    private Label lblFechaDevolucion;
    private DateTimePicker dtpFechaDevolucion;
    private Label lblPendientesInfo;
    private Label lblObservacionGeneral;
    private TextBox txtObservacionGeneral;
    private Panel pnlActivoContainer;
    private GroupBox grpActivo;
    private Label lblActivo;
    private ComboBox cmbActivosPrestamo;
    private Label lblEstadoDevolucion;
    private ComboBox cmbEstadoDevolucion;
    private Label lblObservacionItem;
    private TextBox txtObservacionItem;
    private Button btnAgregar;
    private Button btnAgregarTodos;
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
