using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace examenp
{
    partial class frmPrestamos
    {
        private IContainer components = null;

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private TextBox txtEstudiante;
        private TextBox txtCodigo;
        private TextBox txtTitulo;
        private DateTimePicker dtpFecha;
        private DateTimePicker dtpFechaLimite;
        private DateTimePicker dtpDevueltoEl;
        private TextBox txtRetraso;
        private Button btnPrestar;
        private Button btnDevolver;
        private Button btnSalir;
        private ErrorProvider errorProvider1;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new Container();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            txtEstudiante = new TextBox();
            txtCodigo = new TextBox();
            txtTitulo = new TextBox();
            dtpFecha = new DateTimePicker();
            dtpFechaLimite = new DateTimePicker();
            dtpDevueltoEl = new DateTimePicker();
            txtRetraso = new TextBox();
            btnPrestar = new Button();
            btnDevolver = new Button();
            btnSalir = new Button();
            errorProvider1 = new ErrorProvider(components);
            ((ISupportInitialize)errorProvider1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(29, 47);
            label1.Name = "label1";
            label1.Size = new Size(81, 20);
            label1.TabIndex = 16;
            label1.Text = "Estudiante:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(398, 23);
            label2.Name = "label2";
            label2.Size = new Size(61, 20);
            label2.TabIndex = 14;
            label2.Text = "Código:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(29, 86);
            label3.Name = "label3";
            label3.Size = new Size(50, 20);
            label3.TabIndex = 12;
            label3.Text = "Título:";
            label3.Click += label3_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(384, 90);
            label4.Name = "label4";
            label4.Size = new Size(117, 20);
            label4.TabIndex = 10;
            label4.Text = "Fecha préstamo:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(18, 156);
            label5.Name = "label5";
            label5.Size = new Size(92, 20);
            label5.TabIndex = 8;
            label5.Text = "Fecha límite:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(18, 222);
            label6.Name = "label6";
            label6.Size = new Size(88, 20);
            label6.TabIndex = 6;
            label6.Text = "Devuelto el:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(309, 217);
            label7.Name = "label7";
            label7.Size = new Size(62, 20);
            label7.TabIndex = 4;
            label7.Text = "Retraso:";
            label7.Click += label7_Click;
            // 
            // txtEstudiante
            // 
            txtEstudiante.Location = new Point(116, 44);
            txtEstudiante.Margin = new Padding(3, 4, 3, 4);
            txtEstudiante.Name = "txtEstudiante";
            txtEstudiante.Size = new Size(262, 27);
            txtEstudiante.TabIndex = 15;
            // 
            // txtCodigo
            // 
            txtCodigo.Location = new Point(116, 83);
            txtCodigo.Margin = new Padding(3, 4, 3, 4);
            txtCodigo.Name = "txtCodigo";
            txtCodigo.Size = new Size(262, 27);
            txtCodigo.TabIndex = 13;
            // 
            // txtTitulo
            // 
            txtTitulo.Location = new Point(465, 23);
            txtTitulo.Margin = new Padding(3, 4, 3, 4);
            txtTitulo.Name = "txtTitulo";
            txtTitulo.Size = new Size(262, 27);
            txtTitulo.TabIndex = 11;
            // 
            // dtpFecha
            // 
            dtpFecha.Format = DateTimePickerFormat.Short;
            dtpFecha.Location = new Point(507, 86);
            dtpFecha.Margin = new Padding(3, 4, 3, 4);
            dtpFecha.Name = "dtpFecha";
            dtpFecha.Size = new Size(171, 27);
            dtpFecha.TabIndex = 9;
            // 
            // dtpFechaLimite
            // 
            dtpFechaLimite.Format = DateTimePickerFormat.Short;
            dtpFechaLimite.Location = new Point(116, 156);
            dtpFechaLimite.Margin = new Padding(3, 4, 3, 4);
            dtpFechaLimite.Name = "dtpFechaLimite";
            dtpFechaLimite.Size = new Size(171, 27);
            dtpFechaLimite.TabIndex = 7;
            // 
            // dtpDevueltoEl
            // 
            dtpDevueltoEl.Format = DateTimePickerFormat.Short;
            dtpDevueltoEl.Location = new Point(116, 217);
            dtpDevueltoEl.Margin = new Padding(3, 4, 3, 4);
            dtpDevueltoEl.Name = "dtpDevueltoEl";
            dtpDevueltoEl.Size = new Size(171, 27);
            dtpDevueltoEl.TabIndex = 5;
            // 
            // txtRetraso
            // 
            txtRetraso.Location = new Point(377, 215);
            txtRetraso.Margin = new Padding(3, 4, 3, 4);
            txtRetraso.Name = "txtRetraso";
            txtRetraso.ReadOnly = true;
            txtRetraso.Size = new Size(171, 27);
            txtRetraso.TabIndex = 3;
            // 
            // btnPrestar
            // 
            btnPrestar.Location = new Point(29, 325);
            btnPrestar.Margin = new Padding(3, 4, 3, 4);
            btnPrestar.Name = "btnPrestar";
            btnPrestar.Size = new Size(120, 45);
            btnPrestar.TabIndex = 2;
            btnPrestar.Text = "Prestar";
            btnPrestar.UseVisualStyleBackColor = true;
            btnPrestar.Click += btnPrestar_Click;
            // 
            // btnDevolver
            // 
            btnDevolver.Location = new Point(167, 325);
            btnDevolver.Margin = new Padding(3, 4, 3, 4);
            btnDevolver.Name = "btnDevolver";
            btnDevolver.Size = new Size(120, 45);
            btnDevolver.TabIndex = 1;
            btnDevolver.Text = "Devolver";
            btnDevolver.UseVisualStyleBackColor = true;
            btnDevolver.Click += btnDevolver_Click;
            // 
            // btnSalir
            // 
            btnSalir.Location = new Point(536, 325);
            btnSalir.Margin = new Padding(3, 4, 3, 4);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(120, 45);
            btnSalir.TabIndex = 0;
            btnSalir.Text = "Salir";
            btnSalir.UseVisualStyleBackColor = true;
            btnSalir.Click += btnSalir_Click;
            // 
            // errorProvider1
            // 
            errorProvider1.ContainerControl = this;
            // 
            // frmPrestamos
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Info;
            ClientSize = new Size(738, 454);
            Controls.Add(btnSalir);
            Controls.Add(btnDevolver);
            Controls.Add(btnPrestar);
            Controls.Add(txtRetraso);
            Controls.Add(label7);
            Controls.Add(dtpDevueltoEl);
            Controls.Add(label6);
            Controls.Add(dtpFechaLimite);
            Controls.Add(label5);
            Controls.Add(dtpFecha);
            Controls.Add(label4);
            Controls.Add(txtTitulo);
            Controls.Add(label3);
            Controls.Add(txtCodigo);
            Controls.Add(label2);
            Controls.Add(txtEstudiante);
            Controls.Add(label1);
            Margin = new Padding(3, 4, 3, 4);
            Name = "frmPrestamos";
            Text = "Préstamos";
            Load += frmPrestamos_Load;
            ((ISupportInitialize)errorProvider1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}