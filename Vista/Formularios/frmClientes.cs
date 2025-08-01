using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Modelos;

namespace Vistas
{
    public partial class frmClientes : Form
    {
        public frmClientes()
        {
            InitializeComponent();

        }

        public void MostrarClientes()
        {
            dgvClientes.DataSource = null;
            dgvClientes.DataSource = Cliente.cargarTablaCliente();
        }

        private void frmClientes_Load(object sender, EventArgs e)
        {
            MostrarClientes();
        }
    }
}
