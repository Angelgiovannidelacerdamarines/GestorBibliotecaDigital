namespace GestorBibliotecaDigital
{
    partial class Form1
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
            this.txtID = new System.Windows.Forms.TextBox();
            this.txtTitulo = new System.Windows.Forms.TextBox();
            this.cmbPlataforma = new System.Windows.Forms.ComboBox();
            this.chkSuscripcion = new System.Windows.Forms.CheckBox();
            this.btnAgregar = new System.Windows.Forms.Button();
            this.btnEliminar = new System.Windows.Forms.Button();
            this.lstBiblioteca = new System.Windows.Forms.ListBox();
            this.lblEstadistica = new System.Windows.Forms.Label();
            this.lblID = new System.Windows.Forms.Label();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.lblPlataforma = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // txtID
            // 
            this.txtID.Location = new System.Drawing.Point(120, 20);
            this.txtID.Name = "txtID";
            this.txtID.Size = new System.Drawing.Size(100, 22);
            this.txtID.TabIndex = 0;
            // 
            // txtTitulo
            // 
            this.txtTitulo.Location = new System.Drawing.Point(120, 60);
            this.txtTitulo.Name = "txtTitulo";
            this.txtTitulo.Size = new System.Drawing.Size(190, 22);
            this.txtTitulo.TabIndex = 1;
            // 
            // cmbPlataforma
            // 
            this.cmbPlataforma.FormattingEnabled = true;
            this.cmbPlataforma.Items.AddRange(new object[] {
            "PC",
            "Xbox Series X/S",
            "PlayStation 5",
            "Nintendo Switch"});
            this.cmbPlataforma.Location = new System.Drawing.Point(120, 100);
            this.cmbPlataforma.Name = "cmbPlataforma";
            this.cmbPlataforma.Size = new System.Drawing.Size(190, 24);
            this.cmbPlataforma.TabIndex = 2;
            // 
            // chkSuscripcion
            // 
            this.chkSuscripcion.AutoSize = true;
            this.chkSuscripcion.Location = new System.Drawing.Point(120, 140);
            this.chkSuscripcion.Name = "chkSuscripcion";
            this.chkSuscripcion.Size = new System.Drawing.Size(183, 20);
            this.chkSuscripcion.TabIndex = 3;
            this.chkSuscripcion.Text = "¿Es de un servicio de suscripción?";
            this.chkSuscripcion.UseVisualStyleBackColor = true;
            // 
            // btnAgregar
            // 
            this.btnAgregar.Location = new System.Drawing.Point(340, 40);
            this.btnAgregar.Name = "btnAgregar";
            this.btnAgregar.Size = new System.Drawing.Size(120, 40);
            this.btnAgregar.TabIndex = 4;
            this.btnAgregar.Text = "Agregar Título";
            this.btnAgregar.UseVisualStyleBackColor = true;
            this.btnAgregar.Click += new System.EventHandler(this.btnAgregar_Click);
            // 
            // btnEliminar
            // 
            this.btnEliminar.Location = new System.Drawing.Point(340, 90);
            this.btnEliminar.Name = "btnEliminar";
            this.btnEliminar.Size = new System.Drawing.Size(120, 40);
            this.btnEliminar.TabIndex = 5;
            this.btnEliminar.Text = "Eliminar Selección";
            this.btnEliminar.UseVisualStyleBackColor = true;
            this.btnEliminar.Click += new System.EventHandler(this.btnEliminar_Click);
            // 
            // lstBiblioteca
            // 
            this.lstBiblioteca.FormattingEnabled = true;
            this.lstBiblioteca.ItemHeight = 16;
            this.lstBiblioteca.Location = new System.Drawing.Point(25, 180);
            this.lstBiblioteca.Name = "lstBiblioteca";
            this.lstBiblioteca.Size = new System.Drawing.Size(435, 132);
            this.lstBiblioteca.TabIndex = 6;
            // 
            // lblEstadistica
            // 
            this.lblEstadistica.BackColor = System.Drawing.Color.LightCyan;
            this.lblEstadistica.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblEstadistica.Location = new System.Drawing.Point(25, 325);
            this.lblEstadistica.Name = "lblEstadistica";
            this.lblEstadistica.Size = new System.Drawing.Size(435, 35);
            this.lblEstadistica.TabIndex = 7;
            this.lblEstadistica.Text = "Juegos Totales: 0";
            this.lblEstadistica.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblID
            // 
            this.lblID.AutoSize = true;
            this.lblID.Location = new System.Drawing.Point(25, 23);
            this.lblID.Name = "lblID";
            this.lblID.Size = new System.Drawing.Size(23, 16);
            this.lblID.TabIndex = 8;
            this.lblID.Text = "ID:";
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Location = new System.Drawing.Point(25, 63);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(43, 16);
            this.lblTitulo.TabIndex = 9;
            this.lblTitulo.Text = "Título:";
            // 
            // lblPlataforma
            // 
            this.lblPlataforma.AutoSize = true;
            this.lblPlataforma.Location = new System.Drawing.Point(25, 103);
            this.lblPlataforma.Name = "lblPlataforma";
            this.lblPlataforma.Size = new System.Drawing.Size(75, 16);
            this.lblPlataforma.TabIndex = 10;
            this.lblPlataforma.Text = "Plataforma:";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(485, 385);
            this.Controls.Add(this.lblPlataforma);
            this.Controls.Add(this.lblTitulo);
            this.Controls.Add(this.lblID);
            this.Controls.Add(this.lblEstadistica);
            this.Controls.Add(this.lstBiblioteca);
            this.Controls.Add(this.btnEliminar);
            this.Controls.Add(this.btnAgregar);
            this.Controls.Add(this.chkSuscripcion);
            this.Controls.Add(this.cmbPlataforma);
            this.Controls.Add(this.txtTitulo);
            this.Controls.Add(this.txtID);
            this.Name = "Form1";
            this.Text = "Mi Biblioteca Digital (POO)";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.TextBox txtID;
        private System.Windows.Forms.TextBox txtTitulo;
        private System.Windows.Forms.ComboBox cmbPlataforma;
        private System.Windows.Forms.CheckBox chkSuscripcion;
        private System.Windows.Forms.Button btnAgregar;
        private System.Windows.Forms.Button btnEliminar;
        private System.Windows.Forms.ListBox lstBiblioteca;
        private System.Windows.Forms.Label lblEstadistica;
        private System.Windows.Forms.Label lblID;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblPlataforma;
    }
}