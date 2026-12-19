namespace TabControl
{
    public partial class frmTabControl : Form
    {
        public frmTabControl()
        {
            InitializeComponent();

            // Carga las materias en el ComboBox al abrir el formulario
            cmbMaterias.Items.Add("Bases de datos");
            cmbMaterias.Items.Add("Diseño de Software");
            cmbMaterias.Items.Add("Matemática Avanzada");
            cmbMaterias.Items.Add("Redes de Area Local");
            cmbMaterias.Items.Add("Teoría de la Información y la Codificación");
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Se deja vacío para no romper el enlace del diseñador
        }

        private void tabControl1_Selecting(object sender, TabControlCancelEventArgs e)
        {
            // Valida nombre y correo antes de avanzar desde la primera pestaña
            if (e.TabPageIndex > 0 && (string.IsNullOrWhiteSpace(txtNombre.Text) || string.IsNullOrWhiteSpace(txtCorreo.Text)))
            {
                MessageBox.Show("Ingrese su nombre y correo");
                e.Cancel = true;
                return;
            }

            // Valida que se haya elegido una materia antes de pasar a la siguiente pestaña
            if (e.TabPageIndex > tabControl1.TabPages.IndexOf(pgMaterias) && cmbMaterias.SelectedIndex == -1)
            {
                MessageBox.Show("Seleccione una materia");
                e.Cancel = true;
                return;
            }
        }

        private void btnSiguiente1_Click(object sender, EventArgs e)
        {
            // Cambia a la segunda pestaña (Materias)
            tabControl1.SelectedIndex = 1;
        }

        private void btnSiguiente2_Click(object sender, EventArgs e)
        {
            // Muestra los datos ingresados en la pestaña de Resumen
            lblResumen.Text = "Nombre: " + txtNombre.Text + "\n" +
                              "Correo: " + txtCorreo.Text + "\n" +
                              "Materia: " + cmbMaterias.Text;

            // Cambia a la tercera pestaña (Resumen)
            tabControl1.SelectedIndex = 2;
        }

        private void btnRegresar_Click(object sender, EventArgs e)
        {
            // Vuelve a la primera pestaña (Datos)
            tabControl1.SelectedIndex = 0;
        }

        private void btnAnterior_Click(object sender, EventArgs e)
        {
            // Vuelve a la segunda pestaña (Materias)
            tabControl1.SelectedIndex = 1;
        }

        private void btnConfirmar_Click(object sender, EventArgs e)
        {
            // Muestra el mensaje de confirmación con los datos registrados
            MessageBox.Show(
                "Registro completado con éxito.\n\n" +
                "Nombre: " + txtNombre.Text + "\n" +
                "Correo: " + txtCorreo.Text + "\n" +
                "Materia: " + cmbMaterias.Text,
                "Confirmación",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );

            // Limpia los campos para un nuevo registro
            txtNombre.Clear();
            txtCorreo.Clear();
            cmbMaterias.SelectedIndex = -1;
            lblResumen.Text = "";

            // Regresa a la primera pestaña
            tabControl1.SelectedIndex = 0;
        }
    }
}