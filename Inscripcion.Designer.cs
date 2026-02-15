namespace Universityproyect
{
    partial class Inscripcion
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            txtCedula = new TextBox();
            txtApellido = new TextBox();
            txtNombre = new TextBox();
            label1 = new Label();
            dateTimePicker1 = new DateTimePicker();
            pictureBoxFoto = new PictureBox();
            button1 = new Button();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            txtCarrera = new TextBox();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            txtSemestre = new TextBox();
            label10 = new Label();
            button2 = new Button();
            label9 = new Label();
            txtHabilidades = new TextBox();
            label11 = new Label();
            txtPasatiempo = new TextBox();
            label12 = new Label();
            txtIntereses = new TextBox();
            label13 = new Label();
            txtAspiraciones = new TextBox();
            chkActiva = new CheckBox();
            btnSeleccionarFoto = new Button();
            openFileDialog1 = new OpenFileDialog();
            ((System.ComponentModel.ISupportInitialize)pictureBoxFoto).BeginInit();
            SuspendLayout();
            // 
            // txtCedula
            // 
            txtCedula.Location = new Point(372, 49);
            txtCedula.Name = "txtCedula";
            txtCedula.Size = new Size(100, 23);
            txtCedula.TabIndex = 0;
            txtCedula.TextChanged += textBox1_TextChanged;
            // 
            // txtApellido
            // 
            txtApellido.Location = new Point(372, 153);
            txtApellido.Name = "txtApellido";
            txtApellido.Size = new Size(100, 23);
            txtApellido.TabIndex = 1;
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(372, 104);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(100, 23);
            txtNombre.TabIndex = 2;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(172, 16);
            label1.Name = "label1";
            label1.Size = new Size(96, 15);
            label1.TabIndex = 3;
            label1.Text = "Datos Personales";
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Location = new Point(372, 199);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(136, 23);
            dateTimePicker1.TabIndex = 4;
            // 
            // pictureBoxFoto
            // 
            pictureBoxFoto.Location = new Point(12, 40);
            pictureBoxFoto.Name = "pictureBoxFoto";
            pictureBoxFoto.Size = new Size(205, 182);
            pictureBoxFoto.TabIndex = 5;
            pictureBoxFoto.TabStop = false;
            // 
            // button1
            // 
            button1.Location = new Point(372, 514);
            button1.Name = "button1";
            button1.Size = new Size(75, 23);
            button1.TabIndex = 6;
            button1.Text = "Guardar";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(286, 49);
            label2.Name = "label2";
            label2.Size = new Size(21, 15);
            label2.TabIndex = 7;
            label2.Text = "CI:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(281, 156);
            label3.Name = "label3";
            label3.Size = new Size(59, 15);
            label3.TabIndex = 8;
            label3.Text = "Apellidos:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(281, 107);
            label4.Name = "label4";
            label4.Size = new Size(59, 15);
            label4.TabIndex = 9;
            label4.Text = "Nombres:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(281, 199);
            label5.Name = "label5";
            label5.Size = new Size(79, 15);
            label5.TabIndex = 10;
            label5.Text = "F.nacimiento:";
            // 
            // txtCarrera
            // 
            txtCarrera.Location = new Point(87, 263);
            txtCarrera.Name = "txtCarrera";
            txtCarrera.Size = new Size(100, 23);
            txtCarrera.TabIndex = 11;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(23, 266);
            label6.Name = "label6";
            label6.Size = new Size(48, 15);
            label6.TabIndex = 12;
            label6.Text = "Carrera:";
            label6.Click += label6_Click;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(163, 245);
            label7.Name = "label7";
            label7.Size = new Size(105, 15);
            label7.TabIndex = 13;
            label7.Text = "Datos Academicos";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(23, 310);
            label8.Name = "label8";
            label8.Size = new Size(55, 15);
            label8.TabIndex = 15;
            label8.Text = "Semestre";
            // 
            // txtSemestre
            // 
            txtSemestre.Location = new Point(87, 307);
            txtSemestre.Name = "txtSemestre";
            txtSemestre.Size = new Size(100, 23);
            txtSemestre.TabIndex = 14;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(198, 339);
            label10.Name = "label10";
            label10.Size = new Size(34, 15);
            label10.TabIndex = 17;
            label10.Text = "Perfil";
            label10.Click += label10_Click;
            // 
            // button2
            // 
            button2.Location = new Point(112, 514);
            button2.Name = "button2";
            button2.Size = new Size(75, 23);
            button2.TabIndex = 18;
            button2.Text = "Atras";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(12, 386);
            label9.Name = "label9";
            label9.Size = new Size(69, 15);
            label9.TabIndex = 20;
            label9.Text = "Habilidades";
            // 
            // txtHabilidades
            // 
            txtHabilidades.Location = new Point(87, 383);
            txtHabilidades.Name = "txtHabilidades";
            txtHabilidades.Size = new Size(100, 23);
            txtHabilidades.TabIndex = 19;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(9, 431);
            label11.Name = "label11";
            label11.Size = new Size(69, 15);
            label11.TabIndex = 22;
            label11.Text = "Pasatiempo";
            // 
            // txtPasatiempo
            // 
            txtPasatiempo.Location = new Point(87, 428);
            txtPasatiempo.Name = "txtPasatiempo";
            txtPasatiempo.Size = new Size(100, 23);
            txtPasatiempo.TabIndex = 21;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(281, 386);
            label12.Name = "label12";
            label12.Size = new Size(53, 15);
            label12.TabIndex = 24;
            label12.Text = "Intereses";
            // 
            // txtIntereses
            // 
            txtIntereses.Location = new Point(372, 383);
            txtIntereses.Name = "txtIntereses";
            txtIntereses.Size = new Size(100, 23);
            txtIntereses.TabIndex = 23;
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Location = new Point(281, 431);
            label13.Name = "label13";
            label13.Size = new Size(74, 15);
            label13.TabIndex = 26;
            label13.Text = "Aspiraciones";
            label13.Click += label13_Click;
            // 
            // txtAspiraciones
            // 
            txtAspiraciones.Location = new Point(372, 428);
            txtAspiraciones.Name = "txtAspiraciones";
            txtAspiraciones.Size = new Size(100, 23);
            txtAspiraciones.TabIndex = 25;
            // 
            // chkActiva
            // 
            chkActiva.AutoSize = true;
            chkActiva.Location = new Point(327, 257);
            chkActiva.Name = "chkActiva";
            chkActiva.Size = new Size(59, 19);
            chkActiva.TabIndex = 27;
            chkActiva.Text = "Activa";
            chkActiva.UseVisualStyleBackColor = true;
            // 
            // btnSeleccionarFoto
            // 
            btnSeleccionarFoto.Location = new Point(16, 234);
            btnSeleccionarFoto.Name = "btnSeleccionarFoto";
            btnSeleccionarFoto.Size = new Size(75, 23);
            btnSeleccionarFoto.TabIndex = 28;
            btnSeleccionarFoto.Text = "Seleccionar";
            btnSeleccionarFoto.UseVisualStyleBackColor = true;
            btnSeleccionarFoto.Click += btnSeleccionarFoto_Click;
            // 
            // openFileDialog1
            // 
            openFileDialog1.FileName = "openFileDialog1";
            // 
            // Inscripcion
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(531, 549);
            Controls.Add(btnSeleccionarFoto);
            Controls.Add(chkActiva);
            Controls.Add(label13);
            Controls.Add(txtAspiraciones);
            Controls.Add(label12);
            Controls.Add(txtIntereses);
            Controls.Add(label11);
            Controls.Add(txtPasatiempo);
            Controls.Add(label9);
            Controls.Add(txtHabilidades);
            Controls.Add(button2);
            Controls.Add(label10);
            Controls.Add(label8);
            Controls.Add(txtSemestre);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(txtCarrera);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(button1);
            Controls.Add(pictureBoxFoto);
            Controls.Add(dateTimePicker1);
            Controls.Add(label1);
            Controls.Add(txtNombre);
            Controls.Add(txtApellido);
            Controls.Add(txtCedula);
            Name = "Inscripcion";
            Text = "Inscripcion";
            ((System.ComponentModel.ISupportInitialize)pictureBoxFoto).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtCedula;
        private TextBox txtApellido;
        private TextBox txtNombre;
        private Label label1;
        private DateTimePicker dateTimePicker1;
        private PictureBox pictureBoxFoto;
        private Button button1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private TextBox txtCarrera;
        private Label label6;
        private Label label7;
        private Label label8;
        private TextBox txtSemestre;
        private Label label10;
        private Button button2;
        private Label label9;
        private TextBox txtHabilidades;
        private Label label11;
        private TextBox txtPasatiempo;
        private Label label12;
        private TextBox txtIntereses;
        private Label label13;
        private TextBox txtAspiraciones;
        private CheckBox chkActiva;
        private Button btnSeleccionarFoto;
        private OpenFileDialog openFileDialog1;
    }
}