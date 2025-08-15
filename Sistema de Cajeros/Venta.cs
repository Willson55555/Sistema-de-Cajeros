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
    public partial class Venta : Form
    {
        public int m { get; set; }
        public int n { get; set; }
        public int indicelista { get; set; }
        public static double Total { get; set; }
        public static double DescTotal { get; set; }
        public static DataGridView tabla { get; set; }
        public Venta()
        {
            InitializeComponent();
        }

        private void Venta_Load(object sender, EventArgs e)
        {
            indicelista = 0;
            Total = 0;

            timer1.Enabled = true;
            label5.Text = InicioSesion.EmpleadoSistema.Nombrecompleto;
            label8.Text = InicioSesion.Caja.ToString();

            SqlCommand c = new SqlCommand("BuscarProducto", InicioSesion.conexion.Conectarbd);
            c.CommandType = CommandType.StoredProcedure;
            c.Parameters.AddWithValue("@Condicion", "");
            SqlDataAdapter sd = new SqlDataAdapter(c);
            DataTable tabla = new DataTable();
            sd.Fill(tabla);
            tabla.Columns.Remove("Descripcion");
            tabla.Columns.Remove("Unidad de medida");
            tabla.Columns.Remove("Costo");
            tabla.Columns.Remove("Fecha de Alta");
            tabla.Columns.Remove("Punto de reorden");
            tabla.Columns.Remove("Unidades vendidas");
            tabla.Columns.Remove("Merma");
            tabla.Columns.Remove("Departamento");
            dataGridView1.DataSource = tabla;
        }
        private void timer1_Tick(object sender, EventArgs e)
        {
            label7.Text = DateTime.Now.ToString("hh:mm:ss");
            label6.Text = DateTime.Now.ToLongDateString();
        }
        private void button1_Click(object sender, EventArgs e)
        {
            if (dataGridView2.Rows.Count > 0)
            {
                tabla = new DataGridView();
                tabla = dataGridView2;
                MetodoPago Ventana = new MetodoPago();
                Ventana.ShowDialog();

                this.Controls.Clear();
                this.InitializeComponent();
                Venta_Load(sender, e);
            }
            else
            {
                MessageBox.Show("No se han agregado productos", "Error!", MessageBoxButtons.OK);
            }
        }
        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            SqlCommand c = new SqlCommand("BuscarProducto", InicioSesion.conexion.Conectarbd);
            c.CommandType = CommandType.StoredProcedure;
            c.Parameters.AddWithValue("@Condicion", textBox1.Text);
            SqlDataAdapter sd = new SqlDataAdapter(c);
            DataTable tabla = new DataTable();
            sd.Fill(tabla);
            tabla.Columns.Remove("Descripcion");
            tabla.Columns.Remove("Unidad de medida");
            tabla.Columns.Remove("Costo");
            tabla.Columns.Remove("Fecha de Alta");
            tabla.Columns.Remove("Existencia");
            tabla.Columns.Remove("Punto de reorden");
            tabla.Columns.Remove("Unidades vendidas");
            tabla.Columns.Remove("Merma");
            tabla.Columns.Remove("Departamento");
            dataGridView1.DataSource = tabla;
        }
        //AÑADIR
        private void button2_Click(object sender, EventArgs e)
        {
            if (m > -1)
            {
                int bandera = 0, cantidad = 0;

                //CANTIDAD
                if (Int32.TryParse(textBox2.Text, out cantidad) == false)
                {
                    MessageBox.Show("La cantidad solo acepta numeros enteros mayores a cero", "Error!", MessageBoxButtons.OK);
                }
                else if (cantidad <= 0)
                {
                    MessageBox.Show("La cantidad solo acepta numeros enteros mayores a cero", "Error!", MessageBoxButtons.OK);
                }
                else if(cantidad > Convert.ToInt32(dataGridView1.Rows[m].Cells[3].Value))
                {
                    MessageBox.Show("La cantidad debe ser menor o igual a la existencia", "Error!", MessageBoxButtons.OK);
                }
                else
                {
                    bandera = 1;
                }
                //VERIFICAR QUE NO ESTE AGREGADO
                if (bandera == 1)
                {
                    bool v = false;
                    if (dataGridView2.Rows.Count > 0)
                    {
                        foreach (DataGridViewRow fila in dataGridView2.Rows)
                        {
                            if (fila.Cells[0].Value.ToString() == dataGridView1.Rows[m].Cells[0].Value.ToString())
                            {
                                v = true;
                                break;
                            }
                        }
                        if (v == true)
                        {
                            MessageBox.Show("Ya se ha agregado ese producto", "Error!", MessageBoxButtons.OK);
                        }
                        else
                        {
                            bandera = 2;
                        }
                    }
                    else
                    {
                        bandera = 2;
                    }
                }
                //AÑADIR A LISTA
                if (bandera == 2)
                {
                    double precio = Convert.ToDouble(dataGridView1.Rows[m].Cells[2].Value);
                    double SubTotal = precio * cantidad;
                    double descuento=0;

                    //HACEMOS LOS CALCULOS,LAS BUSQUEDAS DE DESCUENTOS
                    foreach (Descuento des in InicioSesion.ListaDescuentos)
                    {
                        if(des.CodigoProducto == dataGridView1.Rows[m].Cells[0].Value.ToString() && des.FechaInicio <= DateTime.Now && des.FechaFin >= DateTime.Now)
                        {
                            descuento = descuento + (des.Valor * SubTotal);
                        }
                    }
                    dataGridView2.Rows.Insert(indicelista, dataGridView1.Rows[m].Cells[0].Value.ToString(),
                    dataGridView1.Rows[m].Cells[1].Value.ToString(),
                    dataGridView1.Rows[m].Cells[2].Value.ToString(),
                    textBox2.Text,descuento,SubTotal);

                    indicelista++;

                    Total = 0;
                    DescTotal=0;
                    foreach(DataGridViewRow fila in dataGridView2.Rows)
                    {
                        Total = Total - Convert.ToDouble(fila.Cells[4].Value) + Convert.ToDouble(fila.Cells[5].Value);
                        DescTotal = DescTotal + Convert.ToDouble(fila.Cells[4].Value);
                    }
                    Total = (Math.Truncate(Total * 100) / 100);
                    DescTotal = (Math.Truncate(DescTotal * 100) / 100);
                    label13.Text = "$" + Total.ToString();
                    label14.Text = "$" + DescTotal.ToString();

                }
            }
            else
            {
                MessageBox.Show("No se ha seleccionado un producto a añadir", "Error!", MessageBoxButtons.OK);
            }
        }
        //ELIMINAR
        private void button3_Click(object sender, EventArgs e)
        {
            if (n > -1)
            {
                Total = Total + Convert.ToDouble(dataGridView2.Rows[n].Cells[4].Value) - Convert.ToDouble(dataGridView2.Rows[n].Cells[5].Value);
                DescTotal = DescTotal - Convert.ToDouble(dataGridView2.Rows[n].Cells[4].Value);
                Total = (Math.Truncate(Total * 100) / 100);
                DescTotal = (Math.Truncate(DescTotal * 100) / 100);
                label13.Text = "$" + Total.ToString();
                label14.Text = "$" + DescTotal.ToString();

                dataGridView2.Rows.RemoveAt(n);
                n = -1;
                indicelista--;

                if (dataGridView2.Rows.Count == 0)
                {
                    Total = 0;
                    DescTotal = 0;
                    Total = (Math.Truncate(Total * 100) / 100);
                    DescTotal = (Math.Truncate(DescTotal * 100) / 100);
                    label13.Text = "$" + Total.ToString();
                    label14.Text = "$" + DescTotal.ToString();
                }
            }
            else
            {
                MessageBox.Show("Seleccionar producto a eliminar", "Error!", MessageBoxButtons.OK);
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            m = e.RowIndex;
        }

        private void dataGridView2_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            n = e.RowIndex;
        }

        //VER MINUTO 26:17 https://www.youtube.com/watch?v=9NjtWyjjLKQ&t=0s
    }
}
