namespace TabControl
{
    partial class frmTabControl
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
            tabControl1 = new System.Windows.Forms.TabControl();
            pgDatos = new TabPage();
            lblCorreo = new Label();
            lblNombre = new Label();
            btnSiguiente1 = new Button();
            chkBeca = new CheckBox();
            txtCorreo = new TextBox();
            txtNombre = new TextBox();
            pgMaterias = new TabPage();
            lblMaterias = new Label();
            btnSiguiente2 = new Button();
            btnRegresa2 = new Button();
            cmbMaterias = new ComboBox();
            pgResumen = new TabPage();
            btnConfirmar = new Button();
            btnRegresar3 = new Button();
            lblResumen = new Label();
            tabControl1.SuspendLayout();
            pgDatos.SuspendLayout();
            pgMaterias.SuspendLayout();
            pgResumen.SuspendLayout();
            SuspendLayout();
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(pgDatos);
            tabControl1.Controls.Add(pgMaterias);
            tabControl1.Controls.Add(pgResumen);
            tabControl1.Location = new Point(14, 16);
            tabControl1.Margin = new Padding(3, 4, 3, 4);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(805, 489);
            tabControl1.TabIndex = 0;
            tabControl1.Selecting += tabControl1_Selecting;
            // 
            // pgDatos
            // 
            pgDatos.Controls.Add(lblCorreo);
            pgDatos.Controls.Add(lblNombre);
            pgDatos.Controls.Add(btnSiguiente1);
            pgDatos.Controls.Add(chkBeca);
            pgDatos.Controls.Add(txtCorreo);
            pgDatos.Controls.Add(txtNombre);
            pgDatos.Location = new Point(4, 29);
            pgDatos.Margin = new Padding(3, 4, 3, 4);
            pgDatos.Name = "pgDatos";
            pgDatos.Padding = new Padding(3, 4, 3, 4);
            pgDatos.Size = new Size(797, 456);
            pgDatos.TabIndex = 0;
            pgDatos.Text = "1. Datos";
            pgDatos.UseVisualStyleBackColor = true;
            // 
            // lblCorreo
            // 
            lblCorreo.AutoSize = true;
            lblCorreo.Location = new Point(33, 185);
            lblCorreo.Name = "lblCorreo";
            lblCorreo.Size = new Size(124, 20);
            lblCorreo.TabIndex = 5;
            lblCorreo.Text = "Ingresa tu correo:";
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Location = new Point(33, 77);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(201, 20);
            lblNombre.TabIndex = 4;
            lblNombre.Text = "Ingresa tu nombre completo:";
            // 
            // btnSiguiente1
            // 
            btnSiguiente1.Location = new Point(376, 314);
            btnSiguiente1.Margin = new Padding(3, 4, 3, 4);
            btnSiguiente1.Name = "btnSiguiente1";
            btnSiguiente1.Size = new Size(86, 31);
            btnSiguiente1.TabIndex = 3;
            btnSiguiente1.Text = "Siguiente";
            btnSiguiente1.UseVisualStyleBackColor = true;
            btnSiguiente1.Click += btnSiguiente1_Click;
            // 
            // chkBeca
            // 
            chkBeca.AutoSize = true;
            chkBeca.Location = new Point(337, 282);
            chkBeca.Margin = new Padding(3, 4, 3, 4);
            chkBeca.Name = "chkBeca";
            chkBeca.Size = new Size(199, 24);
            chkBeca.TabIndex = 2;
            chkBeca.Text = "Solicitar Beca Académica";
            chkBeca.UseVisualStyleBackColor = true;
            // 
            // txtCorreo
            // 
            txtCorreo.Location = new Point(33, 209);
            txtCorreo.Margin = new Padding(3, 4, 3, 4);
            txtCorreo.Name = "txtCorreo";
            txtCorreo.Size = new Size(429, 27);
            txtCorreo.TabIndex = 1;
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(33, 101);
            txtNombre.Margin = new Padding(3, 4, 3, 4);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(429, 27);
            txtNombre.TabIndex = 0;
            // 
            // pgMaterias
            // 
            pgMaterias.Controls.Add(lblMaterias);
            pgMaterias.Controls.Add(btnSiguiente2);
            pgMaterias.Controls.Add(btnRegresa2);
            pgMaterias.Controls.Add(cmbMaterias);
            pgMaterias.Location = new Point(4, 29);
            pgMaterias.Margin = new Padding(3, 4, 3, 4);
            pgMaterias.Name = "pgMaterias";
            pgMaterias.Padding = new Padding(3, 4, 3, 4);
            pgMaterias.Size = new Size(797, 456);
            pgMaterias.TabIndex = 1;
            pgMaterias.Text = "2. Materias";
            pgMaterias.UseVisualStyleBackColor = true;
            // 
            // lblMaterias
            // 
            lblMaterias.AutoSize = true;
            lblMaterias.Location = new Point(208, 149);
            lblMaterias.Name = "lblMaterias";
            lblMaterias.Size = new Size(166, 20);
            lblMaterias.TabIndex = 3;
            lblMaterias.Text = "Selecciona una materia:";
            // 
            // btnSiguiente2
            // 
            btnSiguiente2.Location = new Point(331, 263);
            btnSiguiente2.Margin = new Padding(3, 4, 3, 4);
            btnSiguiente2.Name = "btnSiguiente2";
            btnSiguiente2.Size = new Size(86, 31);
            btnSiguiente2.TabIndex = 2;
            btnSiguiente2.Text = "Siguiente";
            btnSiguiente2.UseVisualStyleBackColor = true;
            btnSiguiente2.Click += btnSiguiente2_Click;
            // 
            // btnRegresa2
            // 
            btnRegresa2.Location = new Point(208, 263);
            btnRegresa2.Margin = new Padding(3, 4, 3, 4);
            btnRegresa2.Name = "btnRegresa2";
            btnRegresa2.Size = new Size(86, 31);
            btnRegresa2.TabIndex = 1;
            btnRegresa2.Text = "Regresar";
            btnRegresa2.UseVisualStyleBackColor = true;
            // 
            // cmbMaterias
            // 
            cmbMaterias.FormattingEnabled = true;
            cmbMaterias.Location = new Point(208, 187);
            cmbMaterias.Margin = new Padding(3, 4, 3, 4);
            cmbMaterias.Name = "cmbMaterias";
            cmbMaterias.Size = new Size(209, 28);
            cmbMaterias.TabIndex = 0;
            cmbMaterias.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // pgResumen
            // 
            pgResumen.Controls.Add(btnConfirmar);
            pgResumen.Controls.Add(btnRegresar3);
            pgResumen.Controls.Add(lblResumen);
            pgResumen.Location = new Point(4, 29);
            pgResumen.Margin = new Padding(3, 4, 3, 4);
            pgResumen.Name = "pgResumen";
            pgResumen.Padding = new Padding(3, 4, 3, 4);
            pgResumen.Size = new Size(797, 456);
            pgResumen.TabIndex = 2;
            pgResumen.Text = "3. Resumen";
            pgResumen.UseVisualStyleBackColor = true;
            // 
            // btnConfirmar
            // 
            btnConfirmar.Location = new Point(557, 375);
            btnConfirmar.Margin = new Padding(3, 4, 3, 4);
            btnConfirmar.Name = "btnConfirmar";
            btnConfirmar.Size = new Size(165, 31);
            btnConfirmar.TabIndex = 2;
            btnConfirmar.Text = "Confirmar Registro";
            btnConfirmar.UseVisualStyleBackColor = true;
            btnConfirmar.Click += btnConfirmar_Click;
            // 
            // btnRegresar3
            // 
            btnRegresar3.Location = new Point(106, 375);
            btnRegresar3.Margin = new Padding(3, 4, 3, 4);
            btnRegresar3.Name = "btnRegresar3";
            btnRegresar3.Size = new Size(86, 31);
            btnRegresar3.TabIndex = 1;
            btnRegresar3.Text = "Anterior";
            btnRegresar3.UseVisualStyleBackColor = true;
            // 
            // lblResumen
            // 
            lblResumen.AutoSize = true;
            lblResumen.Location = new Point(106, 73);
            lblResumen.Name = "lblResumen";
            lblResumen.Size = new Size(133, 20);
            lblResumen.TabIndex = 0;
            lblResumen.Text = "Resumen de Datos";
            // 
            // frmTabControl
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(823, 507);
            Controls.Add(tabControl1);
            Margin = new Padding(3, 4, 3, 4);
            Name = "frmTabControl";
            Text = "Asistente de Registro";
            tabControl1.ResumeLayout(false);
            pgDatos.ResumeLayout(false);
            pgDatos.PerformLayout();
            pgMaterias.ResumeLayout(false);
            pgMaterias.PerformLayout();
            pgResumen.ResumeLayout(false);
            pgResumen.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.TabControl tabControl1;
        private TabPage pgDatos;
        private TabPage pgMaterias;
        private TabPage pgResumen;
        private Label lblCorreo;
        private Label lblNombre;
        private Button btnSiguiente1;
        private CheckBox chkBeca;
        private TextBox txtCorreo;
        private TextBox txtNombre;
        private Label lblMaterias;
        private Button btnSiguiente2;
        private Button btnRegresa2;
        private ComboBox cmbMaterias;
        private Button btnConfirmar;
        private Button btnRegresar3;
        private Label lblResumen;
    }
}
