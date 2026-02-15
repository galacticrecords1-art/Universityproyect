namespace Universityproyect
{
    partial class EstudianteM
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
            btnRegistro = new Button();
            btnvotareina = new Button();
            btnvotofoto = new Button();
            SuspendLayout();
            // 
            // button1
            // 
            button1.Location = new Point(353, 250);
            button1.Name = "button1";
            button1.Size = new Size(75, 23);
            button1.TabIndex = 0;
            button1.Text = "Retroceder";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // btnRegistro
            // 
            btnRegistro.Location = new Point(56, 37);
            btnRegistro.Name = "btnRegistro";
            btnRegistro.Size = new Size(75, 41);
            btnRegistro.TabIndex = 1;
            btnRegistro.Text = "Registro";
            btnRegistro.UseVisualStyleBackColor = true;
            btnRegistro.Click += btnGuardar_Click;
            // 
            // btnvotareina
            // 
            btnvotareina.Location = new Point(56, 94);
            btnvotareina.Name = "btnvotareina";
            btnvotareina.Size = new Size(75, 41);
            btnvotareina.TabIndex = 2;
            btnvotareina.Text = "Votación Reina";
            btnvotareina.UseVisualStyleBackColor = true;
            btnvotareina.Click += btnvotareina_Click;
            // 
            // btnvotofoto
            // 
            btnvotofoto.Location = new Point(56, 151);
            btnvotofoto.Name = "btnvotofoto";
            btnvotofoto.Size = new Size(75, 41);
            btnvotofoto.TabIndex = 3;
            btnvotofoto.Text = "Votación Fotogenia";
            btnvotofoto.UseVisualStyleBackColor = true;
            btnvotofoto.Click += btnvotofoto_Click;
            // 
            // EstudianteM
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(514, 306);
            Controls.Add(btnvotofoto);
            Controls.Add(btnvotareina);
            Controls.Add(btnRegistro);
            Controls.Add(button1);
            Name = "EstudianteM";
            Text = "Estudiante";
            ResumeLayout(false);
        }

        #endregion

        private Button button1;
        private Button btnRegistro;
        private Button btnvotareina;
        private Button btnvotofoto;
    }
}