using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Net.NetworkInformation;


namespace Modelos
{
    public class ConexionDB
    {
        private static string servidor = "Fernando_Mena\\SQLEXPRESS";
        private static string baseDatos = "Prueba_Banco";

        public static SqlConnection conectar()
        {
            string cadenaConexion = $"Data Source={servidor};Initial Catalog={baseDatos};Integrated Security=True";
            SqlConnection conexion = new SqlConnection(cadenaConexion);
            conexion.Open();
            return conexion;

        }


    }
}
