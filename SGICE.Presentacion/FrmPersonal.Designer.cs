namespace SGICE.Presentacion;

partial class FrmPersonal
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
        pnlFiltro = new Panel();
        txtBuscar = new TextBox();
        btnBuscar = new Button();
        pnlDatosContainer = new Panel();
        grpDatos = new GroupBox();
        lblCodigo = new Label();
        txtCodigo = new TextBox();
        lblNombre = new Label();
        txtNombre = new TextBox();
        lblApellido = new Label();
        txtApellido = new TextBox();
        lblCedula = new Label();
        txtCedula = new TextBox();
        lblTelefono = new Label();
        txtTelefono = new TextBox();
        lblCorreo = new Label();
        txtCorreo = new TextBox();
        lblPuesto = new Label();
        cmbPuesto = new ComboBox();
        pnlAcciones = new Panel();
        btnNuevo = new Button();
        btnGuardar = new Button();
        btnCancelar = new Button();
        pnlListaContainer = new Panel();
        grpLista = new GroupBox();
        dgvPersonal = new DataGridView();
        ((System.ComponentModel.ISupportInitialize)errorProvider).BeginInit();
        pnlTop.SuspendLayout();
        pnlFiltro.SuspendLayout();
        pnlDatosContainer.SuspendLayout();
        grpDatos.SuspendLayout();
        pnlAcciones.SuspendLayout();
        pnlListaContainer.SuspendLayout();
        grpLista.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvPersonal).BeginInit();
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
        pnlTop.Size = new Size(1143, 43);
        pnlTop.TabIndex = 0;
        // 
        // lblTitulo
        // 
        lblTitulo.Dock = DockStyle.Fill;
        lblTitulo.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblTitulo.ForeColor = Color.Black;
        lblTitulo.Location = new Point(0, 0);
        lblTitulo.Name = "lblTitulo";
        lblTitulo.Size = new Size(1143, 43);
        lblTitulo.TabIndex = 0;
        lblTitulo.Text = "REGISTRO DE PERSONAL ESCOLAR";
        lblTitulo.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // pnlFiltro
        // 
        pnlFiltro.BackColor = SystemColors.Control;
        pnlFiltro.Controls.Add(txtBuscar);
        pnlFiltro.Controls.Add(btnBuscar);
        pnlFiltro.Dock = DockStyle.Top;
        pnlFiltro.Location = new Point(0, 43);
        pnlFiltro.Margin = new Padding(3, 4, 3, 4);
        pnlFiltro.Name = "pnlFiltro";
        pnlFiltro.Padding = new Padding(9, 8, 9, 5);
        pnlFiltro.Size = new Size(1143, 48);
        pnlFiltro.TabIndex = 1;
        // 
        // txtBuscar
        // 
        txtBuscar.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        txtBuscar.BackColor = SystemColors.Window;
        txtBuscar.BorderStyle = BorderStyle.FixedSingle;
        txtBuscar.Font = new Font("Segoe UI", 9F);
        txtBuscar.Location = new Point(9, 9);
        txtBuscar.Margin = new Padding(3, 4, 3, 4);
        txtBuscar.Name = "txtBuscar";
        txtBuscar.PlaceholderText = "Buscar...";
        txtBuscar.Size = new Size(1083, 27);
        txtBuscar.TabIndex = 0;
        txtBuscar.TextChanged += TxtBuscar_TextChanged;
        // 
        // btnBuscar
        // 
        btnBuscar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnBuscar.BackColor = SystemColors.Control;
        btnBuscar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnBuscar.ForeColor = Color.Black;
        btnBuscar.Location = new Point(1099, 8);
        btnBuscar.Margin = new Padding(3, 4, 3, 4);
        btnBuscar.Name = "btnBuscar";
        btnBuscar.Size = new Size(34, 32);
        btnBuscar.TabIndex = 1;
        btnBuscar.Text = "🔍";
        btnBuscar.UseVisualStyleBackColor = true;
        btnBuscar.Click += BtnBuscar_Click;
        // 
        // pnlDatosContainer
        // 
        pnlDatosContainer.BackColor = SystemColors.Control;
        pnlDatosContainer.Controls.Add(grpDatos);
        pnlDatosContainer.Dock = DockStyle.Top;
        pnlDatosContainer.Location = new Point(0, 91);
        pnlDatosContainer.Margin = new Padding(3, 4, 3, 4);
        pnlDatosContainer.Name = "pnlDatosContainer";
        pnlDatosContainer.Padding = new Padding(9, 3, 9, 3);
        pnlDatosContainer.Size = new Size(1143, 131);
        pnlDatosContainer.TabIndex = 2;
        // 
        // grpDatos
        // 
        grpDatos.BackColor = SystemColors.Control;
        grpDatos.Controls.Add(lblCodigo);
        grpDatos.Controls.Add(txtCodigo);
        grpDatos.Controls.Add(lblNombre);
        grpDatos.Controls.Add(txtNombre);
        grpDatos.Controls.Add(lblApellido);
        grpDatos.Controls.Add(txtApellido);
        grpDatos.Controls.Add(lblCedula);
        grpDatos.Controls.Add(txtCedula);
        grpDatos.Controls.Add(lblTelefono);
        grpDatos.Controls.Add(txtTelefono);
        grpDatos.Controls.Add(lblCorreo);
        grpDatos.Controls.Add(txtCorreo);
        grpDatos.Controls.Add(lblPuesto);
        grpDatos.Controls.Add(cmbPuesto);
        grpDatos.Dock = DockStyle.Fill;
        grpDatos.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        grpDatos.ForeColor = Color.Black;
        grpDatos.Location = new Point(9, 3);
        grpDatos.Margin = new Padding(3, 4, 3, 4);
        grpDatos.Name = "grpDatos";
        grpDatos.Padding = new Padding(3, 4, 3, 4);
        grpDatos.Size = new Size(1125, 125);
        grpDatos.TabIndex = 0;
        grpDatos.TabStop = false;
        grpDatos.Text = "Datos del Personal";
        // 
        // lblCodigo
        // 
        lblCodigo.AutoSize = true;
        lblCodigo.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblCodigo.ForeColor = Color.Black;
        lblCodigo.Location = new Point(14, 35);
        lblCodigo.Name = "lblCodigo";
        lblCodigo.Size = new Size(62, 20);
        lblCodigo.TabIndex = 0;
        lblCodigo.Text = "Código:";
        // 
        // txtCodigo
        // 
        txtCodigo.BackColor = SystemColors.Window;
        txtCodigo.BorderStyle = BorderStyle.FixedSingle;
        txtCodigo.Font = new Font("Segoe UI", 9F);
        txtCodigo.Location = new Point(91, 31);
        txtCodigo.Margin = new Padding(3, 4, 3, 4);
        txtCodigo.Name = "txtCodigo";
        txtCodigo.PlaceholderText = "EMP-001";
        txtCodigo.Size = new Size(125, 27);
        txtCodigo.TabIndex = 1;
        // 
        // lblNombre
        // 
        lblNombre.AutoSize = true;
        lblNombre.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblNombre.ForeColor = Color.Black;
        lblNombre.Location = new Point(233, 35);
        lblNombre.Name = "lblNombre";
        lblNombre.Size = new Size(71, 20);
        lblNombre.TabIndex = 2;
        lblNombre.Text = "Nombre:";
        // 
        // txtNombre
        // 
        txtNombre.BackColor = SystemColors.Window;
        txtNombre.BorderStyle = BorderStyle.FixedSingle;
        txtNombre.Font = new Font("Segoe UI", 9F);
        txtNombre.Location = new Point(305, 31);
        txtNombre.Margin = new Padding(3, 4, 3, 4);
        txtNombre.Name = "txtNombre";
        txtNombre.Size = new Size(217, 27);
        txtNombre.TabIndex = 3;
        // 
        // lblApellido
        // 
        lblApellido.AutoSize = true;
        lblApellido.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblApellido.ForeColor = Color.Black;
        lblApellido.Location = new Point(537, 35);
        lblApellido.Name = "lblApellido";
        lblApellido.Size = new Size(71, 20);
        lblApellido.TabIndex = 4;
        lblApellido.Text = "Apellido:";
        // 
        // txtApellido
        // 
        txtApellido.BackColor = SystemColors.Window;
        txtApellido.BorderStyle = BorderStyle.FixedSingle;
        txtApellido.Font = new Font("Segoe UI", 9F);
        txtApellido.Location = new Point(609, 31);
        txtApellido.Margin = new Padding(3, 4, 3, 4);
        txtApellido.Name = "txtApellido";
        txtApellido.Size = new Size(217, 27);
        txtApellido.TabIndex = 5;
        // 
        // lblCedula
        // 
        lblCedula.AutoSize = true;
        lblCedula.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblCedula.ForeColor = Color.Black;
        lblCedula.Location = new Point(841, 35);
        lblCedula.Name = "lblCedula";
        lblCedula.Size = new Size(60, 20);
        lblCedula.TabIndex = 6;
        lblCedula.Text = "Cédula:";
        // 
        // txtCedula
        // 
        txtCedula.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        txtCedula.BackColor = SystemColors.Window;
        txtCedula.BorderStyle = BorderStyle.FixedSingle;
        txtCedula.Font = new Font("Segoe UI", 9F);
        txtCedula.Location = new Point(904, 31);
        txtCedula.Margin = new Padding(3, 4, 3, 4);
        txtCedula.Name = "txtCedula";
        txtCedula.PlaceholderText = "001-0000000-0";
        txtCedula.Size = new Size(204, 27);
        txtCedula.TabIndex = 7;
        txtCedula.TextChanged += txtCedula_TextChanged;
        // 
        // lblTelefono
        // 
        lblTelefono.AutoSize = true;
        lblTelefono.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblTelefono.ForeColor = Color.Black;
        lblTelefono.Location = new Point(14, 77);
        lblTelefono.Name = "lblTelefono";
        lblTelefono.Size = new Size(74, 20);
        lblTelefono.TabIndex = 8;
        lblTelefono.Text = "Teléfono:";
        // 
        // txtTelefono
        // 
        txtTelefono.BackColor = SystemColors.Window;
        txtTelefono.BorderStyle = BorderStyle.FixedSingle;
        txtTelefono.Font = new Font("Segoe UI", 9F);
        txtTelefono.Location = new Point(91, 73);
        txtTelefono.Margin = new Padding(3, 4, 3, 4);
        txtTelefono.Name = "txtTelefono";
        txtTelefono.PlaceholderText = "809-555-0100";
        txtTelefono.Size = new Size(205, 27);
        txtTelefono.TabIndex = 9;
        // 
        // lblCorreo
        // 
        lblCorreo.AutoSize = true;
        lblCorreo.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblCorreo.ForeColor = Color.Black;
        lblCorreo.Location = new Point(315, 77);
        lblCorreo.Name = "lblCorreo";
        lblCorreo.Size = new Size(60, 20);
        lblCorreo.TabIndex = 10;
        lblCorreo.Text = "Correo:";
        // 
        // txtCorreo
        // 
        txtCorreo.BackColor = SystemColors.Window;
        txtCorreo.BorderStyle = BorderStyle.FixedSingle;
        txtCorreo.Font = new Font("Segoe UI", 9F);
        txtCorreo.Location = new Point(378, 73);
        txtCorreo.Margin = new Padding(3, 4, 3, 4);
        txtCorreo.Name = "txtCorreo";
        txtCorreo.PlaceholderText = "docente@escuela.edu.do";
        txtCorreo.Size = new Size(343, 27);
        txtCorreo.TabIndex = 11;
        // 
        // lblPuesto
        // 
        lblPuesto.AutoSize = true;
        lblPuesto.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblPuesto.ForeColor = Color.Black;
        lblPuesto.Location = new Point(738, 77);
        lblPuesto.Name = "lblPuesto";
        lblPuesto.Size = new Size(61, 20);
        lblPuesto.TabIndex = 12;
        lblPuesto.Text = "Puesto:";
        // 
        // cmbPuesto
        // 
        cmbPuesto.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        cmbPuesto.BackColor = SystemColors.Window;
        cmbPuesto.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbPuesto.Font = new Font("Segoe UI", 9F);
        cmbPuesto.FormattingEnabled = true;
        cmbPuesto.Location = new Point(801, 73);
        cmbPuesto.Margin = new Padding(3, 4, 3, 4);
        cmbPuesto.Name = "cmbPuesto";
        cmbPuesto.Size = new Size(307, 28);
        cmbPuesto.TabIndex = 13;
        // 
        // pnlAcciones
        // 
        pnlAcciones.BackColor = SystemColors.Control;
        pnlAcciones.Controls.Add(btnNuevo);
        pnlAcciones.Controls.Add(btnGuardar);
        pnlAcciones.Controls.Add(btnCancelar);
        pnlAcciones.Dock = DockStyle.Top;
        pnlAcciones.Location = new Point(0, 222);
        pnlAcciones.Margin = new Padding(3, 4, 3, 4);
        pnlAcciones.Name = "pnlAcciones";
        pnlAcciones.Size = new Size(1143, 51);
        pnlAcciones.TabIndex = 3;
        // 
        // btnNuevo
        // 
        btnNuevo.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnNuevo.BackColor = Color.FromArgb(224, 247, 250);
        btnNuevo.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnNuevo.ForeColor = Color.Black;
        btnNuevo.Location = new Point(760, 7);
        btnNuevo.Margin = new Padding(3, 4, 3, 4);
        btnNuevo.Name = "btnNuevo";
        btnNuevo.Size = new Size(120, 37);
        btnNuevo.TabIndex = 0;
        btnNuevo.Text = "Nuevo";
        btnNuevo.UseVisualStyleBackColor = false;
        btnNuevo.Click += BtnNuevo_Click;
        // 
        // btnGuardar
        // 
        btnGuardar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnGuardar.BackColor = Color.FromArgb(232, 245, 233);
        btnGuardar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnGuardar.ForeColor = Color.Black;
        btnGuardar.Location = new Point(887, 7);
        btnGuardar.Margin = new Padding(3, 4, 3, 4);
        btnGuardar.Name = "btnGuardar";
        btnGuardar.Size = new Size(120, 37);
        btnGuardar.TabIndex = 1;
        btnGuardar.Text = "Guardar";
        btnGuardar.UseVisualStyleBackColor = false;
        btnGuardar.Click += BtnGuardar_Click;
        // 
        // btnCancelar
        // 
        btnCancelar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnCancelar.BackColor = Color.FromArgb(255, 235, 238);
        btnCancelar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnCancelar.ForeColor = Color.Black;
        btnCancelar.Location = new Point(1014, 7);
        btnCancelar.Margin = new Padding(3, 4, 3, 4);
        btnCancelar.Name = "btnCancelar";
        btnCancelar.Size = new Size(120, 37);
        btnCancelar.TabIndex = 2;
        btnCancelar.Text = "Cancelar";
        btnCancelar.UseVisualStyleBackColor = false;
        btnCancelar.Click += BtnCancelar_Click;
        // 
        // pnlListaContainer
        // 
        pnlListaContainer.BackColor = SystemColors.Control;
        pnlListaContainer.Controls.Add(grpLista);
        pnlListaContainer.Dock = DockStyle.Fill;
        pnlListaContainer.Location = new Point(0, 273);
        pnlListaContainer.Margin = new Padding(3, 4, 3, 4);
        pnlListaContainer.Name = "pnlListaContainer";
        pnlListaContainer.Padding = new Padding(9, 3, 9, 11);
        pnlListaContainer.Size = new Size(1143, 527);
        pnlListaContainer.TabIndex = 4;
        // 
        // grpLista
        // 
        grpLista.BackColor = SystemColors.Control;
        grpLista.Controls.Add(dgvPersonal);
        grpLista.Dock = DockStyle.Fill;
        grpLista.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        grpLista.ForeColor = Color.Black;
        grpLista.Location = new Point(9, 3);
        grpLista.Margin = new Padding(3, 4, 3, 4);
        grpLista.Name = "grpLista";
        grpLista.Padding = new Padding(9, 11, 9, 11);
        grpLista.Size = new Size(1125, 513);
        grpLista.TabIndex = 0;
        grpLista.TabStop = false;
        grpLista.Text = "Lista de Personal Escolar";
        // 
        // dgvPersonal
        // 
        dgvPersonal.AllowUserToAddRows = false;
        dgvPersonal.AllowUserToDeleteRows = false;
        dgvPersonal.AllowUserToResizeRows = false;
        dgvPersonal.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvPersonal.BackgroundColor = Color.White;
        dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle1.BackColor = SystemColors.Control;
        dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        dataGridViewCellStyle1.ForeColor = Color.Black;
        dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
        dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
        dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
        dgvPersonal.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
        dgvPersonal.ColumnHeadersHeight = 26;
        dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle2.BackColor = SystemColors.Window;
        dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F);
        dataGridViewCellStyle2.ForeColor = Color.Black;
        dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
        dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
        dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
        dgvPersonal.DefaultCellStyle = dataGridViewCellStyle2;
        dgvPersonal.Dock = DockStyle.Fill;
        dgvPersonal.Location = new Point(9, 31);
        dgvPersonal.Margin = new Padding(3, 4, 3, 4);
        dgvPersonal.MultiSelect = false;
        dgvPersonal.Name = "dgvPersonal";
        dgvPersonal.ReadOnly = true;
        dgvPersonal.RowHeadersWidth = 25;
        dgvPersonal.RowTemplate.Height = 24;
        dgvPersonal.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvPersonal.Size = new Size(1107, 471);
        dgvPersonal.TabIndex = 0;
        dgvPersonal.SelectionChanged += DgvPersonal_SelectionChanged;
        // 
        // FrmPersonal
        // 
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = SystemColors.Control;
        ClientSize = new Size(1143, 800);
        Controls.Add(pnlListaContainer);
        Controls.Add(pnlAcciones);
        Controls.Add(pnlDatosContainer);
        Controls.Add(pnlFiltro);
        Controls.Add(pnlTop);
        Margin = new Padding(3, 4, 3, 4);
        Name = "FrmPersonal";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Gestión de Personal Escolar";
        Load += FrmPersonal_Load;
        ((System.ComponentModel.ISupportInitialize)errorProvider).EndInit();
        pnlTop.ResumeLayout(false);
        pnlFiltro.ResumeLayout(false);
        pnlFiltro.PerformLayout();
        pnlDatosContainer.ResumeLayout(false);
        grpDatos.ResumeLayout(false);
        grpDatos.PerformLayout();
        pnlAcciones.ResumeLayout(false);
        pnlListaContainer.ResumeLayout(false);
        grpLista.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dgvPersonal).EndInit();
        ResumeLayout(false);
    }

    #endregion

    private ErrorProvider errorProvider;
    private Panel pnlTop;
    private Label lblTitulo;
    private Panel pnlFiltro;
    private TextBox txtBuscar;
    private Button btnBuscar;
    private Panel pnlDatosContainer;
    private GroupBox grpDatos;
    private Label lblCodigo;
    private TextBox txtCodigo;
    private Label lblNombre;
    private TextBox txtNombre;
    private Label lblApellido;
    private TextBox txtApellido;
    private Label lblCedula;
    private TextBox txtCedula;
    private Label lblTelefono;
    private TextBox txtTelefono;
    private Label lblCorreo;
    private TextBox txtCorreo;
    private Label lblPuesto;
    private ComboBox cmbPuesto;
    private Panel pnlAcciones;
    private Button btnNuevo;
    private Button btnGuardar;
    private Button btnCancelar;
    private Panel pnlListaContainer;
    private GroupBox grpLista;
    private DataGridView dgvPersonal;
}
