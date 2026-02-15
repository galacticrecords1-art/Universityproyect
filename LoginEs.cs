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
    public partial class LoginEs : Form
    {
        string conexionString = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source="
        + Application.StartupPath + @"\ProyectoReina1.accdb;";

        public LoginEs()
        {
            InitializeComponent();
        }

        private void btnIngresar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMatricula.Text))
            {
                MessageBox.Show("Ingrese su matrícula.");
                return;
            }

            using (OleDbConnection conexion = new OleDbConnection(conexionString))
            {
                conexion.Open();

                string consulta = "SELECT EstudianteId, Nombres, Apellidos FROM Estudiantes WHERE Matricula = ?";

                OleDbCommand comando = new OleDbCommand(consulta, conexion);
                comando.Parameters.AddWithValue("?", txtMatricula.Text);

                OleDbDataReader reader = comando.ExecuteReader();

                if (reader.Read())
                {
                    Sesion.EstudianteId = Convert.ToInt32(reader["EstudianteId"]);
                    Sesion.NombreCompleto =
                        reader["Nombres"].ToString() + " " +
                        reader["Apellidos"].ToString();

                    MessageBox.Show("Bienvenido " + Sesion.NombreCompleto);

                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Matrícula no encontrada.");
                }
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
