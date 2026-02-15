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

    public partial class Inscripcion : Form
    {
        private string cedulaEditar = "";
        private bool modoEdicion = false;
        public Inscripcion()
        {
            InitializeComponent();
        }

        public Inscripcion(string cedula)
        {
            InitializeComponent();
            cedulaEditar = cedula;
            modoEdicion = true;
        }

        string conexionString = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source="
        + Application.StartupPath + @"\ProyectoReina1.accdb;";
      

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void label10_Click(object sender, EventArgs e)
        {

        }

        private void label11_Click(object sender, EventArgs e)
        {

        }

        private void label13_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private string nombreImagen = "";
        private void btnSeleccionarFoto_Click(object sender, EventArgs e)
        {
            openFileDialog1.Filter = "Archivos de imagen|*.jpg;*.jpeg;*.png";

            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                pictureBoxFoto.Image = Image.FromFile(openFileDialog1.FileName);
                nombreImagen = Path.GetFileName(openFileDialog1.FileName);
            }
        }
        private void LimpiarCampos()
        {
            txtCedula.Clear();
            txtNombre.Clear();
            txtApellido.Clear();
            txtCarrera.Clear();
            txtSemestre.Clear();
            txtPasatiempo.Clear();
            txtHabilidades.Clear();
            txtIntereses.Clear();
            txtAspiraciones.Clear();

            chkActiva.Checked = false;

            dateTimePicker1.Value = DateTime.Now;

            pictureBoxFoto.Image = null;

            txtCedula.Focus();
        }
        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                using (OleDbConnection conexion = new OleDbConnection(conexionString))
                {
                    conexion.Open();

                    if (modoEdicion) // 🔥 SI ESTAMOS EDITANDO
                    {
                        string consulta = @"UPDATE Candidatas SET
                    Nombres = ?,
                    Apellidos = ?,
                    Carrera = ?,
                    Semestre = ?,
                    FechaRegistro = ?,
                    Pasatiempos = ?,
                    Habilidades = ?,
                    Intereses = ?,
                    Aspiraciones = ?,
                    Activa = ?,
                    Foto = ?
                    WHERE Cedula = ?";

                        using (OleDbCommand comando = new OleDbCommand(consulta, conexion))
                        {
                            comando.Parameters.AddWithValue("?", txtNombre.Text);
                            comando.Parameters.AddWithValue("?", txtApellido.Text);
                            comando.Parameters.AddWithValue("?", txtCarrera.Text);
                            comando.Parameters.AddWithValue("?", txtSemestre.Text);

                            comando.Parameters.Add("?", OleDbType.Date).Value = dateTimePicker1.Value;

                            comando.Parameters.AddWithValue("?", txtPasatiempo.Text);
                            comando.Parameters.AddWithValue("?", txtHabilidades.Text);
                            comando.Parameters.AddWithValue("?", txtIntereses.Text);
                            comando.Parameters.AddWithValue("?", txtAspiraciones.Text);

                            comando.Parameters.Add("?", OleDbType.Boolean).Value = chkActiva.Checked;

                            comando.Parameters.AddWithValue("?", nombreImagen);

                            // 🔥 IMPORTANTE: la cedula va al final (WHERE)
                            comando.Parameters.AddWithValue("?", cedulaEditar);

                            comando.ExecuteNonQuery();
                        }

                        MessageBox.Show("Candidata actualizada correctamente ✅");
                    }
                    else // 🔥 SI ES NUEVA CANDIDATA (INSERT)
                    {
                        string consulta = @"INSERT INTO Candidatas 
                (Cedula, Nombres, Apellidos, Carrera, Semestre, FechaRegistro,
                Pasatiempos, Habilidades, Intereses, Aspiraciones, Activa, Foto) 
                VALUES (?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?)";

                        using (OleDbCommand comando = new OleDbCommand(consulta, conexion))
                        {
                            comando.Parameters.AddWithValue("?", txtCedula.Text);
                            comando.Parameters.AddWithValue("?", txtNombre.Text);
                            comando.Parameters.AddWithValue("?", txtApellido.Text);
                            comando.Parameters.AddWithValue("?", txtCarrera.Text);
                            comando.Parameters.AddWithValue("?", txtSemestre.Text);

                            comando.Parameters.Add("?", OleDbType.Date).Value = dateTimePicker1.Value;

                            comando.Parameters.AddWithValue("?", txtPasatiempo.Text);
                            comando.Parameters.AddWithValue("?", txtHabilidades.Text);
                            comando.Parameters.AddWithValue("?", txtIntereses.Text);
                            comando.Parameters.AddWithValue("?", txtAspiraciones.Text);

                            comando.Parameters.Add("?", OleDbType.Boolean).Value = chkActiva.Checked;

                            comando.Parameters.AddWithValue("?", nombreImagen);

                            comando.ExecuteNonQuery();
                        }

                        MessageBox.Show("Candidata registrada correctamente ✅");
                    }

                    LimpiarCampos();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar: " + ex.Message);
            }
        }
        private void Inscripcion_Load(object sender, EventArgs e)
        {
            if (modoEdicion)
            {
                CargarDatosParaEditar();
            }
        }
        private void CargarDatosParaEditar()
        {
            using (OleDbConnection conexion = new OleDbConnection(conexionString))
            {
                conexion.Open();

                string consulta = "SELECT * FROM Candidatas WHERE Cedula = ?";

                OleDbCommand comando = new OleDbCommand(consulta, conexion);
                comando.Parameters.AddWithValue("?", cedulaEditar);

                OleDbDataReader reader = comando.ExecuteReader();

                if (reader.Read())
                {
                    txtCedula.Text = reader["Cedula"].ToString();
                    txtNombre.Text = reader["Nombres"].ToString();
                    txtApellido.Text = reader["Apellidos"].ToString();
                    txtCarrera.Text = reader["Carrera"].ToString();
                    txtSemestre.Text = reader["Semestre"].ToString();
                    txtPasatiempo.Text = reader["Pasatiempos"].ToString();
                    txtHabilidades.Text = reader["Habilidades"].ToString();
                    txtIntereses.Text = reader["Intereses"].ToString();
                    txtAspiraciones.Text = reader["Aspiraciones"].ToString();

                    chkActiva.Checked = Convert.ToBoolean(reader["Activa"]);

                    if (reader["FechaRegistro"] != DBNull.Value)
                        dateTimePicker1.Value = Convert.ToDateTime(reader["FechaRegistro"]);
                }
            }
        }

    }
}
