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
    public partial class Resultados : Form
    {
        string conexionString = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source="
        + Application.StartupPath + @"\ProyectoReina1.accdb;";
        public Resultados()
        {
            InitializeComponent();
        }
        private void FrmAdmin_Load(object sender, EventArgs e)
        {
            CargarEstado();

        }
        private void CargarEstado()
        {
            using (OleDbConnection conexion = new OleDbConnection(conexionString))
            {
                conexion.Open();

                string consulta = "SELECT TOP 1 VotacionAbierta, MostrarResultados FROM ConfiguracionSistema";
                OleDbCommand cmd = new OleDbCommand(consulta, conexion);

                OleDbDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    bool abierta = Convert.ToInt32(reader["VotacionAbierta"]) == -1;
                    bool mostrar = Convert.ToInt32(reader["MostrarResultados"]) == -1;

                    /*lblEstado.Text =
                        "Votación: " + (abierta ? "ABIERTA" : "CERRADA") +
                        "\nResultados: " + (mostrar ? "PUBLICADOS" : "OCULTOS");*/
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();

        }

        private void btnAbrirVotacion_Click(object sender, EventArgs e)
        {

        }

        private void btnCerrarVotacion_Click(object sender, EventArgs e)
        {

        }

        private void btnPublicarResultados_Click(object sender, EventArgs e)
        {
            ActualizarCampo("MostrarResultados", true);
            MessageBox.Show("Resultados publicados.");
            CargarEstado();
        }

        private void btnOcultarResultados_Click(object sender, EventArgs e)
        {
            ActualizarCampo("MostrarResultados", false);
            MessageBox.Show("Resultados ocultos.");
            CargarEstado();
        }
        private void ActualizarCampo(string campo, bool valor)
        {
            using (OleDbConnection conexion = new OleDbConnection(conexionString))
            {
                conexion.Open();

                string consulta = $"UPDATE ConfiguracionSistema SET {campo} = ?";
                OleDbCommand cmd = new OleDbCommand(consulta, conexion);

                cmd.Parameters.AddWithValue("?", valor);
                cmd.ExecuteNonQuery();
            }
        }

        private void btnVerResultados_Click(object sender, EventArgs e)
        {
            FrmResultados frm = new FrmResultados();
            frm.ShowDialog();
        }

        private void chkVotacionAbierta_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void btnAbrirVotacion_Click_1(object sender, EventArgs e)
        {
            using (OleDbConnection cn =
           new OleDbConnection(Sesion.CadenaConexion))
            {
                cn.Open();

                OleDbCommand cmd = new OleDbCommand(
                    "UPDATE EstadoVotacion SET Activa = True", cn);

                int filas = cmd.ExecuteNonQuery();

                MessageBox.Show(
                    filas > 0 ? "Votaciones ACTIVADAS" : "No se pudo activar",
                    "Estado",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
        }

        private void btnCerrarVotacion_Click_1(object sender, EventArgs e)
        {
            using (OleDbConnection cn =
           new OleDbConnection(Sesion.CadenaConexion))
            {
                cn.Open();

                OleDbCommand cmd = new OleDbCommand(
                    "UPDATE EstadoVotacion SET Activa = False", cn);

                cmd.ExecuteNonQuery();

                MessageBox.Show(
                    "Votaciones BLOQUEADAS",
                    "Estado",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
            }
        }
    }
}
