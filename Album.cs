using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Universityproyect
{
    public partial class Album : Form
    {
        string conexionString = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source="
    + Application.StartupPath + @"\ProyectoReina1.accdb;";

        public Album()
        {
            InitializeComponent();
        }
        private void CargarCandidatas()
        {
            using (OleDbConnection conexion = new OleDbConnection(conexionString))
            {
                conexion.Open();

                string consulta = "SELECT CandidataId, Nombres FROM Candidatas";

                OleDbDataAdapter adaptador = new OleDbDataAdapter(consulta, conexion);
                DataTable tabla = new DataTable();
                adaptador.Fill(tabla);

                cmbCandidata.DataSource = tabla;
                cmbCandidata.DisplayMember = "Nombres";
                cmbCandidata.ValueMember = "CandidataId";
            }
        }
        private void Album_Load(object sender, EventArgs e)
        {
            CargarCandidatas();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            // Validación
            if (string.IsNullOrWhiteSpace(txtTitulo.Text))
            {
                MessageBox.Show("Debe ingresar el título del álbum.");
                txtTitulo.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtDescripcion.Text))
            {
                MessageBox.Show("Debe ingresar la descripción del álbum.");
                txtDescripcion.Focus();
                return;
            }

            using (OleDbConnection conexion = new OleDbConnection(conexionString))
            {
                conexion.Open();

                string consulta = @"INSERT INTO Albumes
                (CandidataId, Titulo, Descripcion, FechaCreacion)
                VALUES (?, ?, ?, ?)";

                using (OleDbCommand comando = new OleDbCommand(consulta, conexion))
                {
                    comando.Parameters.AddWithValue("?", cmbCandidata.SelectedValue);
                    comando.Parameters.AddWithValue("?", txtTitulo.Text);
                    comando.Parameters.AddWithValue("?", txtDescripcion.Text);
                    comando.Parameters.Add("?", OleDbType.Date).Value = dateTimePicker1.Value;

                    comando.ExecuteNonQuery();
                }

                MessageBox.Show("Álbum creado correctamente 📸");

                txtTitulo.Clear();
                txtDescripcion.Clear();
                dateTimePicker1.Value = DateTime.Now;

                int candidataId = Convert.ToInt32(cmbCandidata.SelectedValue);
                CargarAlbumes(candidataId);
            }
        }
        private void CargarAlbumes(int candidataId)
        {
            using (OleDbConnection conexion = new OleDbConnection(conexionString))
            {
                conexion.Open();

                string consulta = @"SELECT AlbumId, Titulo, Descripcion, FechaCreacion
                            FROM Albumes
                            WHERE CandidataId = ?";

                OleDbDataAdapter adaptador = new OleDbDataAdapter(consulta, conexion);
                adaptador.SelectCommand.Parameters.AddWithValue("?", candidataId);

                DataTable tabla = new DataTable();
                adaptador.Fill(tabla);

                dataGridView1.DataSource = tabla;
            }

            flowLayoutPanel1.Controls.Clear();
        }

        private void cmbCandidata_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbCandidata.SelectedValue == null)
                return;

            if (int.TryParse(cmbCandidata.SelectedValue.ToString(), out int candidataId))
            {
                CargarAlbumes(candidataId);
            }
        }

        private void txtTitulo_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtDescripcion_TextChanged(object sender, EventArgs e)
        {


        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }
        private void btnAgregarFotos_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Seleccione un álbum primero");
                return;
            }

            int albumId = Convert.ToInt32(dataGridView1.CurrentRow.Cells["AlbumId"].Value);

            OpenFileDialog openFile = new OpenFileDialog();
            openFile.Multiselect = true;
            openFile.Filter = "Imagenes|*.jpg;*.png;*.jpeg";

            if (openFile.ShowDialog() == DialogResult.OK)
            {
                foreach (string ruta in openFile.FileNames)
                {
                    GuardarFoto(albumId, ruta);
                }

                MessageBox.Show("Fotos agregadas correctamente 📸");
                CargarFotos(albumId);
            }
        }
        private void GuardarFoto(int albumId, string ruta)
        {
            using (OleDbConnection conexion = new OleDbConnection(conexionString))
            {
                conexion.Open();

                string consulta = "INSERT INTO Fotos (AlbumId, ArchivoPath) VALUES (?, ?)";

                using (OleDbCommand comando = new OleDbCommand(consulta, conexion))
                {
                    comando.Parameters.AddWithValue("?", albumId);
                    comando.Parameters.AddWithValue("?", ruta);

                    comando.ExecuteNonQuery();
                }
            }
        }
        private void CargarFotos(int albumId)
        {
            flowLayoutPanel1.Controls.Clear();

            using (OleDbConnection conexion = new OleDbConnection(conexionString))
            {
                conexion.Open();

                string consulta = "SELECT ArchivoPath FROM Fotos WHERE AlbumId = ?";

                OleDbCommand comando = new OleDbCommand(consulta, conexion);
                comando.Parameters.AddWithValue("?", albumId);

                OleDbDataReader reader = comando.ExecuteReader();

                while (reader.Read())
                {
                    string ruta = reader["ArchivoPath"].ToString();

                    if (System.IO.File.Exists(ruta))
                    {
                        PictureBox pic = new PictureBox();
                        pic.Width = 120;
                        pic.Height = 120;
                        pic.SizeMode = PictureBoxSizeMode.Zoom;
                        pic.Image = Image.FromFile(ruta);

                        flowLayoutPanel1.Controls.Add(pic);
                    }
                }
            }
        }

        private void btnVisualizar_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Seleccione un álbum primero.");
                return;
            }

            int albumId = Convert.ToInt32(dataGridView1.CurrentRow.Cells["AlbumId"].Value);
            CargarFotos(albumId);
        }

        private void btnRegresar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
