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
    public partial class EstudianteM : Form
    {
        string conexionString = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source="
    + Application.StartupPath + @"\ProyectoReina1.accdb;";

        public EstudianteM()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            RegistroE ventana = new RegistroE();
            ventana.Show();
   
        }

        private void btnvotareina_Click(object sender, EventArgs e)
        {
            LoginEs login = new LoginEs();

            if (login.ShowDialog() == DialogResult.OK)
            {
                VotacionReina frm = new VotacionReina();
                frm.ShowDialog();
            }
        }

        private void btnvotofoto_Click(object sender, EventArgs e)
        {
            LoginEs login = new LoginEs();

            if (login.ShowDialog() == DialogResult.OK)
            {
                VotacionFotogenia frm = new VotacionFotogenia();
                frm.ShowDialog();
            }
        }

        private void btnresultado_Click(object sender, EventArgs e)
        {
            VotacionReina ventana = new VotacionReina();
            ventana.Show();
            
        }
    }
}
