namespace Universityproyect
{
    partial class VotacionReina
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
            btnVotar = new Button();
            dataGridView1 = new DataGridView();
            label1 = new Label();
            txtComentario = new TextBox();
            pictureBox1 = new PictureBox();
            dateTimePicker1 = new DateTimePicker();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // btnVotar
            // 
            btnVotar.Location = new Point(393, 249);
            btnVotar.Name = "btnVotar";
            btnVotar.Size = new Size(75, 23);
            btnVotar.TabIndex = 0;
            btnVotar.Text = "Votar";
            btnVotar.UseVisualStyleBackColor = true;
            btnVotar.Click += btnVotar_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(41, 30);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(254, 319);
            dataGridView1.TabIndex = 1;
            dataGridView1.SelectionChanged += dataGridView1_SelectionChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(301, 253);
            label1.Name = "label1";
            label1.Size = new Size(70, 15);
            label1.TabIndex = 2;
            label1.Text = "Comentario";
            // 
            // txtComentario
            // 
            txtComentario.Location = new Point(301, 282);
            txtComentario.Multiline = true;
            txtComentario.Name = "txtComentario";
            txtComentario.Size = new Size(167, 67);
            txtComentario.TabIndex = 3;
            // 
            // pictureBox1
            // 
            pictureBox1.Location = new Point(301, 30);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(167, 209);
            pictureBox1.TabIndex = 4;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBox1_Click;
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Location = new Point(543, 99);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(200, 23);
            dateTimePicker1.TabIndex = 5;
            // 
            // VotacionReina
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(dateTimePicker1);
            Controls.Add(pictureBox1);
            Controls.Add(txtComentario);
            Controls.Add(label1);
            Controls.Add(dataGridView1);
            Controls.Add(btnVotar);
            Name = "VotacionReina";
            Text = "VotacionReina";
            Load += FrmVotacionReina_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnVotar;
        private DataGridView dataGridView1;
        private Label label1;
        private TextBox txtComentario;
        private PictureBox pictureBox1;
        private DateTimePicker dateTimePicker1;
    }
}