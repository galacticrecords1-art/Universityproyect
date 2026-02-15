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
using System.Drawing;


namespace Universityproyect
{
    public partial class FrmResultados : Form
    {
        string conexionString = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source="
        + Application.StartupPath + @"\ProyectoReina1.accdb;";

        public FrmResultados()
        {
            InitializeComponent();
        }

        private void FrmResultados_Load(object sender, EventArgs e)
        {
            if (!Sesion.ResultadosPublicados())
            {
                MessageBox.Show(
                    "Los resultados aún no han sido publicados.",
                    "Acceso restringido",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                this.Close();
                return;
            }

            CargarResultadosReina();
            CargarResultadosFotogenia();
        }
        private void CargarResultadosReina()
        {
            using (OleDbConnection cn = new OleDbConnection(conexionString))
            {
                cn.Open();

                string consulta = @"
                SELECT 
                    C.Nombres & ' ' & C.Apellidos AS Candidata,
                    COUNT(V.VotoId) AS TotalVotos
                FROM Candidatas AS C
                LEFT JOIN Votos AS V 
                    ON C.CandidataId = V.CandidataId
                GROUP BY C.Nombres, C.Apellidos
                ORDER BY COUNT(V.VotoId) DESC;";

                OleDbDataAdapter da = new OleDbDataAdapter(consulta, cn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dataGridViewReina.DataSource = dt;
                dataGridViewReina.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                ResaltarGanadoraReina();
            }
        }

        private void ResaltarGanadoraReina()
        {
            if (dataGridViewReina.Rows.Count == 0) return;

            DataGridViewRow filaGanadora = dataGridViewReina.Rows[0];

            filaGanadora.DefaultCellStyle.BackColor = Color.Gold;
            filaGanadora.DefaultCellStyle.ForeColor = Color.Black;
            filaGanadora.DefaultCellStyle.Font =
                new Font(dataGridViewReina.Font, FontStyle.Bold);

            filaGanadora.Cells[0].Value =
                "👑 " + filaGanadora.Cells[0].Value.ToString();
        }

        private void CargarResultadosFotogenia()
        {
            using (OleDbConnection cn = new OleDbConnection(conexionString))
            {
                cn.Open();

                string consulta = @"
                SELECT 
                F.ArchivoPath,
                COUNT(V.VotoFotogeniaId) AS TotalVotos
                FROM Fotos AS F
                LEFT JOIN VotosFotogenia AS V 
                ON F.FotoId = V.FotoId
                GROUP BY F.ArchivoPath
                ORDER BY COUNT(V.VotoFotogeniaId) DESC;";

                OleDbDataAdapter da = new OleDbDataAdapter(consulta, cn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dataGridViewFotogenia.Columns.Clear();
                dataGridViewFotogenia.Rows.Clear();
                dataGridViewFotogenia.AutoGenerateColumns = false;

                // 📷 Columna Imagen GRANDE
                DataGridViewImageColumn imgCol = new DataGridViewImageColumn();
                imgCol.HeaderText = "Foto";
                imgCol.ImageLayout = DataGridViewImageCellLayout.Zoom;
                imgCol.Width = 220;
                dataGridViewFotogenia.Columns.Add(imgCol);

                // 🗳 Columna Votos
                DataGridViewTextBoxColumn votosCol = new DataGridViewTextBoxColumn();
                votosCol.HeaderText = "Total Votos";
                votosCol.Width = 100;
                votosCol.DefaultCellStyle.Alignment =
                    DataGridViewContentAlignment.MiddleCenter;
                dataGridViewFotogenia.Columns.Add(votosCol);

                dataGridViewFotogenia.RowTemplate.Height = 180;
                dataGridViewFotogenia.RowHeadersVisible = false;

                foreach (DataRow row in dt.Rows)
                {
                    Image img = null;
                    string ruta = row["ArchivoPath"].ToString();

                    if (File.Exists(ruta))
                    {
                        using (var fs = new FileStream(ruta, FileMode.Open, FileAccess.Read))
                        {
                            img = Image.FromStream(fs);
                        }
                    }

                    dataGridViewFotogenia.Rows.Add(
                        img,
                        row["TotalVotos"].ToString()
                    );
                }

                ResaltarGanadoraFotogenia();
                MostrarFotoGanadoraGrande();
            }
        }

        private void ResaltarGanadoraFotogenia()
        {
            if (dataGridViewFotogenia.Rows.Count == 0) return;

            DataGridViewRow filaGanadora = dataGridViewFotogenia.Rows[0];

            filaGanadora.DefaultCellStyle.BackColor = Color.Gold;
            filaGanadora.DefaultCellStyle.ForeColor = Color.Black;
            filaGanadora.DefaultCellStyle.Font =
                new Font(dataGridViewFotogenia.Font, FontStyle.Bold);
        }
        private void MostrarFotoGanadoraGrande()
        {
            if (dataGridViewFotogenia.Rows.Count == 0) return;
            if (pictureBoxGanadora == null) return;

            Image imgGanadora =
                (Image)dataGridViewFotogenia.Rows[0].Cells[0].Value;

            pictureBoxGanadora.Image = imgGanadora;
            pictureBoxGanadora.SizeMode = PictureBoxSizeMode.Zoom;

            if (lblGanadora != null)
            {
                lblGanadora.Text = "FOTO GANADORA";
                lblGanadora.Font = new Font("Segoe UI", 14, FontStyle.Bold);
                lblGanadora.ForeColor = Color.DarkGoldenrod;
            }
        }
        private void tabPage1_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
