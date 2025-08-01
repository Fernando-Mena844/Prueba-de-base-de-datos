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
    public class Transaccion
    {
        private int idTransaccion;
        private int idCuenta;
        private decimal montoTransaccion;
        private DateTime fechaTransaccion;  
        private string tipoTransaccion;

        public Transaccion(int idTransaccion, int idCuenta, decimal montoTransaccion, DateTime fechaTransaccion, string tipoTransaccion)
        {
            this.idTransaccion = idTransaccion;
            this.idCuenta = idCuenta;
            this.montoTransaccion = montoTransaccion;
            this.fechaTransaccion = fechaTransaccion;
            this.tipoTransaccion = tipoTransaccion;
        }

        public int IdTransaccion { get => idTransaccion; set => idTransaccion = value; }
        public int IdCuenta { get => idCuenta; set => idCuenta = value; }
        public decimal MontoTransaccion { get => montoTransaccion; set => montoTransaccion = value; }
        public DateTime FechaTransaccion { get => fechaTransaccion; set => fechaTransaccion = value; }
        public string TipoTransaccion { get => tipoTransaccion; set => tipoTransaccion = value; }

        public static DataTable cargarTransaccion()
        {
            SqlConnection conexion = ConexionDB.conectar();
            string consultaTransaccion = "select cl.nombreCliente, t.montoTransaccion, t.tipoTransaccion, t.fechaTransacción from  Transaccion T inner join Cuenta c on c.idCuenta=t.cuenta_id inner join Cliente cl on cl.idCliente=c.cliente_id";
            SqlDataAdapter adaptador = new SqlDataAdapter(consultaTransaccion, conexion);
            DataTable tablaTransaccion = new DataTable();
            adaptador.Fill(tablaTransaccion);
            return tablaTransaccion;
        }
        public static DataTable cargarTablaTransacciones()
        {
            SqlConnection conexion = ConexionDB.conectar();
            string consultaTransaccion = "select cl.nombreCliente as Cliente, t.montoTransaccion as [Monto de la transacción], t.tipoTransaccion as [Tipo de transacción], t.fechaTransacción as [Fecha de la transacción ]from  Transaccion T inner join Cuenta c on c.idCuenta=t.cuenta_id inner join Cliente cl on cl.idCliente=c.cliente_id";
            SqlDataAdapter adaptador = new SqlDataAdapter(consultaTransaccion, conexion);
            DataTable tablaTransaccion = new DataTable();
            adaptador.Fill(tablaTransaccion);
            return tablaTransaccion;
        }

    }
}
