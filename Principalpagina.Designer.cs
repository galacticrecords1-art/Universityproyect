namespace Universityproyect
{
    partial class PrincialPagina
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
            administradorM = new Button();
            button2 = new Button();
            button4 = new Button();
            btnCerrar = new Button();
            SuspendLayout();
            // 
            // administradorM
            // 
            administradorM.Location = new Point(172, 77);
            administradorM.Name = "administradorM";
            administradorM.Size = new Size(109, 60);
            administradorM.TabIndex = 0;
            administradorM.Text = "Modo Administrador";
            administradorM.UseVisualStyleBackColor = true;
            administradorM.Click += button1_Click;
            // 
            // button2
            // 
            button2.Location = new Point(172, 240);
            button2.Name = "button2";
            button2.Size = new Size(109, 60);
            button2.TabIndex = 1;
            button2.Text = "Ver Resultados";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // button4
            // 
            button4.Location = new Point(172, 164);
            button4.Name = "button4";
            button4.Size = new Size(109, 60);
            button4.TabIndex = 3;
            button4.Text = "Modo Estudiante";
            button4.UseVisualStyleBackColor = true;
            button4.Click += button4_Click;
            // 
            // btnCerrar
            // 
            btnCerrar.Location = new Point(172, 321);
            btnCerrar.Name = "btnCerrar";
            btnCerrar.Size = new Size(109, 60);
            btnCerrar.TabIndex = 4;
            btnCerrar.Text = "Cerrar el Programa";
            btnCerrar.UseVisualStyleBackColor = true;
            btnCerrar.Click += btnCerrar_Click;
            // 
            // PrincialPagina
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(465, 450);
            Controls.Add(btnCerrar);
            Controls.Add(button4);
            Controls.Add(button2);
            Controls.Add(administradorM);
            Name = "PrincialPagina";
            Text = "Pagina Principal";
            ResumeLayout(false);
        }

        #endregion

        private Button administradorM;
        private Button button2;
        private Button button4;
        private Button btnCerrar;
    }
}
