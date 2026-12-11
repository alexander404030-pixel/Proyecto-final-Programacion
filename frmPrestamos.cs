using System;
using System.Globalization;
using System.Windows.Forms;

namespace examenp
{
    public partial class frmPrestamos : Form
    {
        private const decimal TARIFA_RETRASO_POR_DIA = 25m;

        public frmPrestamos()
        {
            InitializeComponent();
        }

        private void frmPrestamos_Load(object sender, EventArgs e)
        {
            // Inicializa valores por defecto si lo necesitas
            // txtRetraso.Text = "0";
        }

        private void label3_Click(object sender, EventArgs e)
        {
        }

        private void label7_Click(object sender, EventArgs e)
        {
        }

        // Cambia el nombre del método o enlázalo al evento Click de tu botón "Prestar"
        private void btnPrestar_Click(object sender, EventArgs e)
        {
            if (!ValidarCamposPrestamo())
            {
                return;
            }

            errorProvider1.Clear();

            // Si quieres calcular una fecha límite automáticamente (ej. +7 días desde Fecha):
            // dtpFechaLimite.Value = dtpFecha.Value.Date.AddDays(7);

            MessageBox.Show(
                "Préstamo registrado correctamente.",
                "Préstamos",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        // Cambia el nombre del método o enlázalo al evento Click de tu botón "Devolver"
        private void btnDevolver_Click(object sender, EventArgs e)
        {
            if (!ValidarCamposPrestamo())
            {
                return;
            }

            errorProvider1.Clear();

            DateTime fechaLimite = dtpFechaLimite.Value.Date;
            DateTime fechaDevuelto = dtpDevueltoEl.Value.Date;

            int diasRetraso = (fechaDevuelto - fechaLimite).Days;
            if (diasRetraso < 0)
            {
                diasRetraso = 0;
            }

            decimal montoRetraso = diasRetraso * TARIFA_RETRASO_POR_DIA;

            // Muestra el cálculo en el campo de Retraso (ajusta el formato si prefieres solo el número)
            txtRetraso.Text = montoRetraso.ToString("C2", new CultureInfo("es-DO"));

            MessageBox.Show(
                $"Días de retraso: {diasRetraso}\nTotal a pagar: {txtRetraso.Text}",
                "Devolución",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        // Cambia el nombre del método o enlázalo al evento Click de tu botón "Salir"
        private void btnSalir_Click(object sender, EventArgs e)
        {
            Close();
        }

        private bool ValidarCamposPrestamo()
        {
            errorProvider1.Clear();
            bool esValido = true;

            if (string.IsNullOrWhiteSpace(txtEstudiante.Text))
            {
                errorProvider1.SetError(txtEstudiante, "Ingrese el nombre del estudiante.");
                esValido = false;
            }

            if (string.IsNullOrWhiteSpace(txtCodigo.Text))
            {
                errorProvider1.SetError(txtCodigo, "Ingrese el código.");
                esValido = false;
            }

            if (string.IsNullOrWhiteSpace(txtTitulo.Text))
            {
                errorProvider1.SetError(txtTitulo, "Ingrese el título.");
                esValido = false;
            }

            return esValido;
        }
    }
}