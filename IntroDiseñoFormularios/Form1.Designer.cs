namespace IntroDiseñoFormularios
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
            txtNombre = new TextBox();
            txtCarnet = new TextBox();
            btnAgregar = new Button();
            btnLimpiar = new Button();
            lblLista = new Label();
            cmbCarrera = new ComboBox();
            SuspendLayout();
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(20, 20);
            txtNombre.Name = "txtNombre";
            txtNombre.PlaceholderText = "Nombre";
            txtNombre.Size = new Size(200, 27);
            txtNombre.TabIndex = 0;
            // 
            // txtCarnet
            // 
            txtCarnet.Location = new Point(20, 55);
            txtCarnet.Name = "txtCarnet";
            txtCarnet.PlaceholderText = "Carnet";
            txtCarnet.Size = new Size(200, 27);
            txtCarnet.TabIndex = 1;
            // 
            // btnAgregar
            // 
            btnAgregar.Location = new Point(240, 20);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(100, 30);
            btnAgregar.TabIndex = 3;
            btnAgregar.Text = "Agregar";
            btnAgregar.UseVisualStyleBackColor = true;
            btnAgregar.Click += btnAgregar_Click;
            // 
            // btnLimpiar
            // 
            btnLimpiar.Location = new Point(240, 60);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(100, 30);
            btnLimpiar.TabIndex = 4;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = true;
            // 
            // lblLista
            // 
            lblLista.AutoSize = true;
            lblLista.Location = new Point(20, 150);
            lblLista.Name = "lblLista";
            lblLista.Size = new Size(183, 20);
            lblLista.TabIndex = 5;
            lblLista.Text = "Nombre - Carnet - Carrera";
            // 
            // cmbCarrera
            // 
            cmbCarrera.FormattingEnabled = true;
            cmbCarrera.Location = new Point(20, 96);
            cmbCarrera.Name = "cmbCarrera";
            cmbCarrera.Size = new Size(200, 28);
            cmbCarrera.TabIndex = 6;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(382, 353);
            Controls.Add(cmbCarrera);
            Controls.Add(lblLista);
            Controls.Add(btnLimpiar);
            Controls.Add(btnAgregar);
            Controls.Add(txtCarnet);
            Controls.Add(txtNombre);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtNombre;
        private TextBox txtCarnet;
        private Button btnAgregar;
        private Button btnLimpiar;
        private Label lblLista;
        private ComboBox cmbCarrera;
    }
}
