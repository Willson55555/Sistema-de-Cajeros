using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace Sistema_de_Cajeros
{
    public partial class Inventario : Form
    {
        public Inventario()
        {
            InitializeComponent();
        }

        private void Inventario_Load(object sender, EventArgs e)
        {
            SqlCommand c = new SqlCommand("BuscarProducto", InicioSesion.conexion.Conectarbd);
            c.CommandType = CommandType.StoredProcedure;
            c.Parameters.AddWithValue("@Condicion", "");
            SqlDataAdapter sd = new SqlDataAdapter(c);
            DataTable tabla = new DataTable();
            sd.Fill(tabla);
            tabla.Columns.Remove("Descripcion");
            tabla.Columns.Remove("Fecha de Alta");
            tabla.Columns.Remove("Punto de reorden");
            foreach (DataRow row in tabla.Rows)
            {
                foreach (var b in InicioSesion.ListaDepartamentos)
                {
                    if (row.Field<string>("Departamento") == b.ClaveDepartamento)
                    {
                        row.SetField(8, b.NombreDepartamento);
                    }
                }
            }
            dataGridView1.DataSource = tabla;

            foreach (var dep in InicioSesion.ListaDepartamentos)
            {
                comboBox1.Items.Add(dep.NombreDepartamento);
            }
        }
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string clave="";
            int bandera = 0, existencia = 0,agotados=0,ConMerma=0,Merma=0;
            bool v = false;

            //DEPARTAMENTO
            foreach (var a in InicioSesion.ListaDepartamentos)
            {
                if (a.NombreDepartamento == comboBox1.Text)
                {
                    clave = a.ClaveDepartamento;
                    v = true;
                    break;
                }
            }
            if (v == true)
            {
                bandera = 1;
            }
            else
            {
                MessageBox.Show("No se ha escogido un departamento", "Error!", MessageBoxButtons.OK);
            }
            //EXISTENCIA
            if (bandera == 1)
            {
                if (Int32.TryParse(textBox1.Text, out existencia) == false)
                {
                    MessageBox.Show("La existencia solo acepta numeros enteros", "Error!", MessageBoxButtons.OK);
                }
                else
                {
                    existencia = Convert.ToInt32(textBox1.Text);
                    bandera = 2;
                }
            }
            //SOLO AGOTADOS?----CONMERMA?/MERMA
            if(bandera == 2)
            {
                //SOLO PRODUCTOS AGOTADOS?
                if (checkBox1.Checked == true)
                {
                    agotados = 1;
                }
                else
                {
                    agotados = 0;
                }
                //CONMERMA? / MERMA
                if (checkBox2.Checked == true)
                {
                    ConMerma = 1;
                    if (Int32.TryParse(textBox2.Text, out Merma) == false)
                    {
                        MessageBox.Show("La merma solo acepta numeros enteros", "Error!", MessageBoxButtons.OK);
                    }
                    else
                    {
                        Merma=Convert.ToInt32(textBox2.Text);
                        bandera = 3;
                    }
                }
                else
                {
                    ConMerma = 0;
                    bandera = 3;
                }
            }
            //CONSULTAR
            if (bandera == 3)
            {
                SqlCommand c = new SqlCommand("ConsultarInventario", InicioSesion.conexion.Conectarbd);
                c.CommandType = CommandType.StoredProcedure;
                c.Parameters.AddWithValue("@ClaveDepartamento", clave);
                c.Parameters.AddWithValue("@Existencia", existencia);
                c.Parameters.AddWithValue("@Agotados", agotados);
                c.Parameters.AddWithValue("@ConMerma", ConMerma);
                c.Parameters.AddWithValue("@Merma", Merma);
                SqlDataAdapter sd = new SqlDataAdapter(c);
                DataTable tabla = new DataTable();
                sd.Fill(tabla);
                tabla.Columns.Remove("Descripcion");
                tabla.Columns.Remove("Fecha de Alta");
                tabla.Columns.Remove("Punto de reorden");
                foreach (DataRow row in tabla.Rows)
                {
                    foreach (var b in InicioSesion.ListaDepartamentos)
                    {
                        if (row.Field<string>("Departamento") == b.ClaveDepartamento)
                        {
                            row.SetField(8, b.NombreDepartamento);
                        }
                    }
                }
                dataGridView1.DataSource = tabla;
            }
        }
    }
}
