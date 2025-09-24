namespace LucasHood09._09._25
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            dgvAlumnos = new DataGridView();
            label1 = new Label();
            txtNombre = new TextBox();
            btnBuscar = new Button();
            lblDNI = new Label();
            txtDNI = new TextBox();
            btnLimpiar = new Button();
            lblAgregar = new Label();
            txtAgregarNombre = new TextBox();
            txtAgregarDNI = new TextBox();
            txtAgregarApellido = new TextBox();
            btnAgregar = new Button();
            rdbActivo = new RadioButton();
            gpbFiltros = new GroupBox();
            rdbInactivos = new RadioButton();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            btnModificar = new Button();
            txtModificarApellido = new TextBox();
            txtModificarDNI = new TextBox();
            txtModificarNombre = new TextBox();
            lblModificar = new Label();
            ckbModificarActivo = new CheckBox();
            txtApellido = new TextBox();
            lblApellido = new Label();
            label9 = new Label();
            label10 = new Label();
            label11 = new Label();
            label12 = new Label();
            label13 = new Label();
            label14 = new Label();
            label15 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvAlumnos).BeginInit();
            gpbFiltros.SuspendLayout();
            SuspendLayout();
            // 
            // dgvAlumnos
            // 
            dgvAlumnos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvAlumnos.BackgroundColor = SystemColors.ActiveCaption;
            dgvAlumnos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvAlumnos.GridColor = SystemColors.Menu;
            dgvAlumnos.Location = new Point(171, 281);
            dgvAlumnos.Name = "dgvAlumnos";
            dgvAlumnos.ReadOnly = true;
            dgvAlumnos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvAlumnos.Size = new Size(598, 278);
            dgvAlumnos.TabIndex = 0;
            dgvAlumnos.CellClick += dgvAlumnos_CellClick;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(55, 86);
            label1.Name = "label1";
            label1.Size = new Size(110, 15);
            label1.TabIndex = 1;
            label1.Text = "Ingrese un nombre:";
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(171, 86);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(100, 23);
            txtNombre.TabIndex = 2;
            txtNombre.TextChanged += txtNombre_TextChanged;
            // 
            // btnBuscar
            // 
            btnBuscar.BackColor = SystemColors.ButtonHighlight;
            btnBuscar.Location = new Point(171, 207);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(75, 23);
            btnBuscar.TabIndex = 3;
            btnBuscar.Text = "Buscar";
            btnBuscar.UseVisualStyleBackColor = false;
            // 
            // lblDNI
            // 
            lblDNI.AutoSize = true;
            lblDNI.Location = new Point(55, 163);
            lblDNI.Name = "lblDNI";
            lblDNI.Size = new Size(88, 15);
            lblDNI.TabIndex = 4;
            lblDNI.Text = "Ingrese un DNI:";
            // 
            // txtDNI
            // 
            txtDNI.Location = new Point(171, 160);
            txtDNI.Name = "txtDNI";
            txtDNI.Size = new Size(100, 23);
            txtDNI.TabIndex = 5;
            txtDNI.TextChanged += txtDNI_TextChanged;
            // 
            // btnLimpiar
            // 
            btnLimpiar.BackColor = SystemColors.ButtonHighlight;
            btnLimpiar.Font = new Font("Yu Gothic UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLimpiar.Location = new Point(426, 233);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(107, 42);
            btnLimpiar.TabIndex = 6;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = false;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // lblAgregar
            // 
            lblAgregar.AutoSize = true;
            lblAgregar.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAgregar.Location = new Point(426, 34);
            lblAgregar.Name = "lblAgregar";
            lblAgregar.Size = new Size(107, 32);
            lblAgregar.TabIndex = 7;
            lblAgregar.Text = "Agregar";
            // 
            // txtAgregarNombre
            // 
            txtAgregarNombre.Location = new Point(366, 85);
            txtAgregarNombre.Name = "txtAgregarNombre";
            txtAgregarNombre.PlaceholderText = "Nombre";
            txtAgregarNombre.Size = new Size(100, 23);
            txtAgregarNombre.TabIndex = 8;
            // 
            // txtAgregarDNI
            // 
            txtAgregarDNI.Location = new Point(366, 122);
            txtAgregarDNI.Name = "txtAgregarDNI";
            txtAgregarDNI.PlaceholderText = "DNI";
            txtAgregarDNI.Size = new Size(100, 23);
            txtAgregarDNI.TabIndex = 9;
            // 
            // txtAgregarApellido
            // 
            txtAgregarApellido.Location = new Point(483, 85);
            txtAgregarApellido.Name = "txtAgregarApellido";
            txtAgregarApellido.PlaceholderText = "Apellido";
            txtAgregarApellido.Size = new Size(100, 23);
            txtAgregarApellido.TabIndex = 10;
            // 
            // btnAgregar
            // 
            btnAgregar.BackColor = SystemColors.ButtonHighlight;
            btnAgregar.Location = new Point(448, 170);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(75, 23);
            btnAgregar.TabIndex = 14;
            btnAgregar.Text = "Agregar";
            btnAgregar.UseVisualStyleBackColor = false;
            btnAgregar.Click += btnAgregar_Click;
            // 
            // rdbActivo
            // 
            rdbActivo.AutoSize = true;
            rdbActivo.Checked = true;
            rdbActivo.Location = new Point(6, 20);
            rdbActivo.Name = "rdbActivo";
            rdbActivo.Size = new Size(64, 19);
            rdbActivo.TabIndex = 17;
            rdbActivo.TabStop = true;
            rdbActivo.Text = "Activos";
            rdbActivo.UseVisualStyleBackColor = true;
            // 
            // gpbFiltros
            // 
            gpbFiltros.BackColor = SystemColors.ControlLightLight;
            gpbFiltros.Controls.Add(rdbInactivos);
            gpbFiltros.Controls.Add(rdbActivo);
            gpbFiltros.Location = new Point(55, 191);
            gpbFiltros.Name = "gpbFiltros";
            gpbFiltros.Size = new Size(100, 61);
            gpbFiltros.TabIndex = 18;
            gpbFiltros.TabStop = false;
            gpbFiltros.Text = "Filtrar por";
            // 
            // rdbInactivos
            // 
            rdbInactivos.AutoSize = true;
            rdbInactivos.Location = new Point(6, 42);
            rdbInactivos.Name = "rdbInactivos";
            rdbInactivos.Size = new Size(72, 19);
            rdbInactivos.TabIndex = 18;
            rdbInactivos.TabStop = true;
            rdbInactivos.Text = "Inactivos";
            rdbInactivos.UseVisualStyleBackColor = true;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(133, 34);
            label5.Name = "label5";
            label5.Size = new Size(90, 32);
            label5.TabIndex = 19;
            label5.Text = "Buscar";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 27.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(610, 116);
            label6.Name = "label6";
            label6.Size = new Size(34, 50);
            label6.TabIndex = 22;
            label6.Text = "|";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 27.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.Location = new Point(610, 143);
            label7.Name = "label7";
            label7.Size = new Size(34, 50);
            label7.TabIndex = 21;
            label7.Text = "|";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 27.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.Location = new Point(610, 174);
            label8.Name = "label8";
            label8.Size = new Size(34, 50);
            label8.TabIndex = 20;
            label8.Text = "|";
            // 
            // btnModificar
            // 
            btnModificar.BackColor = SystemColors.ButtonHighlight;
            btnModificar.Location = new Point(751, 170);
            btnModificar.Name = "btnModificar";
            btnModificar.Size = new Size(75, 23);
            btnModificar.TabIndex = 27;
            btnModificar.Text = "Modificar";
            btnModificar.UseVisualStyleBackColor = false;
            btnModificar.Click += btnModificar_Click;
            // 
            // txtModificarApellido
            // 
            txtModificarApellido.Location = new Point(786, 85);
            txtModificarApellido.Name = "txtModificarApellido";
            txtModificarApellido.PlaceholderText = "Apellido";
            txtModificarApellido.Size = new Size(100, 23);
            txtModificarApellido.TabIndex = 26;
            // 
            // txtModificarDNI
            // 
            txtModificarDNI.Location = new Point(669, 122);
            txtModificarDNI.Name = "txtModificarDNI";
            txtModificarDNI.PlaceholderText = "DNI";
            txtModificarDNI.Size = new Size(100, 23);
            txtModificarDNI.TabIndex = 25;
            // 
            // txtModificarNombre
            // 
            txtModificarNombre.Location = new Point(669, 85);
            txtModificarNombre.Name = "txtModificarNombre";
            txtModificarNombre.PlaceholderText = "Nombre";
            txtModificarNombre.Size = new Size(100, 23);
            txtModificarNombre.TabIndex = 24;
            // 
            // lblModificar
            // 
            lblModificar.AutoSize = true;
            lblModificar.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblModificar.Location = new Point(721, 34);
            lblModificar.Name = "lblModificar";
            lblModificar.Size = new Size(125, 32);
            lblModificar.TabIndex = 23;
            lblModificar.Text = "Modificar";
            // 
            // ckbModificarActivo
            // 
            ckbModificarActivo.AutoSize = true;
            ckbModificarActivo.Location = new Point(786, 126);
            ckbModificarActivo.Name = "ckbModificarActivo";
            ckbModificarActivo.Size = new Size(60, 19);
            ckbModificarActivo.TabIndex = 28;
            ckbModificarActivo.Text = "Activo";
            ckbModificarActivo.UseVisualStyleBackColor = true;
            // 
            // txtApellido
            // 
            txtApellido.Location = new Point(171, 123);
            txtApellido.Name = "txtApellido";
            txtApellido.Size = new Size(100, 23);
            txtApellido.TabIndex = 30;
            txtApellido.TextChanged += txtApellido_TextChanged;
            // 
            // lblApellido
            // 
            lblApellido.AutoSize = true;
            lblApellido.Location = new Point(55, 126);
            lblApellido.Name = "lblApellido";
            lblApellido.Size = new Size(112, 15);
            lblApellido.TabIndex = 29;
            lblApellido.Text = "Ingrese un Apellido:";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 27.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label9.Location = new Point(610, 51);
            label9.Name = "label9";
            label9.Size = new Size(34, 50);
            label9.TabIndex = 32;
            label9.Text = "|";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 27.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label10.Location = new Point(610, 78);
            label10.Name = "label10";
            label10.Size = new Size(34, 50);
            label10.TabIndex = 31;
            label10.Text = "|";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Segoe UI", 27.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label11.Location = new Point(299, 51);
            label11.Name = "label11";
            label11.Size = new Size(34, 50);
            label11.TabIndex = 37;
            label11.Text = "|";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Segoe UI", 27.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label12.Location = new Point(299, 78);
            label12.Name = "label12";
            label12.Size = new Size(34, 50);
            label12.TabIndex = 36;
            label12.Text = "|";
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Font = new Font("Segoe UI", 27.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label13.Location = new Point(299, 116);
            label13.Name = "label13";
            label13.Size = new Size(34, 50);
            label13.TabIndex = 35;
            label13.Text = "|";
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Font = new Font("Segoe UI", 27.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label14.Location = new Point(299, 143);
            label14.Name = "label14";
            label14.Size = new Size(34, 50);
            label14.TabIndex = 34;
            label14.Text = "|";
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.Font = new Font("Segoe UI", 27.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label15.Location = new Point(299, 174);
            label15.Name = "label15";
            label15.Size = new Size(34, 50);
            label15.TabIndex = 33;
            label15.Text = "|";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LightBlue;
            ClientSize = new Size(941, 585);
            Controls.Add(label11);
            Controls.Add(label12);
            Controls.Add(label13);
            Controls.Add(label14);
            Controls.Add(label15);
            Controls.Add(label9);
            Controls.Add(label10);
            Controls.Add(txtApellido);
            Controls.Add(lblApellido);
            Controls.Add(ckbModificarActivo);
            Controls.Add(btnModificar);
            Controls.Add(txtModificarApellido);
            Controls.Add(txtModificarDNI);
            Controls.Add(txtModificarNombre);
            Controls.Add(lblModificar);
            Controls.Add(label6);
            Controls.Add(label7);
            Controls.Add(label8);
            Controls.Add(label5);
            Controls.Add(gpbFiltros);
            Controls.Add(btnAgregar);
            Controls.Add(txtAgregarApellido);
            Controls.Add(txtAgregarDNI);
            Controls.Add(txtAgregarNombre);
            Controls.Add(lblAgregar);
            Controls.Add(btnLimpiar);
            Controls.Add(txtDNI);
            Controls.Add(lblDNI);
            Controls.Add(btnBuscar);
            Controls.Add(txtNombre);
            Controls.Add(label1);
            Controls.Add(dgvAlumnos);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)dgvAlumnos).EndInit();
            gpbFiltros.ResumeLayout(false);
            gpbFiltros.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvAlumnos;
        private Label label1;
        private TextBox txtNombre;
        private Button btnBuscar;
        private Label lblDNI;
        private TextBox txtDNI;
        private Button btnLimpiar;
        private Label lblAgregar;
        private TextBox txtAgregarNombre;
        private TextBox txtAgregarDNI;
        private TextBox txtAgregarApellido;
        private Button btnAgregar;
        private RadioButton rdbActivo;
        private GroupBox gpbFiltros;
        private RadioButton rdbInactivos;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
        private Button btnModificar;
        private TextBox txtModificarApellido;
        private TextBox txtModificarDNI;
        private TextBox txtModificarNombre;
        private Label lblModificar;
        private CheckBox ckbModificarActivo;
        private TextBox txtApellido;
        private Label lblApellido;
        private Label label9;
        private Label label10;
        private Label label11;
        private Label label12;
        private Label label13;
        private Label label14;
        private Label label15;
    }
}
