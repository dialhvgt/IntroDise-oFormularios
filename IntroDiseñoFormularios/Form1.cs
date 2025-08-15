using System;
using System.Windows.Forms;
namespace IntroDiseñoFormularios
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            this.AcceptButton = btnAgregar;
            this.CancelButton = btnLimpiar;
            lblLista.Text = "Nombre - Carnet - Carrera\n";
            cmbCarrera.Items.AddRange(new string[] { "Ingeniería", "Medicina", "Derecho", "Arquitectura", "Administración" });
            cmbCarrera.DropDownStyle = ComboBoxStyle.DropDownList; 
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            string nombre = txtNombre.Text.Trim();
            string carnet = txtCarnet.Text.Trim();
            string carrera = cmbCarrera.Text.Trim();

           
            if (nombre == "")
            {
                MessageBox.Show("El nombre no puede estar vacío.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtNombre.Focus();
                return;
            }
            if (carnet.Length != 7)
            {
                MessageBox.Show("El carnet debe tener exactamente 7 caracteres.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtCarnet.Focus();
                return;
            }
            if (carrera == "")
            {
                MessageBox.Show("Debes seleccionar una carrera.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                cmbCarrera.Focus();
                return;
            }


            lblLista.Text += $"{nombre} - {carnet} - {carrera}\r\n";


            txtNombre.Clear();
            txtCarnet.Clear();
            cmbCarrera.SelectedIndex = -1;
            txtNombre.Focus();
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtNombre.Clear();
            txtCarnet.Clear();
            cmbCarrera.SelectedIndex = -1;
            lblLista.Text = "Nombre - Carnet - Carrera\r\n";
            txtNombre.Focus();
        }
    }
}
