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
    public partial class RegistroE : Form
    {

        string conexionString = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source="
        + Application.StartupPath + @"\ProyectoReina1.accdb;";
        public RegistroE()
        {
            InitializeComponent();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMatricula.Text) ||
        string.IsNullOrWhiteSpace(txtNombres.Text) ||
        string.IsNullOrWhiteSpace(txtApellidos.Text) ||
        string.IsNullOrWhiteSpace(txtCorreo.Text))
            {
                MessageBox.Show("Complete todos los campos.");
                return;
            }

            using (OleDbConnection conexion = new OleDbConnection(conexionString))
            {
                conexion.Open();

                string consulta = @"INSERT INTO Estudiantes 
                           (Matricula, Nombres, Apellidos, Correo, FechaRegistro)
                           VALUES (?, ?, ?,?,?)";

                OleDbCommand comando = new OleDbCommand(consulta, conexion);

                comando.Parameters.AddWithValue("?", txtMatricula.Text);
                comando.Parameters.AddWithValue("?", txtNombres.Text);
                comando.Parameters.AddWithValue("?", txtApellidos.Text);
                comando.Parameters.AddWithValue("?", txtCorreo.Text);
                comando.Parameters.Add("?", OleDbType.Date).Value = dateTimePicker1.Value;

                try
                {
                    comando.ExecuteNonQuery();
                    MessageBox.Show("Registro exitoso.");
                    this.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error real: " + ex.Message);
                }
                this.Hide();
            }
        }
    }
}
