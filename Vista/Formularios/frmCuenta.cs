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

namespace Vista.Formularios
{
    public partial class frmCuenta : Form
    {
        public frmCuenta()
        {
            InitializeComponent();
        }

        private void frmCuenta_Load(object sender, EventArgs e)
        {
            dgvCuenta.DataSource = null;
            dgvCuenta.DataSource = Cuenta.cargarTablaCuentas();
        }

    }
}
