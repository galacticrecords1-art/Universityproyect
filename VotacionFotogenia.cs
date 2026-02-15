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
using static System.Collections.Specialized.BitVector32;

namespace Universityproyect
{
    public partial class VotacionFotogenia : Form
    {
        string conexionString = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source="
        + Application.StartupPath + @"\ProyectoReina1.accdb;";
        public VotacionFotogenia()
        {
            InitializeComponent();
        }

        private void VotacionFotogenia_Load(object sender, EventArgs e)
        {
            if (!Sesion.VotacionActiva())
            {
                MessageBox.Show(
                    "La votación está cerrada",
                    "Acceso denegado",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Stop);

                this.Close();
                return; // 👈 CLAVE
            }

            CargarCandidatas(); // 👈 ESTO FALTABA
        }

        private void CargarCandidatas()
        {
            using (OleDbConnection cn = new OleDbConnection(conexionString))
            {
                cn.Open();

                OleDbDataAdapter da =
                    new OleDbDataAdapter("SELECT * FROM Candidatas", cn);

                DataTable dt = new DataTable();
                da.Fill(dt);

                dataGridViewCandidatas.DataSource = dt;

                // Opcional: ocultar columnas innecesarias
                if (dataGridViewCandidatas.Columns.Contains("Foto"))
                    dataGridViewCandidatas.Columns["Foto"].Visible = false;
            }
        }

        private void dataGridViewCandidatas_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridViewCandidatas.CurrentRow == null)
                return;

            int candidataId = Convert.ToInt32(
                dataGridViewCandidatas.CurrentRow.Cells["CandidataId"].Value);

            using (OleDbConnection conexion = new OleDbConnection(conexionString))
            {
                conexion.Open();

                string consulta = @"
                SELECT Fotos.FotoId, Fotos.Titulo, Fotos.ArchivoPath
                FROM (Fotos
                INNER JOIN Albumes ON Fotos.AlbumId = Albumes.AlbumId)
                WHERE Albumes.CandidataId = ?";

                OleDbCommand cmd = new OleDbCommand(consulta, conexion);
                cmd.Parameters.AddWithValue("?", candidataId);

                OleDbDataAdapter adaptador = new OleDbDataAdapter(cmd);
                DataTable tabla = new DataTable();
                adaptador.Fill(tabla);

                dataGridViewFotos.DataSource = tabla;

                if (dataGridViewFotos.Columns.Contains("ArchivoPath"))
                    dataGridViewFotos.Columns["ArchivoPath"].Visible = false;
            }
        }
        private void dataGridViewFotos_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridViewFotos.CurrentRow == null)
                return;

            string nombreFoto = dataGridViewFotos.CurrentRow.Cells["ArchivoPath"].Value.ToString();

            string rutaCompleta = Path.Combine(Application.StartupPath, "Fotos", nombreFoto);

            if (File.Exists(rutaCompleta))
            {
                pictureBox1.Image = Image.FromFile(rutaCompleta);
                pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            }
            else
            {
                pictureBox1.Image = null;
            }
        }

        private void FrmVotacionFotogenia_Load(object sender, EventArgs e)
        {

        }

        private void btnVotar_Click(object sender, EventArgs e)
        {

        }

        private void btnVotar_Click_1(object sender, EventArgs e)
        {
            {
                if (dataGridViewFotos.CurrentRow == null)
                {
                    MessageBox.Show("Seleccione una foto para votar.");
                    return;
                }

                int fotoId = Convert.ToInt32(
                    dataGridViewFotos.CurrentRow.Cells["FotoId"].Value);

                using (OleDbConnection conexion = new OleDbConnection(conexionString))
                {
                    conexion.Open();

                    // Verificar si ya votó
                    string verificar = "SELECT COUNT(*) FROM VotosFotogenia WHERE EstudianteId = ?";
                    OleDbCommand cmdVerificar = new OleDbCommand(verificar, conexion);
                    cmdVerificar.Parameters.AddWithValue("?", Sesion.EstudianteId);

                    int existe = Convert.ToInt32(cmdVerificar.ExecuteScalar());

                    if (existe > 0)
                    {
                        MessageBox.Show("Ya has votado en Fotogenia.");
                        return;
                    }
                    // Guardar comentario si escribió algo
                    if (!string.IsNullOrWhiteSpace(txtComentario.Text))
                    {
                        string insertarComentario = @"INSERT INTO ComentariosFotogenia
                                  (FotoId, EstudianteId, Texto, FechaComentario)
                                  VALUES (?, ?, ?, ?)";

                        OleDbCommand cmdComentario = new OleDbCommand(insertarComentario, conexion);
                        cmdComentario.Parameters.AddWithValue("?", fotoId);
                        cmdComentario.Parameters.AddWithValue("?", Sesion.EstudianteId);
                        cmdComentario.Parameters.AddWithValue("?", txtComentario.Text);
                        cmdComentario.Parameters.Add("?", OleDbType.Date).Value = DateTime.Now;

                        cmdComentario.ExecuteNonQuery();

                        // Insertar voto
                        string insertar = @"INSERT INTO VotosFotogenia
                                   (EstudianteId, FotoId, FechaVoto)
                                   VALUES (?, ?, ?)";

                    OleDbCommand cmdInsertar = new OleDbCommand(insertar, conexion);
                    cmdInsertar.Parameters.AddWithValue("?", Sesion.EstudianteId);
                    cmdInsertar.Parameters.AddWithValue("?", fotoId);
                    cmdInsertar.Parameters.Add("?", OleDbType.Date).Value = DateTime.Now;

                    cmdInsertar.ExecuteNonQuery();

                    MessageBox.Show("Voto registrado correctamente.");
                    this.Close();
                    }
                }
            }
        }

        private void VerificarEstadoVotacion()
        {
            
        }



    }
}
