namespace AgendaPro.Presentacion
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
            Nombre = new Label();
            Telefono = new Label();
            Email = new Label();
            Buscar = new Label();
            txtNombre = new TextBox();
            txtTelefono = new TextBox();
            txtEmail = new TextBox();
            txtBuscar = new TextBox();
            dgvContactos = new DataGridView();
            btnGuardar = new Button();
            btnEditar = new Button();
            btnBuscar = new Button();
            btnEliminar = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvContactos).BeginInit();
            SuspendLayout();
            // 
            // Nombre
            // 
            Nombre.AutoSize = true;
            Nombre.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Nombre.Location = new Point(21, 57);
            Nombre.Name = "Nombre";
            Nombre.Size = new Size(89, 28);
            Nombre.TabIndex = 0;
            Nombre.Text = "Nombre";
            // 
            // Telefono
            // 
            Telefono.AutoSize = true;
            Telefono.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Telefono.Location = new Point(21, 109);
            Telefono.Name = "Telefono";
            Telefono.Size = new Size(94, 28);
            Telefono.TabIndex = 1;
            Telefono.Text = "Telefono";
            // 
            // Email
            // 
            Email.AutoSize = true;
            Email.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Email.Location = new Point(21, 161);
            Email.Name = "Email";
            Email.Size = new Size(64, 28);
            Email.TabIndex = 2;
            Email.Text = "Email";
            // 
            // Buscar
            // 
            Buscar.AutoSize = true;
            Buscar.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Buscar.Location = new Point(377, 161);
            Buscar.Name = "Buscar";
            Buscar.Size = new Size(226, 28);
            Buscar.TabIndex = 3;
            Buscar.Text = "Buscador de contactos";
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(116, 58);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(206, 27);
            txtNombre.TabIndex = 4;
            // 
            // txtTelefono
            // 
            txtTelefono.Location = new Point(116, 113);
            txtTelefono.Name = "txtTelefono";
            txtTelefono.Size = new Size(206, 27);
            txtTelefono.TabIndex = 5;
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(116, 161);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(206, 27);
            txtEmail.TabIndex = 6;
            // 
            // txtBuscar
            // 
            txtBuscar.Location = new Point(377, 198);
            txtBuscar.Name = "txtBuscar";
            txtBuscar.Size = new Size(349, 27);
            txtBuscar.TabIndex = 7;
            // 
            // dgvContactos
            // 
            dgvContactos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvContactos.Location = new Point(12, 268);
            dgvContactos.Name = "dgvContactos";
            dgvContactos.RowHeadersWidth = 51;
            dgvContactos.Size = new Size(900, 254);
            dgvContactos.TabIndex = 8;
            dgvContactos.CellClick += dgvContactos_CellClick;
            // 
            // btnGuardar
            // 
            btnGuardar.BackColor = SystemColors.ControlLight;
            btnGuardar.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnGuardar.Location = new Point(377, 42);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(116, 82);
            btnGuardar.TabIndex = 9;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = false;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // btnEditar
            // 
            btnEditar.BackColor = SystemColors.ControlLight;
            btnEditar.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEditar.Location = new Point(509, 42);
            btnEditar.Name = "btnEditar";
            btnEditar.Size = new Size(116, 82);
            btnEditar.TabIndex = 10;
            btnEditar.Text = "Editar";
            btnEditar.UseVisualStyleBackColor = false;
            btnEditar.Click += btnEditar_Click;
            // 
            // btnBuscar
            // 
            btnBuscar.BackColor = SystemColors.ControlLight;
            btnBuscar.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnBuscar.Location = new Point(732, 189);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(109, 36);
            btnBuscar.TabIndex = 11;
            btnBuscar.Text = "Buscar";
            btnBuscar.UseVisualStyleBackColor = false;
            btnBuscar.Click += btnBuscar_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.BackColor = SystemColors.ControlLight;
            btnEliminar.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEliminar.Location = new Point(631, 42);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(116, 82);
            btnEliminar.TabIndex = 12;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = false;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(924, 534);
            Controls.Add(btnEliminar);
            Controls.Add(btnBuscar);
            Controls.Add(btnEditar);
            Controls.Add(btnGuardar);
            Controls.Add(dgvContactos);
            Controls.Add(txtBuscar);
            Controls.Add(txtEmail);
            Controls.Add(txtTelefono);
            Controls.Add(txtNombre);
            Controls.Add(Buscar);
            Controls.Add(Email);
            Controls.Add(Telefono);
            Controls.Add(Nombre);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load_1;
            ((System.ComponentModel.ISupportInitialize)dgvContactos).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label Nombre;
        private Label Telefono;
        private Label Email;
        private Label Buscar;
        private TextBox txtNombre;
        private TextBox txtTelefono;
        private TextBox txtEmail;
        private TextBox txtBuscar;
        private DataGridView dgvContactos;
        private Button btnGuardar;
        private Button btnEditar;
        private Button btnBuscar;
        private Button btnEliminar;
    }
}
