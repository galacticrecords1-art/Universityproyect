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
using System.IO;


namespace Universityproyect
{
    public partial class VotacionReina : Form
    {
        public VotacionReina()
        {
            InitializeComponent();
        }
        string conexionString = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source="
        + Application.StartupPath + @"\ProyectoReina1.accdb;";

        private void FrmVotacionReina_Load(object sender, EventArgs e)
        {
            if (!Sesion.VotacionActiva())
            {
                MessageBox.Show(
                    "La votación está cerrada",
                    "Acceso denegado",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Stop);

                this.Close();
                return; // 👈 IMPORTANTE
            }

            // 👇 SI está activa, carga las candidatas
            CargarCandidatas();
        }
        private void CargarCandidatas()
        {
            using (OleDbConnection cn =
                   new OleDbConnection(conexionString)) // 👈 usa tu cadena local
            {
                cn.Open();

                OleDbDataAdapter da =
                    new OleDbDataAdapter("SELECT * FROM Candidatas", cn);

                DataTable dt = new DataTable();
                da.Fill(dt);

                dataGridView1.DataSource = dt;

                // Opcional: ocultar columna Foto si no quieres verla
                if (dataGridView1.Columns.Contains("Foto"))
                {
                    dataGridView1.Columns["Foto"].Visible = false;
                }
            }
        }
        private void btnVotar_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Seleccione una candidata.");
                return;
            }

            int candidataId = Convert.ToInt32(
                dataGridView1.CurrentRow.Cells["CandidataId"].Value);

            using (OleDbConnection conexion = new OleDbConnection(conexionString))
            {
                conexion.Open();

                // Verificar si ya votó
                string verificar = "SELECT COUNT(*) FROM Votos WHERE EstudianteId = ?";
                OleDbCommand cmdVerificar = new OleDbCommand(verificar, conexion);
                cmdVerificar.Parameters.AddWithValue("?", Sesion.EstudianteId);

                int existe = Convert.ToInt32(cmdVerificar.ExecuteScalar());

                if (existe > 0)
                {
                    MessageBox.Show("Ya has votado por Reina.");
                    return;
                }

                // Insertar voto
                string insertar = @"INSERT INTO Votos
                           (EstudianteId, CandidataId, FechaVoto)
                           VALUES (?, ?, ?)";

                OleDbCommand cmdInsertar = new OleDbCommand(insertar, conexion);
                cmdInsertar.Parameters.AddWithValue("?", Sesion.EstudianteId);
                cmdInsertar.Parameters.AddWithValue("?", candidataId);
                cmdInsertar.Parameters.Add("?", OleDbType.Date).Value = dateTimePicker1.Value;
                cmdInsertar.ExecuteNonQuery();

                // Guardar comentario si escribió
                if (!string.IsNullOrWhiteSpace(txtComentario.Text))
                {
                    string comentario = @"INSERT INTO Comentarios
                                 (CandidataId, EstudianteId, Texto, FechaComentario)
                                 VALUES (?, ?, ?, ?)";

                    OleDbCommand cmdComentario = new OleDbCommand(comentario, conexion);
                    cmdComentario.Parameters.AddWithValue("?", candidataId);
                    cmdComentario.Parameters.AddWithValue("?", Sesion.EstudianteId);
                    cmdComentario.Parameters.AddWithValue("?", txtComentario.Text);
                    cmdComentario.Parameters.Add("?", OleDbType.Date).Value = dateTimePicker1.Value;

                    cmdComentario.ExecuteNonQuery();
                }

                MessageBox.Show("Voto registrado correctamente.");
                this.Close();
            }
        }
        private void dataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                string nombreFoto = dataGridView1.CurrentRow.Cells["Foto"].Value.ToString();

                string rutaCompleta = Path.Combine(Application.StartupPath, "Fotos", nombreFoto);

                if (File.Exists(rutaCompleta))
                {
                    pictureBox1.Image = Image.FromFile(rutaCompleta);
                    pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
                }
                else
                {
                    pictureBox1.Image = null;
                    MessageBox.Show("No se encontró la imagen en: " + rutaCompleta);
                }
            }
        }

        private void VotacionReina_Load(object sender, EventArgs e)
        {
            
        }

        private void VerificarEstadoVotacion()
        {
        }


        private void pictureBox1_Click(object sender, EventArgs e)
        {
          
        }
    }
}
