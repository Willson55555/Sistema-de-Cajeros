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
    public partial class ConsultarNotas : Form
    {
        public int n { get; set; }
        public int indicelista { get; set; }
        public ConsultarNotas()
        {
            InitializeComponent();
        }

        private void ConsultarNotas_Load(object sender, EventArgs e)
        {
            SqlCommand c = new SqlCommand("BuscarNota", InicioSesion.conexion.Conectarbd);
            c.CommandType = CommandType.StoredProcedure;
            c.Parameters.AddWithValue("@Condicion", "");
            SqlDataAdapter sd = new SqlDataAdapter(c);
            DataTable tabla = new DataTable();
            sd.Fill(tabla);
            tabla.Columns.Remove("Subtotal");
            tabla.Columns.Remove("Total");
            foreach(DataRow row in tabla.Rows)
            {
                if(row.Field<string>("Numero de nota") == "-1")
                {
                    row.Delete();
                }
            }
            dataGridView1.DataSource = tabla;
        }
        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            SqlCommand c = new SqlCommand("BuscarNota", InicioSesion.conexion.Conectarbd);
            c.CommandType = CommandType.StoredProcedure;
            c.Parameters.AddWithValue("@Condicion", textBox1.Text);
            SqlDataAdapter sd = new SqlDataAdapter(c);
            DataTable tabla = new DataTable();
            sd.Fill(tabla);
            tabla.Columns.Remove("Subtotal");
            tabla.Columns.Remove("Total");
            dataGridView1.DataSource = tabla;
        }
        private void button1_Click(object sender, EventArgs e)
        {
            int bandera = 0;
            //FECHA
            if (dateTimePicker1.Value.Date <= DateTime.Now)
            {
                bandera = 1;
            }
            else
            {
                MessageBox.Show("La fecha debe ser menor o igual a la actual", "Error!", MessageBoxButtons.OK);
            }
            //CAJA
            if (bandera == 1)
            {
                if (Int32.TryParse(textBox2.Text, out int caja) == true)
                {
                    bandera = 2;
                }
                else
                {
                    MessageBox.Show("La caja debe ser un numero entero", "Error!", MessageBoxButtons.OK);
                }
            }
            //CONSULTAR
            if (bandera == 2)
            {
                SqlCommand c = new SqlCommand("BuscarNota2", InicioSesion.conexion.Conectarbd);
                c.CommandType = CommandType.StoredProcedure;
                c.Parameters.AddWithValue("@FechaCreacion", dateTimePicker1.Value.Date);
                c.Parameters.AddWithValue("@NumeroCaja", Convert.ToInt32(textBox2.Text));
                SqlDataAdapter sd = new SqlDataAdapter(c);
                DataTable tabla = new DataTable();
                sd.Fill(tabla);
                tabla.Columns.Remove("Subtotal");
                tabla.Columns.Remove("Total");
                dataGridView1.DataSource = tabla;
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            n = e.RowIndex;
            if (n > -1)
            {
                while (dataGridView2.Rows.Count > 0)
                {
                    dataGridView2.Rows.RemoveAt(indicelista-1);
                    indicelista--;
                }

                indicelista = 0;
                string notaN = dataGridView1.Rows[n].Cells[0].Value.ToString();
                SqlDataReader lector;
                SqlCommand c = new SqlCommand("Buscar_PRODUCTO_NOTACREDITO", InicioSesion.conexion.Conectarbd);
                c.CommandType = CommandType.StoredProcedure;
                c.Parameters.AddWithValue("@NotaCredito_ID", notaN);
                lector = c.ExecuteReader();

                int cantidad;
                double subtotal, precioU;
                string codigoproducto,nombre;
                while (lector.Read())
                {
                    codigoproducto = lector.GetString(0);
                    cantidad = lector.GetInt32(2);
                    nombre = "";
                    precioU = 0;
                    foreach (Producto producto in InicioSesion.ListaProductos)
                    {
                        if (producto.CodigoProducto == codigoproducto)
                        {
                            nombre = producto.Nombre;
                            precioU = producto.PrecioUnitario;
                        }
                    }
                    subtotal = precioU * cantidad;
                    precioU = (Math.Truncate(precioU * 100) / 100);
                    subtotal = (Math.Truncate(subtotal * 100) / 100);
                    dataGridView2.Rows.Insert(indicelista, nombre, precioU, cantidad, subtotal);
                    indicelista++;
                }
                lector.Close();

                foreach (NotaDeCredito Nota in InicioSesion.ListaNotas)
                {
                    if (dataGridView1.Rows[n].Cells[0].Value.ToString() == Nota.NotaCredito_ID)
                    {
                        double Total = Nota.Total;
                        Total = (Math.Truncate(Total * 100) / 100);
                        label13.Text = "$" + Total.ToString();
                        break;
                    }
                }

            }
        }
    }
}
