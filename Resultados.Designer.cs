namespace Universityproyect
{
    partial class Resultados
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
            button1 = new Button();
            btnPublicarResultados = new Button();
            btnOcultarResultados = new Button();
            btnVerResultados = new Button();
            btnAbrirVotacion = new Button();
            btnCerrarVotacion = new Button();
            SuspendLayout();
            // 
            // button1
            // 
            button1.Location = new Point(394, 365);
            button1.Name = "button1";
            button1.Size = new Size(75, 23);
            button1.TabIndex = 0;
            button1.Text = "Retroceder";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // btnPublicarResultados
            // 
            btnPublicarResultados.Location = new Point(36, 155);
            btnPublicarResultados.Name = "btnPublicarResultados";
            btnPublicarResultados.Size = new Size(131, 56);
            btnPublicarResultados.TabIndex = 3;
            btnPublicarResultados.Text = "Publicar Resultados";
            btnPublicarResultados.UseVisualStyleBackColor = true;
            btnPublicarResultados.Click += btnPublicarResultados_Click;
            // 
            // btnOcultarResultados
            // 
            btnOcultarResultados.Location = new Point(36, 217);
            btnOcultarResultados.Name = "btnOcultarResultados";
            btnOcultarResultados.Size = new Size(131, 71);
            btnOcultarResultados.TabIndex = 4;
            btnOcultarResultados.Text = "Ocultar Resultados";
            btnOcultarResultados.UseVisualStyleBackColor = true;
            btnOcultarResultados.Click += btnOcultarResultados_Click;
            // 
            // btnVerResultados
            // 
            btnVerResultados.Location = new Point(203, 41);
            btnVerResultados.Name = "btnVerResultados";
            btnVerResultados.Size = new Size(98, 51);
            btnVerResultados.TabIndex = 5;
            btnVerResultados.Text = "Ver Resultados";
            btnVerResultados.UseVisualStyleBackColor = true;
            btnVerResultados.Click += btnVerResultados_Click;
            // 
            // btnAbrirVotacion
            // 
            btnAbrirVotacion.Location = new Point(36, 41);
            btnAbrirVotacion.Name = "btnAbrirVotacion";
            btnAbrirVotacion.Size = new Size(131, 51);
            btnAbrirVotacion.TabIndex = 7;
            btnAbrirVotacion.Text = "Abrir Votacion";
            btnAbrirVotacion.UseVisualStyleBackColor = true;
            btnAbrirVotacion.Click += btnAbrirVotacion_Click_1;
            // 
            // btnCerrarVotacion
            // 
            btnCerrarVotacion.Location = new Point(36, 98);
            btnCerrarVotacion.Name = "btnCerrarVotacion";
            btnCerrarVotacion.Size = new Size(131, 51);
            btnCerrarVotacion.TabIndex = 8;
            btnCerrarVotacion.Text = "Cerrar Votacion";
            btnCerrarVotacion.UseVisualStyleBackColor = true;
            btnCerrarVotacion.Click += btnCerrarVotacion_Click_1;
            // 
            // Resultados
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(515, 412);
            Controls.Add(btnCerrarVotacion);
            Controls.Add(btnAbrirVotacion);
            Controls.Add(btnVerResultados);
            Controls.Add(btnOcultarResultados);
            Controls.Add(btnPublicarResultados);
            Controls.Add(button1);
            Name = "Resultados";
            Text = "Resultados";
            Load += FrmAdmin_Load;
            ResumeLayout(false);
        }

        #endregion

        private Button button1;
        private Button btnPublicarResultados;
        private Button btnOcultarResultados;
        private Button btnVerResultados;
        private Button btnAbrirVotacion;
        private Button btnCerrarVotacion;
    }
}