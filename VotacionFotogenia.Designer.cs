namespace Universityproyect
{
    partial class VotacionFotogenia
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
            dateTimePicker1 = new DateTimePicker();
            pictureBox1 = new PictureBox();
            txtComentario = new TextBox();
            label1 = new Label();
            dataGridViewCandidatas = new DataGridView();
            btnVotar = new Button();
            dataGridViewFotos = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewCandidatas).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewFotos).BeginInit();
            SuspendLayout();
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Location = new Point(588, 80);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(200, 23);
            dateTimePicker1.TabIndex = 11;
            // 
            // pictureBox1
            // 
            pictureBox1.Location = new Point(584, 176);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(167, 209);
            pictureBox1.TabIndex = 10;
            pictureBox1.TabStop = false;
            // 
            // txtComentario
            // 
            txtComentario.Location = new Point(309, 318);
            txtComentario.Multiline = true;
            txtComentario.Name = "txtComentario";
            txtComentario.Size = new Size(167, 67);
            txtComentario.TabIndex = 9;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(309, 289);
            label1.Name = "label1";
            label1.Size = new Size(70, 15);
            label1.TabIndex = 8;
            label1.Text = "Comentario";
            // 
            // dataGridViewCandidatas
            // 
            dataGridViewCandidatas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCandidatas.Location = new Point(49, 66);
            dataGridViewCandidatas.Name = "dataGridViewCandidatas";
            dataGridViewCandidatas.Size = new Size(254, 319);
            dataGridViewCandidatas.TabIndex = 7;
            dataGridViewCandidatas.SelectionChanged += dataGridViewCandidatas_SelectionChanged;
            // 
            // btnVotar
            // 
            btnVotar.Location = new Point(401, 285);
            btnVotar.Name = "btnVotar";
            btnVotar.Size = new Size(75, 23);
            btnVotar.TabIndex = 6;
            btnVotar.Text = "Votar";
            btnVotar.UseVisualStyleBackColor = true;
            btnVotar.Click += btnVotar_Click_1;
            // 
            // dataGridViewFotos
            // 
            dataGridViewFotos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewFotos.Location = new Point(309, 66);
            dataGridViewFotos.Name = "dataGridViewFotos";
            dataGridViewFotos.Size = new Size(240, 213);
            dataGridViewFotos.TabIndex = 12;
            dataGridViewFotos.SelectionChanged += dataGridViewFotos_SelectionChanged;
            // 
            // VotacionFotogenia
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(dataGridViewFotos);
            Controls.Add(dateTimePicker1);
            Controls.Add(pictureBox1);
            Controls.Add(txtComentario);
            Controls.Add(label1);
            Controls.Add(dataGridViewCandidatas);
            Controls.Add(btnVotar);
            Name = "VotacionFotogenia";
            Text = "VotacionFotogenia";
            Load += VotacionFotogenia_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewCandidatas).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewFotos).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DateTimePicker dateTimePicker1;
        private PictureBox pictureBox1;
        private TextBox txtComentario;
        private Label label1;
        private DataGridView dataGridViewCandidatas;
        private Button btnVotar;
        private DataGridView dataGridViewFotos;
    }
}