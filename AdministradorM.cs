using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Universityproyect
{
    public partial class AdministradorM : Form
    {
        public AdministradorM()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();

            Inscripcion form = new Inscripcion();
            form.ShowDialog();

            this.Show();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Hide();

            Resultados form = new Resultados();
            form.ShowDialog();

            this.Show();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Hide();

            Candidatas form = new Candidatas();
            form.ShowDialog();

            this.Show();
        }

        private void button6_Click(object sender, EventArgs e)
        {
         
        }

        private void button5_Click(object sender, EventArgs e)
        {
            this.Hide();

            Album form = new Album();
            form.ShowDialog();

            this.Show();
        }
    }
}
