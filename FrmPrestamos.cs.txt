using System.Drawing;
using System.Globalization;
using System.Text.RegularExpressions;

namespace PrestamosBiblioteca;

public sealed class FrmPrestamos : Form
{
    private readonly TextBox txtEstudiante = new();
    private readonly TextBox txtCodigo = new();
    private readonly TextBox txtTitulo = new();
    private readonly TextBox txtDias = new();
    private readonly DateTimePicker dtpPrestamo = new();
    private readonly DateTimePicker dtpDevolucion = new();
    private readonly Label lblFechaLimite = new();
    private readonly Label lblResultado = new();
    private readonly Label lblAcumulado = new();
    private readonly Button btnPrestar = new();
    private readonly Button btnDevolver = new();
    private readonly Button btnSalir = new();
    private readonly ErrorProvider errorProvider = new();

    private bool prestamoActivo;
    private DateTime fechaLimite;
    private decimal moraAcumulada;

    private const decimal MoraPorDia = 25m;

    public FrmPrestamos()
    {
        Text = "Biblioteca - Préstamos (frmPrestamos)";
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(820, 455);
        MinimumSize = new Size(820, 455);
        MaximumSize = new Size(820, 455);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        Font = new Font("Segoe UI", 9.5F);
        BackColor = Color.WhiteSmoke;

        errorProvider.ContainerControl = this;
        errorProvider.BlinkStyle = ErrorBlinkStyle.Never;

        CrearInterfaz();
        ConfigurarEventos();
        ActualizarAcumulado();
        ActualizarEstadoControles();
    }

    private void CrearInterfaz()
    {
        // Diseño organizado para seguir el formulario de referencia del profesor.
        var grupo = new GroupBox
        {
            Text = "Biblioteca - Préstamos (frmPrestamos)",
            Location = new Point(18, 15),
            Size = new Size(780, 355),
            Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
            BackColor = Color.White
        };
        Controls.Add(grupo);

        AgregarEtiqueta(grupo, "Estudiante:", 22, 42);
        txtEstudiante.Location = new Point(105, 39);
        txtEstudiante.Size = new Size(265, 27);
        grupo.Controls.Add(txtEstudiante);

        AgregarEtiqueta(grupo, "Código:", 405, 42);
        txtCodigo.Location = new Point(465, 39);
        txtCodigo.Size = new Size(105, 27);
        txtCodigo.MaxLength = 4;
        grupo.Controls.Add(txtCodigo);

        AgregarEtiqueta(grupo, "Título:", 22, 84);
        txtTitulo.Location = new Point(105, 81);
        txtTitulo.Size = new Size(265, 27);
        grupo.Controls.Add(txtTitulo);

        AgregarEtiqueta(grupo, "Fecha:", 405, 84);
        ConfigurarFecha(dtpPrestamo);
        dtpPrestamo.Location = new Point(465, 81);
        dtpPrestamo.Size = new Size(125, 27);
        grupo.Controls.Add(dtpPrestamo);

        AgregarEtiqueta(grupo, "Días:", 615, 84);
        txtDias.Location = new Point(660, 81);
        txtDias.Size = new Size(75, 27);
        txtDias.MaxLength = 2;
        grupo.Controls.Add(txtDias);

        var lblLimiteTitulo = new Label
        {
            Text = "Fecha límite:",
            AutoSize = true,
            Location = new Point(22, 132),
            Font = new Font("Segoe UI", 10F, FontStyle.Bold)
        };
        grupo.Controls.Add(lblLimiteTitulo);

        lblFechaLimite.Text = "--/--/----";
        lblFechaLimite.AutoSize = true;
        lblFechaLimite.Location = new Point(115, 132);
        lblFechaLimite.ForeColor = Color.DarkBlue;
        lblFechaLimite.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        grupo.Controls.Add(lblFechaLimite);

        AgregarEtiqueta(grupo, "Devuelto el:", 22, 185);
        ConfigurarFecha(dtpDevolucion);
        dtpDevolucion.Location = new Point(115, 181);
        dtpDevolucion.Size = new Size(150, 27);
        grupo.Controls.Add(dtpDevolucion);

        lblResultado.Text = "Retraso: 0 días     Mora: RD$ 0.00";
        lblResultado.AutoSize = true;
        lblResultado.Location = new Point(290, 186);
        lblResultado.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblResultado.ForeColor = Color.DarkSlateBlue;
        grupo.Controls.Add(lblResultado);

        btnPrestar.Text = "Prestar";
        btnPrestar.Location = new Point(22, 260);
        btnPrestar.Size = new Size(125, 38);
        btnPrestar.BackColor = Color.FromArgb(232, 239, 248);
        grupo.Controls.Add(btnPrestar);

        btnDevolver.Text = "Devolver";
        btnDevolver.Location = new Point(160, 260);
        btnDevolver.Size = new Size(125, 38);
        btnDevolver.BackColor = Color.FromArgb(232, 244, 232);
        grupo.Controls.Add(btnDevolver);

        btnSalir.Text = "Salir";
        btnSalir.Location = new Point(630, 260);
        btnSalir.Size = new Size(105, 38);
        btnSalir.BackColor = Color.FromArgb(248, 235, 235);
        grupo.Controls.Add(btnSalir);

        lblAcumulado.Text = "Mora acumulada: RD$ 0.00";
        lblAcumulado.AutoSize = true;
        lblAcumulado.Location = new Point(25, 390);
        lblAcumulado.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        Controls.Add(lblAcumulado);

        var nota = new Label
        {
            Text = "Johan Alexander  |  Mora: RD$25.00 por cada día de retraso",
            AutoSize = true,
            ForeColor = Color.DimGray,
            Location = new Point(25, 420)
        };
        Controls.Add(nota);
    }

