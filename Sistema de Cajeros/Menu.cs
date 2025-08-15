using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Sistema_de_Cajeros
{
    public partial class Menu : Form
    {
        public Menu()
        {
            InitializeComponent();
        }

        private void AbrirForm(object FormHija)
        {
            if(this.panel1.Controls.Count>0)
            {
                this.panel1.Controls.RemoveAt(0);
            }
            Form fh = FormHija as Form;
            fh.TopLevel = false;
            fh.Dock = DockStyle.Fill;
            this.panel1.Controls.Add(fh);
            this.panel1.Tag = fh;
            fh.Show();
        }

        private void Menu_Load(object sender, EventArgs e)
        {
            principalToolStripMenuItem_Click(null, e);
        }

        private void principalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AbrirForm(new Principal());
        }

        private void ventasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AbrirForm(new Venta());
        }

        private void productosToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void inventarioToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AbrirForm(new Inventario());
        }

        private void consultarDocumentosToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void gestionarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AbrirForm(new GestionProductos());
        }

        private void recibosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AbrirForm(new ConsultarRecibos());
        }

        private void notasDeCréditoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AbrirForm(new ConsultarNotas());
        }

        private void ventasToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            AbrirForm(new ReporteVentas());
        }

        private void cajerosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AbrirForm(new ReporteCajero());
        }

        private void cajerosToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            AbrirForm(new Cajeros());
        }

        private void departamentosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AbrirForm(new Departamentos());
        }

        private void metodosDePagoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AbrirForm(new MetodosPago());
        }

        private void descuentosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AbrirForm(new Descuentos());
        }

        private void Menu_FormClosed(object sender, FormClosedEventArgs e)
        {
            InicioSesion NuevaVentana = new InicioSesion();
            NuevaVentana.Show();
        }

        private void cajasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AbrirForm(new Cajas());
        }
    }
}
