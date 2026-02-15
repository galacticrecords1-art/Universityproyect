namespace Universityproyect
{
    partial class Album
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
            cmbCandidata = new ComboBox();
            txtTitulo = new TextBox();
            txtDescripcion = new TextBox();
            dateTimePicker1 = new DateTimePicker();
            btnGuardar = new Button();
            dataGridView1 = new DataGridView();
            btnAgregarFotos = new Button();
            flowLayoutPanel1 = new FlowLayoutPanel();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            btnVisualizar = new Button();
            btnRegresar = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // cmbCandidata
            // 
            cmbCandidata.FormattingEnabled = true;
            cmbCandidata.Location = new Point(189, 22);
            cmbCandidata.Name = "cmbCandidata";
            cmbCandidata.Size = new Size(121, 23);
            cmbCandidata.TabIndex = 0;
            cmbCandidata.SelectedIndexChanged += cmbCandidata_SelectedIndexChanged;
            // 
            // txtTitulo
            // 
            txtTitulo.Location = new Point(189, 62);
            txtTitulo.Name = "txtTitulo";
            txtTitulo.Size = new Size(121, 23);
            txtTitulo.TabIndex = 1;
            txtTitulo.TextChanged += txtTitulo_TextChanged;
            // 
            // txtDescripcion
            // 
            txtDescripcion.Location = new Point(189, 102);
            txtDescripcion.Name = "txtDescripcion";
            txtDescripcion.Size = new Size(121, 23);
            txtDescripcion.TabIndex = 2;
            txtDescripcion.TextChanged += txtDescripcion_TextChanged;
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Location = new Point(41, 131);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(200, 23);
            dateTimePicker1.TabIndex = 3;
            dateTimePicker1.ValueChanged += dateTimePicker1_ValueChanged;
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(41, 209);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(75, 23);
            btnGuardar.TabIndex = 4;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(347, 18);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(357, 225);
            dataGridView1.TabIndex = 5;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // btnAgregarFotos
            // 
            btnAgregarFotos.Location = new Point(137, 209);
            btnAgregarFotos.Name = "btnAgregarFotos";
            btnAgregarFotos.Size = new Size(75, 23);
            btnAgregarFotos.TabIndex = 6;
            btnAgregarFotos.Text = "Agregar";
            btnAgregarFotos.UseVisualStyleBackColor = true;
            btnAgregarFotos.Click += btnAgregarFotos_Click;
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.Location = new Point(347, 264);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(357, 174);
            flowLayoutPanel1.TabIndex = 7;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(41, 25);
            label1.Name = "label1";
            label1.Size = new Size(124, 15);
            label1.TabIndex = 8;
            label1.Text = "Seleccionar Candidata";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(41, 65);
            label2.Name = "label2";
            label2.Size = new Size(95, 15);
            label2.TabIndex = 9;
            label2.Text = "Titulo del Album";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(41, 105);
            label3.Name = "label3";
            label3.Size = new Size(127, 15);
            label3.TabIndex = 10;
            label3.Text = "Descripcion del Album";
            // 
            // btnVisualizar
            // 
            btnVisualizar.Location = new Point(235, 209);
            btnVisualizar.Name = "btnVisualizar";
            btnVisualizar.Size = new Size(75, 23);
            btnVisualizar.TabIndex = 11;
            btnVisualizar.Text = "Visualizar";
            btnVisualizar.UseVisualStyleBackColor = true;
            btnVisualizar.Click += btnVisualizar_Click;
            // 
            // btnRegresar
            // 
            btnRegresar.Location = new Point(41, 264);
            btnRegresar.Name = "btnRegresar";
            btnRegresar.Size = new Size(75, 23);
            btnRegresar.TabIndex = 12;
            btnRegresar.Text = "Regresar";
            btnRegresar.UseVisualStyleBackColor = true;
            btnRegresar.Click += btnRegresar_Click;
            // 
            // Album
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnRegresar);
            Controls.Add(btnVisualizar);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(flowLayoutPanel1);
            Controls.Add(btnAgregarFotos);
            Controls.Add(dataGridView1);
            Controls.Add(btnGuardar);
            Controls.Add(dateTimePicker1);
            Controls.Add(txtDescripcion);
            Controls.Add(txtTitulo);
            Controls.Add(cmbCandidata);
            Name = "Album";
            Text = "Albun";
            Load += Album_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cmbCandidata;
        private TextBox txtTitulo;
        private TextBox txtDescripcion;
        private DateTimePicker dateTimePicker1;
        private Button btnGuardar;
        private DataGridView dataGridView1;
        private Button btnAgregarFotos;
        private FlowLayoutPanel flowLayoutPanel1;
        private Label label1;
        private Label label2;
        private Label label3;
        private Button btnVisualizar;
        private Button btnRegresar;
    }
}