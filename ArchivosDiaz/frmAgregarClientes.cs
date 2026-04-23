using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ArchivosDiaz
{
    public partial class frmAgregarClientes : Form
    {
        public frmAgregarClientes()
        {
            InitializeComponent();
        }

        clsArchivoClientes x = new clsArchivoClientes();
        private void btnCargar_Click(object sender, EventArgs e)
        {
            x.Grabar(txtCodigo.Text, txtUsuario.Text, txtDeuda.Text, txtLimite.Text);
            MessageBox.Show("Datos Grabados");
            txtCodigo.Text = "";
            txtUsuario.Text = "";
            txtDeuda.Text = "";
            txtLimite.Text = "";

        }
    }
}
