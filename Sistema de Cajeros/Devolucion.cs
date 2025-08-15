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
    public partial class Devolucion : Form
    {
        public int m { get; set; }
        public int n { get; set; }
        public int indice1 { get; set; }
        public int indice2 { get; set; }
        public double subtotal { get; set; }
        public double Total { get; set; }
        public Devolucion()
        {
            InitializeComponent();
        }

        private void Devolucion_Load(object sender, EventArgs e)
        {
            label4.Text = GenerarNumero();
            subtotal = 0;
            Total = 0;
            indice1 = 0;
            indice2 = 0;
            foreach (DataGridViewRow fila in ConsultarRecibos.tabla.Rows)
            {
                double descuento = 0;
                foreach (Descuento des in InicioSesion.ListaDescuentos)
                {
                    if (des.CodigoProducto == fila.Cells[0].Value.ToString() && des.FechaInicio <= ConsultarRecibos.FechaVenta && des.FechaFin >= ConsultarRecibos.FechaVenta)
                    {
                        descuento = descuento + (des.Valor * Convert.ToDouble(fila.Cells[4].Value));
                    }
                }
                dataGridView1.Rows.Insert(indice1, fila.Cells[0].Value.ToString(),
                fila.Cells[1].Value.ToString(), fila.Cells[2].Value.ToString(), fila.Cells[3].Value.ToString(),
                descuento, fila.Cells[4].Value.ToString());
                indice1++;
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

        //AÑADIR
        private void button2_Click(object sender, EventArgs e)
        {
            if (m > -1)
            {
                dataGridView2.Rows.Insert(indice2, dataGridView1.Rows[m].Cells[0].Value.ToString(),
                dataGridView1.Rows[m].Cells[1].Value.ToString(), dataGridView1.Rows[m].Cells[2].Value.ToString(), 
                dataGridView1.Rows[m].Cells[3].Value.ToString(), dataGridView1.Rows[m].Cells[4].Value.ToString(),
                dataGridView1.Rows[m].Cells[5].Value.ToString());
                indice2++;

                dataGridView1.Rows.RemoveAt(m);
                indice1--;

                m = -1;
            }
            else
            {
                MessageBox.Show("Seleccionar producto para devolver", "Error!", MessageBoxButtons.OK);
            }
        }
        //DESHACER
        private void button3_Click(object sender, EventArgs e)
        {
            if (n > -1)
            {
                dataGridView1.Rows.Insert(indice1, dataGridView2.Rows[n].Cells[0].Value.ToString(),
                dataGridView2.Rows[n].Cells[1].Value.ToString(), dataGridView2.Rows[n].Cells[2].Value.ToString(),
                dataGridView2.Rows[n].Cells[3].Value.ToString(), dataGridView2.Rows[n].Cells[4].Value.ToString(),
                dataGridView2.Rows[n].Cells[5].Value.ToString());

                indice1++;

                dataGridView2.Rows.RemoveAt(n);
                indice2--;

                n = -1;
            }
            else
            {
                MessageBox.Show("Seleccionar producto para regresar al recibo", "Error!", MessageBoxButtons.OK);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if(dataGridView2.Rows.Count > 0)
            {
                foreach (DataGridViewRow fila in dataGridView2.Rows)
                {
                    subtotal = subtotal + Convert.ToDouble(fila.Cells[5].Value);
                    Total = Total + Convert.ToDouble(fila.Cells[4].Value);
                }
                Total = subtotal - Total;

                NotaDeCredito nota = new NotaDeCredito();
                nota.NotaCredito_ID = label4.Text;
                nota.Total = Total;
                nota.Subtotal = subtotal;
                nota.FechaCreacion = DateTime.Now.Date;
                nota.NumeroCaja = InicioSesion.Caja;
                InicioSesion.ListaNotas.Add(nota);

                SqlCommand c = new SqlCommand("InsertarNotas", InicioSesion.conexion.Conectarbd);
                c.CommandType = CommandType.StoredProcedure;
                c.Parameters.AddWithValue("@NotaCredito_ID", nota.NotaCredito_ID);
                c.Parameters.AddWithValue("@Subtotal", nota.Subtotal);
                c.Parameters.AddWithValue("@Total", nota.Total);
                c.Parameters.AddWithValue("@FechaCreacion",DateTime.Now.Date);
                c.Parameters.AddWithValue("@NumeroCaja", InicioSesion.Caja);
                c.ExecuteNonQuery();

                foreach (DataGridViewRow fila in dataGridView2.Rows)
                {
                    SqlCommand c1 = new SqlCommand("Insertar_PRODUCTO_NOTACREDITO", InicioSesion.conexion.Conectarbd);
                    c1.CommandType = CommandType.StoredProcedure;
                    c1.Parameters.AddWithValue("@CodigoProducto", fila.Cells[0].Value.ToString());
                    c1.Parameters.AddWithValue("@NotaCredito_ID", label4.Text);
                    c1.Parameters.AddWithValue("@Merma", Convert.ToInt32(fila.Cells[6].Value)); 
                    c1.Parameters.AddWithValue("@Cantidad", Convert.ToInt32(fila.Cells[3].Value));
                    c1.ExecuteNonQuery();

                    foreach(Producto pro in InicioSesion.ListaProductos)
                    {
                        if(pro.CodigoProducto == fila.Cells[0].Value.ToString())
                        {
                            //MERMA IGUAL A 1
                            if(Convert.ToInt32(fila.Cells[6].Value) == 1)
                            {
                                pro.Merma = pro.Merma + Convert.ToInt32(fila.Cells[3].Value);
                                SqlCommand c2 = new SqlCommand("ActualizarProducto", InicioSesion.conexion.Conectarbd);
                                c2.CommandType = CommandType.StoredProcedure;
                                c2.Parameters.AddWithValue("@CodigoProducto", pro.CodigoProducto);
                                c2.Parameters.AddWithValue("@Nombre", pro.Nombre);
                                c2.Parameters.AddWithValue("@Descripcion", pro.Descripcion);
                                c2.Parameters.AddWithValue("@UnidadMedida", pro.UnidadMedida);
                                c2.Parameters.AddWithValue("@Costo", pro.Costo);
                                c2.Parameters.AddWithValue("@PrecioUnitario", pro.PrecioUnitario);
                                c2.Parameters.AddWithValue("@FechaAlta", pro.FechaAlta.Date);
                                c2.Parameters.AddWithValue("@Existencia", pro.Existencia);
                                c2.Parameters.AddWithValue("@PuntoReorden", pro.PuntoReorden);
                                c2.Parameters.AddWithValue("@UnidadesVendidas", pro.UnidadesVendidas);
                                c2.Parameters.AddWithValue("@Merma", pro.Merma);
                                c2.Parameters.AddWithValue("@ClaveDepartamento", pro.ClaveDepartamento);
                                c2.ExecuteNonQuery();
                                break;
                            }
                            //MERMA IGUAL A 0
                            else
                            {
                                pro.Existencia = pro.Existencia + Convert.ToInt32(fila.Cells[3].Value);
                                SqlCommand c2 = new SqlCommand("ActualizarProducto", InicioSesion.conexion.Conectarbd);
                                c2.CommandType = CommandType.StoredProcedure;
                                c2.Parameters.AddWithValue("@CodigoProducto", pro.CodigoProducto);
                                c2.Parameters.AddWithValue("@Nombre", pro.Nombre);
                                c2.Parameters.AddWithValue("@Descripcion", pro.Descripcion);
                                c2.Parameters.AddWithValue("@UnidadMedida", pro.UnidadMedida);
                                c2.Parameters.AddWithValue("@Costo", pro.Costo);
                                c2.Parameters.AddWithValue("@PrecioUnitario", pro.PrecioUnitario);
                                c2.Parameters.AddWithValue("@FechaAlta", pro.FechaAlta.Date);
                                c2.Parameters.AddWithValue("@Existencia", pro.Existencia);
                                c2.Parameters.AddWithValue("@PuntoReorden", pro.PuntoReorden);
                                c2.Parameters.AddWithValue("@UnidadesVendidas", pro.UnidadesVendidas);
                                c2.Parameters.AddWithValue("@Merma", pro.Merma);
                                c2.Parameters.AddWithValue("@ClaveDepartamento", pro.ClaveDepartamento);
                                c2.ExecuteNonQuery();
                                break;
                            }
                        }
                    }
                }
                foreach(Venta_ venta in InicioSesion.ListaVentas)
                {
                    if(venta.NumeroRecibo == ConsultarRecibos.Nrecibo)
                    {
                        venta.NotaCredito_ID = label4.Text;

                        SqlCommand c1 = new SqlCommand("ActualizarVentas", InicioSesion.conexion.Conectarbd);
                        c1.CommandType = CommandType.StoredProcedure;
                        c1.Parameters.AddWithValue("@NumeroRecibo", venta.NumeroRecibo);
                        //c1.Parameters.AddWithValue("@Subtotal", Convert.ToDouble(venta.Subtotal));
                        //c1.Parameters.AddWithValue("@Total", Convert.ToDouble(venta.Total));
                        //c1.Parameters.AddWithValue("@FechaVenta", Convert.ToDateTime(venta.FechaVenta));
                        //c1.Parameters.AddWithValue("@NumeroCaja", Convert.ToInt32(venta.NumeroCaja));
                        //c1.Parameters.AddWithValue("@Cambio,", Convert.ToDouble(venta.Cambio));
                        c1.Parameters.AddWithValue("@NotaCredito_ID", venta.NotaCredito_ID);
                        c1.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Nota de credito creada!!!", "Hecho!", MessageBoxButtons.OK);
                this.Hide();

            }
            else
            {
                MessageBox.Show("No se han agregado productos por devolver", "Error!", MessageBoxButtons.OK);
            }
        }
        public string GenerarNumero()
        {
            Random random = new Random();
            int n1 = random.Next(0, 10);
            int n2 = random.Next(0, 10);
            int n3 = random.Next(0, 10);
            int n4 = random.Next(0, 10);
            int n5 = random.Next(0, 10);

            string numero = n1.ToString() + n2.ToString() + n3.ToString() + n4.ToString() + n5.ToString();

            foreach (Venta_ venta in InicioSesion.ListaVentas)
            {
                if (venta.NumeroRecibo == numero)
                {
                    numero = GenerarNumero();
                    break;
                }
            }
            return numero;
        }
    }
}
