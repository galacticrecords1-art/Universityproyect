using System;
using System.Collections.Generic;
using System.Data.OleDb;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Universityproyect
{
    public class Sesion
    {
        public static int EstudianteId;
        public static string? NombreCompleto;

        public static string CadenaConexion =
        @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source="
        + Application.StartupPath + @"\ProyectoReina1.accdb;";

        public static bool VotacionActiva()
        {
            using (OleDbConnection cn = new OleDbConnection(CadenaConexion))
            {
                cn.Open();
                OleDbCommand cmd =
                    new OleDbCommand("SELECT Activa FROM EstadoVotacion", cn);

                return Convert.ToBoolean(cmd.ExecuteScalar());
            }
        }

        public static bool ResultadosPublicados()
        {
            string conexionString = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source="
                + Application.StartupPath + @"\ProyectoReina1.accdb;";

            using (OleDbConnection cn = new OleDbConnection(conexionString))
            {
                cn.Open();

                OleDbCommand cmd = new OleDbCommand(
                    "SELECT TOP 1 MostrarResultados FROM ConfiguracionSistema", cn);

                return Convert.ToBoolean(cmd.ExecuteScalar());
            }
        }
    }
}