    private static void AgregarEtiqueta(Control contenedor, string texto, int x, int y)
    {
        contenedor.Controls.Add(new Label
        {
            Text = texto,
            AutoSize = true,
            Location = new Point(x, y + 4)
        });
    }

    private static void ConfigurarFecha(DateTimePicker picker)
    {
        picker.Format = DateTimePickerFormat.Custom;
        picker.CustomFormat = "dd/MM/yyyy";
        picker.Value = DateTime.Today;
    }

    private void ConfigurarEventos()
    {
        btnPrestar.Click += BtnPrestar_Click;
        btnDevolver.Click += BtnDevolver_Click;
        btnSalir.Click += BtnSalir_Click;

        txtEstudiante.Validating += (_, _) => ValidarEstudiante();
        txtCodigo.Validating += (_, _) => ValidarCodigo();
        txtTitulo.Validating += (_, _) => ValidarTitulo();
        txtDias.Validating += (_, _) => ValidarDias();
        dtpDevolucion.ValueChanged += (_, _) =>
        {
            if (prestamoActivo)
                ValidarFechaDevolucion();
        };
    }

    private void BtnPrestar_Click(object? sender, EventArgs e)
    {
        LimpiarErrores();

        bool valido = ValidarEstudiante()
                   & ValidarCodigo()
                   & ValidarTitulo()
                   & ValidarDias()
                   & ValidarFechaDevolucion();

        if (!valido)
        {
            MessageBox.Show(
                "Hay campos inválidos. Revise los errores señalados.",
                "Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
            return;
        }

        int dias = int.Parse(txtDias.Text.Trim(), CultureInfo.InvariantCulture);
        fechaLimite = dtpPrestamo.Value.Date.AddDays(dias);
        lblFechaLimite.Text = fechaLimite.ToString("dd/MM/yyyy");
        lblResultado.Text = "Préstamo registrado. Pendiente de devolución.";
        prestamoActivo = true;
        ActualizarEstadoControles();

        MessageBox.Show(
            $"Préstamo registrado correctamente.\nFecha límite: {fechaLimite:dd/MM/yyyy}.",
            "Préstamo",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information);
    }

    private void BtnDevolver_Click(object? sender, EventArgs e)
    {
        if (!prestamoActivo)
        {
            MessageBox.Show(
                "No hay un préstamo registrado para devolver.",
                "Advertencia",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            return;
        }

        LimpiarErrores();
        if (!ValidarFechaDevolucion())
        {
            MessageBox.Show(
                "Hay campos inválidos. Revise la fecha de devolución.",
                "Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
            return;
        }

        DialogResult confirmar = MessageBox.Show(
            "¿Confirma la devolución del libro?",
            "Confirmar devolución",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        if (confirmar != DialogResult.Yes)
            return;

        int diasRetraso = Math.Max(0, (dtpDevolucion.Value.Date - fechaLimite.Date).Days);
        decimal mora = diasRetraso * MoraPorDia;
        moraAcumulada += mora;

        lblResultado.Text = $"Retraso: {diasRetraso} días    Mora: RD$ {mora:N2}";
        ActualizarAcumulado();

        if (diasRetraso > 0)
        {
            MessageBox.Show(
                $"El libro fue entregado con {diasRetraso} día(s) de retraso.\nMora a pagar: RD$ {mora:N2}.",
                "Advertencia: entrega tardía",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }

        MessageBox.Show(
            $"Devolución procesada.\nDías de retraso: {diasRetraso}.\nMora a pagar: RD$ {mora:N2}.\nMora acumulada: RD$ {moraAcumulada:N2}.",
            "Información",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information);

        prestamoActivo = false;
        ActualizarEstadoControles();
    }

    private void BtnSalir_Click(object? sender, EventArgs e)
    {
        DialogResult respuesta = MessageBox.Show(
            "¿Está seguro de que desea salir del programa?",
            "Confirmar salida",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        if (respuesta == DialogResult.Yes)
            Close();
    }

    private bool ValidarEstudiante()
    {
        string valor = txtEstudiante.Text.Trim();
        bool valido = valor.Length > 0 && Regex.IsMatch(valor, @"^[\p{L}\s]+$");
        errorProvider.SetError(txtEstudiante,
            valido ? "" : "Escriba el nombre sin números ni símbolos.");
        return valido;
    }

    private bool ValidarCodigo()
    {
        bool valido = Regex.IsMatch(txtCodigo.Text.Trim(), @"^\d{4}$");
        errorProvider.SetError(txtCodigo,
            valido ? "" : "El código debe contener exactamente 4 dígitos.");
        return valido;
    }

    private bool ValidarTitulo()
    {
        bool valido = !string.IsNullOrWhiteSpace(txtTitulo.Text);
        errorProvider.SetError(txtTitulo, valido ? "" : "El título no puede estar vacío.");
        return valido;
    }

    private bool ValidarDias()
    {
        bool valido = int.TryParse(txtDias.Text.Trim(), out int dias) && dias >= 1 && dias <= 15;
        errorProvider.SetError(txtDias, valido ? "" : "Introduzca un número entero entre 1 y 15.");
        return valido;
    }

    private bool ValidarFechaDevolucion()
    {
        bool valido = dtpDevolucion.Value.Date >= dtpPrestamo.Value.Date;
        errorProvider.SetError(dtpDevolucion,
            valido ? "" : "La devolución no puede ser anterior al préstamo.");
        return valido;
    }

    private void LimpiarErrores()
    {
        errorProvider.Clear();
    }

    private void ActualizarAcumulado()
    {
        lblAcumulado.Text = $"Mora acumulada: RD$ {moraAcumulada:N2}";
    }

    private void ActualizarEstadoControles()
    {
        txtEstudiante.Enabled = !prestamoActivo;
        txtCodigo.Enabled = !prestamoActivo;
        txtTitulo.Enabled = !prestamoActivo;
        txtDias.Enabled = !prestamoActivo;
        dtpPrestamo.Enabled = !prestamoActivo;
        dtpDevolucion.Enabled = prestamoActivo;
        btnPrestar.Enabled = !prestamoActivo;
        btnDevolver.Enabled = prestamoActivo;
    }
}
