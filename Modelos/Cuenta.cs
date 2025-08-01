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
    public class Cuenta

    {
        private int idCuenta;
        private int idCliente;
        private string tipoCuenta;
        private decimal saldoCuenta;

        public Cuenta(int idCuenta, int idCliente, string tipoCuenta, decimal saldoCuenta)
        {
            this.idCuenta = idCuenta;
            this.idCliente = idCliente;
            this.tipoCuenta = tipoCuenta;
            this.saldoCuenta = saldoCuenta;
        }

        public int IdCuenta { get => idCuenta; set => idCuenta = value; }
        public int IdCliente { get => idCliente; set => idCliente = value; }
        public string TipoCuenta { get => tipoCuenta; set => tipoCuenta = value; }
        public decimal SaldoCuenta { get => saldoCuenta; set => saldoCuenta = value; }

        public static DataTable cargarCuenta()
        {
            SqlConnection conexion = ConexionDB.conectar();
            string consultaCuenta = "select c.idCuenta, cl.nombreCliente, c.tipoCuenta, c.saldoCuenta from Cuenta c inner join Cliente cl on c.cliente_id=cl.idCliente";
            SqlDataAdapter adaptador = new SqlDataAdapter(consultaCuenta, conexion);
            DataTable tablaCuenta = new DataTable();
            adaptador.Fill(tablaCuenta);
            return tablaCuenta;
        }
        public static DataTable cargarTablaCuentas()
        {
            SqlConnection conexion = ConexionDB.conectar();
            string consultaCuenta = "select cl.nombreCliente as Cliente, c.tipoCuenta as [Tipo de cuenta], c.saldoCuenta [Saldo de la cuenta] from Cuenta c inner join Cliente cl on c.cliente_id=cl.idCliente";
            SqlDataAdapter adaptador = new SqlDataAdapter(consultaCuenta, conexion);
            DataTable tablaCuenta = new DataTable();
            adaptador.Fill(tablaCuenta);
            return tablaCuenta;
        }

    }
}
