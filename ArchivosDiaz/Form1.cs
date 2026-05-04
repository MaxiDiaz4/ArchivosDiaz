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
    public partial class frmGestorClientesCSV : Form
    {
        public frmGestorClientesCSV()
        {
            InitializeComponent();
        }

        private void agregarNuevosClientesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form formulario = new frmAgregarClientes();
            formulario.MdiParent = this;
            formulario.Show();
        }

        private void datosDelDesarrolladorToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form formulario = new frmDatosDesarrollador();
            formulario.MdiParent = this;
            formulario.Show();
        }

        private void salirToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void listadoDeTodosLosClientesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form form = new frmListadoClientes();
            form.MdiParent = this;
            form.Show();
        }

        private void listadoDeClientesDeudoresToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form form = new frmClientesDeudores();
            form.MdiParent = this;
            form.Show();
        }

        private void frmGestorClientesCSV_Load(object sender, EventArgs e)
        {

        }
    }
}
