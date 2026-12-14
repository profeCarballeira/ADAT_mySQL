namespace _07_CRUD_MVC_navegacion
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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            txtID = new TextBox();
            txtNombre = new TextBox();
            txtApellidos = new TextBox();
            dtpFechaNacimiento = new DateTimePicker();
            btnPrimero = new Button();
            btnAnterior = new Button();
            btnSiguiente = new Button();
            btnUltimo = new Button();
            btnIrARegistro = new Button();
            txtIndiceSalto = new TextBox();
            lblIndice = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(29, 30);
            label1.Name = "label1";
            label1.Size = new Size(30, 25);
            label1.TabIndex = 0;
            label1.Text = "ID";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(29, 81);
            label2.Name = "label2";
            label2.Size = new Size(78, 25);
            label2.TabIndex = 1;
            label2.Text = "Nombre";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(29, 132);
            label3.Name = "label3";
            label3.Size = new Size(86, 25);
            label3.TabIndex = 2;
            label3.Text = "Apellidos";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(29, 183);
            label4.Name = "label4";
            label4.Size = new Size(149, 25);
            label4.TabIndex = 3;
            label4.Text = "Fecha nacimiento";
            // 
            // txtID
            // 
            txtID.Location = new Point(251, 30);
            txtID.Name = "txtID";
            txtID.ReadOnly = true;
            txtID.Size = new Size(320, 31);
            txtID.TabIndex = 4;
            txtID.TabStop = false;
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(251, 81);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(320, 31);
            txtNombre.TabIndex = 5;
            // 
            // txtApellidos
            // 
            txtApellidos.Location = new Point(251, 132);
            txtApellidos.Name = "txtApellidos";
            txtApellidos.Size = new Size(320, 31);
            txtApellidos.TabIndex = 6;
            // 
            // dtpFechaNacimiento
            // 
            dtpFechaNacimiento.Location = new Point(251, 183);
            dtpFechaNacimiento.Name = "dtpFechaNacimiento";
            dtpFechaNacimiento.Size = new Size(320, 31);
            dtpFechaNacimiento.TabIndex = 7;
            // 
            // btnPrimero
            // 
            btnPrimero.Location = new Point(67, 253);
            btnPrimero.Name = "btnPrimero";
            btnPrimero.Size = new Size(72, 68);
            btnPrimero.TabIndex = 8;
            btnPrimero.Text = "|<";
            btnPrimero.UseVisualStyleBackColor = true;
            btnPrimero.Click += btnPrimero_Click;
            // 
            // btnAnterior
            // 
            btnAnterior.Location = new Point(158, 253);
            btnAnterior.Name = "btnAnterior";
            btnAnterior.Size = new Size(72, 68);
            btnAnterior.TabIndex = 9;
            btnAnterior.Text = "<";
            btnAnterior.UseVisualStyleBackColor = true;
            btnAnterior.Click += btnAnterior_Click;
            // 
            // btnSiguiente
            // 
            btnSiguiente.Location = new Point(371, 253);
            btnSiguiente.Name = "btnSiguiente";
            btnSiguiente.Size = new Size(72, 68);
            btnSiguiente.TabIndex = 10;
            btnSiguiente.Text = ">";
            btnSiguiente.UseVisualStyleBackColor = true;
            btnSiguiente.Click += btnSiguiente_Click;
            // 
            // btnUltimo
            // 
            btnUltimo.Location = new Point(480, 253);
            btnUltimo.Name = "btnUltimo";
            btnUltimo.Size = new Size(72, 68);
            btnUltimo.TabIndex = 11;
            btnUltimo.Text = ">|";
            btnUltimo.UseVisualStyleBackColor = true;
            btnUltimo.Click += btnUltimo_Click;
            // 
            // btnIrARegistro
            // 
            btnIrARegistro.Location = new Point(371, 361);
            btnIrARegistro.Name = "btnIrARegistro";
            btnIrARegistro.Size = new Size(72, 31);
            btnIrARegistro.TabIndex = 13;
            btnIrARegistro.Text = "Ir a";
            btnIrARegistro.UseVisualStyleBackColor = true;
            btnIrARegistro.Click += btnIrARegistro_Click;
            // 
            // txtIndiceSalto
            // 
            txtIndiceSalto.Location = new Point(288, 361);
            txtIndiceSalto.Name = "txtIndiceSalto";
            txtIndiceSalto.Size = new Size(77, 31);
            txtIndiceSalto.TabIndex = 12;
            // 
            // lblIndice
            // 
            lblIndice.AutoSize = true;
            lblIndice.Location = new Point(251, 275);
            lblIndice.Name = "lblIndice";
            lblIndice.Size = new Size(62, 25);
            lblIndice.TabIndex = 14;
            lblIndice.Text = "0 de 0";
            // 
            // Form1
            // 
            AcceptButton = btnSiguiente;
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lblIndice);
            Controls.Add(txtIndiceSalto);
            Controls.Add(btnIrARegistro);
            Controls.Add(btnUltimo);
            Controls.Add(btnSiguiente);
            Controls.Add(btnAnterior);
            Controls.Add(btnPrimero);
            Controls.Add(dtpFechaNacimiento);
            Controls.Add(txtApellidos);
            Controls.Add(txtNombre);
            Controls.Add(txtID);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private TextBox txtID;
        private TextBox txtNombre;
        private TextBox txtApellidos;
        private DateTimePicker dtpFechaNacimiento;
        private Button btnPrimero;
        private Button btnAnterior;
        private Button btnSiguiente;
        private Button btnUltimo;
        private Button btnIrARegistro;
        private TextBox txtIndiceSalto;
        private Label lblIndice;
    }
}
