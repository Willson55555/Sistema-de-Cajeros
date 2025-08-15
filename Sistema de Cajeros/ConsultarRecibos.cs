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
    public partial class ConsultarRecibos : Form
    {
        public int n { get; set; }
        public static DateTime FechaVenta { get; set; }
        public static DataGridView tabla { get; set; }
        public static string Nrecibo { get; set; }
        public int indicelista { get; set; }
        public ConsultarRecibos()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (n > -1)
            {
                foreach (Venta_ venta in InicioSesion.ListaVentas) {
                    if (venta.NumeroRecibo == Nrecibo)
                    {
                        if (venta.NotaCredito_ID == "-1") {
                            tabla = new DataGridView();
                            tabla = dataGridView2;
                            Devolucion NuevaVentana = new Devolucion();
                            NuevaVentana.ShowDialog();
                        }
                        else
                        {
                            MessageBox.Show("Este recibo ya cuenta con una nota de credito", "Error!", MessageBoxButtons.OK);
                        }
                        break;
                    }
                }
            }
            else
            {
                MessageBox.Show("Seleccione un recibo", "Error!", MessageBoxButtons.OK);
            }
        }

        private void ConsultarRecibos_Load(object sender, EventArgs e)
        {
            SqlCommand c = new SqlCommand("BuscarVenta", InicioSesion.conexion.Conectarbd);
            c.CommandType = CommandType.StoredProcedure;
            c.Parameters.AddWithValue("@Condicion", "");
            SqlDataAdapter sd = new SqlDataAdapter(c);
            DataTable tabla = new DataTable();
            sd.Fill(tabla);
            tabla.Columns.Remove("Subtotal");
            tabla.Columns.Remove("Total");
            tabla.Columns.Remove("Cambio");
            tabla.Columns.Remove("NotaCredito_ID");
            dataGridView1.DataSource = tabla;
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            SqlCommand c = new SqlCommand("BuscarVenta", InicioSesion.conexion.Conectarbd);
            c.CommandType = CommandType.StoredProcedure;
            c.Parameters.AddWithValue("@Condicion", textBox1.Text);
            SqlDataAdapter sd = new SqlDataAdapter(c);
            DataTable tabla = new DataTable();
            sd.Fill(tabla);
            tabla.Columns.Remove("Subtotal");
            tabla.Columns.Remove("Total");
            tabla.Columns.Remove("Cambio");
            tabla.Columns.Remove("NotaCredito_ID");
            dataGridView1.DataSource = tabla;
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
                string recibo = dataGridView1.Rows[n].Cells[0].Value.ToString();
                Nrecibo = recibo;
                SqlDataReader lector;
                SqlCommand c = new SqlCommand("Buscar_PRODUCTO_VENTA", InicioSesion.conexion.Conectarbd);
                c.CommandType = CommandType.StoredProcedure;
                c.Parameters.AddWithValue("@NumeroRecibo", recibo);
                lector = c.ExecuteReader();

                int cantidad;
                double subtotal, precioU;
                string codigoproducto, nombre;
                while (lector.Read())
                {
                    cantidad = lector.GetInt32(0);
                    subtotal = lector.GetDouble(1);
                    codigoproducto = lector.GetString(2);
                    nombre = "";
                    precioU = 0;
                    foreach (Producto producto in InicioSesion.ListaProductos)
                    {
                        if (producto.CodigoProducto == codigoproducto) {
                            nombre = producto.Nombre;
                            precioU = producto.PrecioUnitario;
                        }
                    }
                    precioU = (Math.Truncate(precioU * 100) / 100);
                    subtotal = (Math.Truncate(subtotal * 100) / 100);
                    dataGridView2.Rows.Insert(indicelista, codigoproducto, nombre, precioU, cantidad, subtotal);
                    indicelista++;
                }
                lector.Close();

                foreach(Venta_ venta in InicioSesion.ListaVentas)
                {
                    if (dataGridView1.Rows[n].Cells[0].Value.ToString() == venta.NumeroRecibo)
                    {
                        double Total = venta.Total;
                        Total = (Math.Truncate(Total * 100) / 100);
                        label13.Text = "$" + Total.ToString();
                        break;
                    }
                }

                FechaVenta = Convert.ToDateTime(dataGridView1.Rows[n].Cells[1].Value);

            }
        }

        private void dataGridView2_CellClick(object sender, DataGridViewCellEventArgs e)
        {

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
                if(Int32.TryParse(textBox2.Text, out int caja) == true)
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
                SqlCommand c = new SqlCommand("ConsultarVenta", InicioSesion.conexion.Conectarbd);
                c.CommandType = CommandType.StoredProcedure;
                c.Parameters.AddWithValue("@FechaVenta", dateTimePicker1.Value.Date);
                c.Parameters.AddWithValue("@NumeroCaja", Convert.ToInt32(textBox2.Text));
                SqlDataAdapter sd = new SqlDataAdapter(c);
                DataTable tabla = new DataTable();
                sd.Fill(tabla);
                tabla.Columns.Remove("Subtotal");
                tabla.Columns.Remove("Total");
                tabla.Columns.Remove("Cambio");
                tabla.Columns.Remove("NotaCredito_ID");
                dataGridView1.DataSource = tabla;
            }
        }
    }
}
