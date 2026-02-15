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
    public partial class Candidatas : Form
    {
        public Candidatas()
        {
            InitializeComponent();
        }
        string conexionString = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source="
        + Application.StartupPath + @"\ProyectoReina1.accdb;";
        string cedulaSeleccionada = "";


        private void button3_Click(object sender, EventArgs e)
        {
            Inscripcion frm = new Inscripcion();

            frm.FormClosed += (s, args) =>
            {
                this.Show();
                CargarCandidatas(); 
            };

            frm.Show();
            this.Hide();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            CargarCandidatas();
            MessageBox.Show("Tabla actualizada correctamente.");
        }
        private void CargarCandidatas()
        {
            using (OleDbConnection conexion = new OleDbConnection(conexionString))
            {
                string consulta = "SELECT * FROM Candidatas";

                OleDbDataAdapter adaptador = new OleDbDataAdapter(consulta, conexion);
                DataTable tabla = new DataTable();
                adaptador.Fill(tabla);

                dataGridView1.DataSource = tabla;
            }
        }
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }
        private void Candidatas_Load(object sender, EventArgs e)
        {
            CargarCandidatas();
        }
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                cedulaSeleccionada = dataGridView1.CurrentRow.Cells["Cedula"].Value.ToString();
            }
        }


        private void button2_Click(object sender, EventArgs e)
        {
            using (OleDbConnection conexion = new OleDbConnection(conexionString))
            {
                string consulta = "SELECT * FROM Candidatas WHERE Nombres LIKE ? OR Cedula LIKE ?";

                OleDbCommand comando = new OleDbCommand(consulta, conexion);
                comando.Parameters.AddWithValue("?", "%" + txtBuscar.Text + "%");
                comando.Parameters.AddWithValue("?", "%" + txtBuscar.Text + "%");

                OleDbDataAdapter adaptador = new OleDbDataAdapter(comando);
                DataTable tabla = new DataTable();
                adaptador.Fill(tabla);

                dataGridView1.DataSource = tabla;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(cedulaSeleccionada))
            {
                Inscripcion frm = new Inscripcion(cedulaSeleccionada);

                frm.FormClosed += (s, args) =>
                {
                    this.Show();
                    CargarCandidatas();
                };

                frm.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Seleccione una candidata primero.");
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                string cedula = dataGridView1.CurrentRow.Cells["Cedula"].Value.ToString();

                using (OleDbConnection conexion = new OleDbConnection(conexionString))
                {
                    conexion.Open();

                    string consulta = "DELETE FROM Candidatas WHERE Cedula = ?";

                    OleDbCommand comando = new OleDbCommand(consulta, conexion);
                    comando.Parameters.AddWithValue("?", cedula);

                    comando.ExecuteNonQuery();
                }

                MessageBox.Show("Candidata eliminada correctamente");

                CargarCandidatas();
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
