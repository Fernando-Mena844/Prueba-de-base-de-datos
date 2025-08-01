using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Vista.Formularios;

namespace Vistas
{
    public partial class frmDashboardPrincipal : Form
    {
        public frmDashboardPrincipal()
        {
            InitializeComponent();
        }

        #region "Método para invocar formularios"
        private Form formularioActivo = null;
        //Creando el método para activar los formularios
        private void abrirFormulario(Form formularioPintado)
        {
            //Si el formulario ya está activo, lo traemos al frente
            if (formularioActivo != null)
            {
                //Aquí, activar formulario es el formulario que se está mostrando
                formularioActivo.Close();
                //Y al hacer esto, se cierra el formulario que se está mostrando
            }
            formularioActivo = formularioPintado;
            //Mostramos el formulario
            formularioActivo.TopLevel = false;
            formularioActivo.FormBorderStyle = FormBorderStyle.None;
            formularioActivo.Dock = DockStyle.Fill;//Ajustamos el formulario al panel,para que ocupe todo el espacio disponible
            pnlFormularios.Controls.Add(formularioActivo);//Aquí se agrega el formulario al panel de trabajo
            formularioPintado.BringToFront();//Traemos el formulario al frente
            formularioActivo.Show();
        }
        #endregion

        private void btnCliente_Click(object sender, EventArgs e)
        {
            abrirFormulario(new frmClientes());
        }

        private void btnCuenta_Click(object sender, EventArgs e)
        {
            abrirFormulario(new frmCuenta());
        }

        private void btnTransaccion_Click(object sender, EventArgs e)
        {
            abrirFormulario(new frmTransaccion());
        }
    }
}
