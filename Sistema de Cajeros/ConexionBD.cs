using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;

namespace Sistema_de_Cajeros
{
    public class ConexionBD
    {
        //Cadena de Conexion
        string cadena = "data source = SINASIGNAR-PC\\SQLEXPRESS; initial catalog = SISTEMA_DE_CAJEROS; Integrated Security=True";

        public SqlConnection Conectarbd = new SqlConnection();

        //Constructor
        public void conexionbd()
        {
            Conectarbd.ConnectionString = cadena;
        }

        //Metodo para abrir la conexion
        public void abrir()
        {
            try
            {
                Conectarbd.Open();
                Console.WriteLine("Conexion abierta!!!");
            }
            catch (Exception ex)
            {
                Console.WriteLine("error al abrir BD " + ex.Message);
            }
        }

        //Metodo para cerrar la conexion
        public void cerrar()
        {
            Conectarbd.Close();
        }
    }
}
