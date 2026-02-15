namespace Universityproyect
{
    public partial class PrincialPagina : Form
    {
        public PrincialPagina()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Hide();

            AdministradorM admin = new AdministradorM();
            admin.ShowDialog();

            this.Show();

        }

        private void button3_Click(object sender, EventArgs e)
        {
         
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();

            FrmResultados form = new FrmResultados();
            form.ShowDialog();

            this.Show();

        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Hide();

            EstudianteM form = new EstudianteM();
            form.ShowDialog();

            this.Show();

        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            DialogResult resultado = MessageBox.Show(
            "¿Seguro que desea cerrar el programa?",
            "Confirmar salida",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

            if (resultado == DialogResult.Yes)
            {
                Application.Exit();
            }
        }
    }
}
