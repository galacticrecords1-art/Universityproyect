namespace Universityproyect
{
    partial class FrmResultados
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
            tabControl1 = new TabControl();
            tabPage1 = new TabPage();
            dataGridViewReina = new DataGridView();
            tabPage2 = new TabPage();
            dataGridViewFotogenia = new DataGridView();
            pictureBoxGanadora = new PictureBox();
            lblGanadora = new Label();
            button2 = new Button();
            tabControl1.SuspendLayout();
            tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewReina).BeginInit();
            tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewFotogenia).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBoxGanadora).BeginInit();
            SuspendLayout();
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabPage1);
            tabControl1.Controls.Add(tabPage2);
            tabControl1.Location = new Point(26, 38);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(455, 359);
            tabControl1.TabIndex = 0;
            // 
            // tabPage1
            // 
            tabPage1.Controls.Add(dataGridViewReina);
            tabPage1.Location = new Point(4, 24);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(447, 331);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "Reina";
            tabPage1.UseVisualStyleBackColor = true;
            tabPage1.Click += tabPage1_Click;
            // 
            // dataGridViewReina
            // 
            dataGridViewReina.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewReina.Location = new Point(17, 17);
            dataGridViewReina.Name = "dataGridViewReina";
            dataGridViewReina.Size = new Size(411, 292);
            dataGridViewReina.TabIndex = 0;
            // 
            // tabPage2
            // 
            tabPage2.Controls.Add(dataGridViewFotogenia);
            tabPage2.Location = new Point(4, 24);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(447, 331);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "Fotogenia";
            tabPage2.UseVisualStyleBackColor = true;
            // 
            // dataGridViewFotogenia
            // 
            dataGridViewFotogenia.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewFotogenia.Location = new Point(6, 6);
            dataGridViewFotogenia.Name = "dataGridViewFotogenia";
            dataGridViewFotogenia.Size = new Size(435, 319);
            dataGridViewFotogenia.TabIndex = 0;
            // 
            // pictureBoxGanadora
            // 
            pictureBoxGanadora.Location = new Point(504, 62);
            pictureBoxGanadora.Name = "pictureBoxGanadora";
            pictureBoxGanadora.Size = new Size(273, 309);
            pictureBoxGanadora.TabIndex = 1;
            pictureBoxGanadora.TabStop = false;
            // 
            // lblGanadora
            // 
            lblGanadora.AutoSize = true;
            lblGanadora.Location = new Point(504, 378);
            lblGanadora.Name = "lblGanadora";
            lblGanadora.Size = new Size(38, 15);
            lblGanadora.TabIndex = 2;
            lblGanadora.Text = "label1";
            // 
            // button2
            // 
            button2.Location = new Point(26, 403);
            button2.Name = "button2";
            button2.Size = new Size(75, 23);
            button2.TabIndex = 19;
            button2.Text = "Atras";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // FrmResultados
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(button2);
            Controls.Add(lblGanadora);
            Controls.Add(pictureBoxGanadora);
            Controls.Add(tabControl1);
            Name = "FrmResultados";
            Text = "FrmResultados";
            Load += FrmResultados_Load;
            tabControl1.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewReina).EndInit();
            tabPage2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewFotogenia).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBoxGanadora).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TabControl tabControl1;
        private TabPage tabPage1;
        private TabPage tabPage2;
        private DataGridView dataGridViewReina;
        private DataGridView dataGridViewFotogenia;
        private PictureBox pictureBoxGanadora;
        private Label lblGanadora;
        private Button button2;
    }
}