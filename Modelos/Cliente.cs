using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace Modelos
{
    public class Cliente
    {
        private int idCliente;
        private string nombreCliente;
        private string direccionCliente;
        private string telefonoCliente;
        //Constructor por defecto
        public Cliente(int idCliente, string nombreCliente, string direccionCliente, string telefonoCliente)
        {
            this.idCliente = idCliente;
            this.nombreCliente = nombreCliente;
            this.direccionCliente = direccionCliente;
            this.telefonoCliente = telefonoCliente;
        }
        //Getters y Setters
        public int IdCliente { get => idCliente; set => idCliente = value; }
        public string NombreCliente { get => nombreCliente; set => nombreCliente = value; }
        public string DireccionCliente { get => direccionCliente; set => direccionCliente = value; }
        public string TelefonoCliente { get => telefonoCliente; set => telefonoCliente = value; }

        public static DataTable cargarClientes()
        {
            SqlConnection conexion = ConexionDB.conectar();
            string consultaClientes = "select idCliente, nombreCliente, direccionCliente, telefonoCliente from Cliente;";
            SqlDataAdapter adaptador = new SqlDataAdapter(consultaClientes, conexion);
            DataTable tablaClientes = new DataTable();
            adaptador.Fill(tablaClientes);
            return tablaClientes;
        }
        public static DataTable cargarTablaCliente()
        {
            SqlConnection conexion = ConexionDB.conectar();
            string consultaClientes = "select nombreCliente as Cliente, direccionCliente as Dirección, telefonoCliente as Teléfono from Cliente";
            SqlDataAdapter adaptador = new SqlDataAdapter(consultaClientes, conexion);
            DataTable tablaClientes = new DataTable();
            adaptador.Fill(tablaClientes);
            return tablaClientes;
        }


    }
}
