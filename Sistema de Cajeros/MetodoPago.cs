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
    public partial class MetodoPago : Form
    {
        public double pagado { get; set; }
        public double cambio { get; set; }
        public int indicelista { get; set; }
        public int n { get; set; }
        public MetodoPago()
        {
            InitializeComponent();
        }
        private void MetodoPago_Load(object sender, EventArgs e)
        {
            indicelista = 0;
            pagado = 0;
            cambio = 0;
            label4.Text = "$" + Venta.Total.ToString();
            pagado = (Math.Truncate(pagado * 100) / 100);
            label6.Text = "$" + pagado.ToString();
            cambio = (Math.Truncate(cambio * 100) / 100);
            label7.Text = "$" + cambio.ToString();
            label9.Text = GenerarNumero();

            foreach (var metodo in InicioSesion.ListaMetodosPago)
            {
                comboBox1.Items.Add(metodo.NombreMetodo);
            }
        }
        //AGREGAR
        private void button2_Click(object sender, EventArgs e)
        {
            int bandera = 0;
            bool v = false;
            double cantidad;
            //METODO DE PAGO
            foreach (var a in InicioSesion.ListaMetodosPago)
            {
                if (a.NombreMetodo == comboBox1.Text)
                {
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
                MessageBox.Show("No se ha escogido un metodo de pagp", "Error!", MessageBoxButtons.OK);
            }
            //VERIFICAR QUE NO ESTE AGREGADO
            if (bandera == 1)
            {
                v = false;
                if (dataGridView1.Rows.Count > 0)
                {
                    foreach (DataGridViewRow fila in dataGridView1.Rows)
                    {
                        if (fila.Cells[0].Value.ToString() == comboBox1.Text)
                        {
                            v = true;
                            break;
                        }
                    }
                    if (v == true)
                    {
                        MessageBox.Show("Ya se ha introducido este metodo", "Error!", MessageBoxButtons.OK);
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
            //CANTIDAD
            if (bandera == 2)
            {
                if((double.TryParse(textBox1.Text, out cantidad) == true))
                {
                    //if(cantidad > Venta.Total)
                    //{
                    //    MessageBox.Show("La cantidad debe ser menor o igual a la cantidad a pagar", "Error!", MessageBoxButtons.OK);
                    //}
                    //else
                    //{
                        bandera = 3;
                    //}
                }
                else
                {
                    MessageBox.Show("La cantidad solo acepta numeros decimales", "Error!", MessageBoxButtons.OK);
                }
            }
            //QUE LA SUMA SEA MENOR O IGUAL AL TOTAL
            //if (bandera == 3)
            //{
            //    double aux = 0;
            //    foreach (DataGridViewRow fila in dataGridView1.Rows)
            //    {
            //        aux = aux + Convert.ToDouble(fila.Cells[1].Value);
            //        if (aux > Convert.ToDouble(label4.Text))
            //        {
            //            v = true;
            //            break;
            //        }
            //    }
            //    if (v == true)
            //    {
            //        MessageBox.Show("Si se agrega esta cantidad,se sobrepasara el total pagado ", "Error!", MessageBoxButtons.OK);
            //    }
            //    else
            //    {
            //        bandera = 4;
            //    }
            //}

            //INSERTAR
            if (bandera == 3)
            {
                cantidad = Convert.ToDouble(textBox1.Text);
                dataGridView1.Rows.Insert(indicelista,comboBox1.Text,cantidad);

                indicelista++;
                pagado = 0;
                foreach (DataGridViewRow fila in dataGridView1.Rows)
                {
                    pagado = pagado + Convert.ToDouble(fila.Cells[1].Value);
                }
                pagado = (Math.Truncate(pagado * 100) / 100);
                label6.Text = "$" + pagado.ToString();

                if (pagado > Venta.Total) {
                    cambio = pagado - Venta.Total;
                    cambio = (Math.Truncate(cambio * 100) / 100);
                    label7.Text = "$" + cambio.ToString();
                }
                else
                {
                    cambio = 0;
                    cambio = (Math.Truncate(cambio * 100) / 100);
                    label7.Text = "$" + cambio.ToString();
                }
            }

        }
        //ELIMINAR
        private void button3_Click(object sender, EventArgs e)
        {
            if (n > -1)
            {
                //pagado = pagado - Convert.ToDouble(dataGridView1.Rows[n].Cells[1].Value);
                //label6.Text = "$" + pagado.ToString();

                dataGridView1.Rows.RemoveAt(n);
                n = -1;
                indicelista--;

                pagado = 0;
                foreach (DataGridViewRow fila in dataGridView1.Rows)
                {
                    pagado = pagado + Convert.ToDouble(fila.Cells[1].Value);
                }
                pagado = (Math.Truncate(pagado * 100) / 100);
                label6.Text = "$" + pagado.ToString();

                if (dataGridView1.Rows.Count > 0)
                {
                    if (pagado > Venta.Total)
                    {
                        cambio = pagado - Venta.Total;
                        cambio = (Math.Truncate(cambio * 100) / 100);
                        label7.Text = "$" + cambio.ToString();
                    }
                    else
                    {
                        cambio = 0;
                        cambio = (Math.Truncate(cambio * 100) / 100);
                        label7.Text = "$" + cambio.ToString();
                    }
                }
                else
                {
                    cambio = 0;
                    cambio = (Math.Truncate(cambio * 100) / 100);
                    label7.Text = "$" + cambio.ToString();
                }
            }
            else
            {
                MessageBox.Show("Seleccionar metodo a eliminar", "Error!", MessageBoxButtons.OK);
            }
        }

        //FINALIZAR COMPRA
        private void button1_Click(object sender, EventArgs e)
        {
            if(pagado >= Venta.Total)
            {
                Venta_ venta = new Venta_();
                venta.NumeroRecibo = label9.Text;
                venta.Subtotal = Venta.Total + Venta.DescTotal;
                venta.Total = Venta.Total;
                venta.Cambio = cambio;
                venta.FechaVenta = DateTime.Now;
                venta.NumeroCaja = InicioSesion.Caja;
                venta.NotaCredito_ID = "-1";
                InicioSesion.ListaVentas.Add(venta);

                //INSERTAR VENTA CON UN PROC,
                //GUARDAR METODOS DE PAGO EN LA TABLA INTERMEDIA,
                //CERRAR PANTALLA,ACTUALIZAR CANTIDAD DE PRODUCTOS Y LIMPIAR PANTALLA DE VENTA
                SqlCommand c = new SqlCommand("InsertarVenta", InicioSesion.conexion.Conectarbd);
                c.CommandType = CommandType.StoredProcedure;
                c.Parameters.AddWithValue("@NumeroRecibo", venta.NumeroRecibo);
                c.Parameters.AddWithValue("@Subtotal", venta.Subtotal);
                c.Parameters.AddWithValue("@Total", venta.Total);
                c.Parameters.AddWithValue("@FechaVenta", venta.FechaVenta);
                c.Parameters.AddWithValue("@NumeroCaja", venta.NumeroCaja);
                c.Parameters.AddWithValue("@Cambio", venta.Cambio);
                c.Parameters.AddWithValue("@NotaCredito_ID", venta.NotaCredito_ID);
                c.ExecuteNonQuery();

                foreach (DataGridViewRow fila in dataGridView1.Rows)
                {
                    foreach (MetodPago metodo in InicioSesion.ListaMetodosPago)
                    {
                        if (metodo.NombreMetodo == fila.Cells[0].Value.ToString())
                        {
                            SqlCommand c1 = new SqlCommand("Insertar_VENTA_METODOPAGO", InicioSesion.conexion.Conectarbd);
                            c1.CommandType = CommandType.StoredProcedure;
                            c1.Parameters.AddWithValue("@CantidadTotal", Convert.ToDouble(fila.Cells[1].Value));
                            c1.Parameters.AddWithValue("@NumeroRecibo", label9.Text);
                            c1.Parameters.AddWithValue("@Pago_ID", metodo.Pago_ID);
                            c1.ExecuteNonQuery();
                            break;
                        }
                    }
                }
                foreach (DataGridViewRow fila in Venta.tabla.Rows)
                {
                    foreach (Producto producto in InicioSesion.ListaProductos)
                    {
                        if (producto.CodigoProducto == fila.Cells[0].Value.ToString())
                        {
                            SqlCommand c1 = new SqlCommand("Insertar_PRODUCTO_VENTA", InicioSesion.conexion.Conectarbd);
                            c1.CommandType = CommandType.StoredProcedure;
                            c1.Parameters.AddWithValue("@Cantidad", Convert.ToInt32(fila.Cells[3].Value));
                            c1.Parameters.AddWithValue("@Subtotal", Convert.ToDouble(fila.Cells[5].Value));
                            c1.Parameters.AddWithValue("@CodigoProducto", producto.CodigoProducto);
                            c1.Parameters.AddWithValue("@NumeroRecibo", label9.Text);
                            c1.ExecuteNonQuery();

                            producto.Existencia = producto.Existencia - Convert.ToInt32(fila.Cells[3].Value);
                            producto.UnidadesVendidas = producto.UnidadesVendidas + Convert.ToInt32(fila.Cells[3].Value);
                            SqlCommand c2 = new SqlCommand("ActualizarProducto", InicioSesion.conexion.Conectarbd);
                            c2.CommandType = CommandType.StoredProcedure;
                            c2.Parameters.AddWithValue("@CodigoProducto", producto.CodigoProducto);
                            c2.Parameters.AddWithValue("@Nombre", producto.Nombre);
                            c2.Parameters.AddWithValue("@Descripcion", producto.Descripcion);
                            c2.Parameters.AddWithValue("@UnidadMedida", producto.UnidadMedida);
                            c2.Parameters.AddWithValue("@Costo", producto.Costo);
                            c2.Parameters.AddWithValue("@PrecioUnitario", producto.PrecioUnitario);
                            c2.Parameters.AddWithValue("@FechaAlta", producto.FechaAlta.Date);
                            c2.Parameters.AddWithValue("@Existencia", producto.Existencia);
                            c2.Parameters.AddWithValue("@PuntoReorden", producto.PuntoReorden);
                            c2.Parameters.AddWithValue("@UnidadesVendidas", producto.UnidadesVendidas);
                            c2.Parameters.AddWithValue("@Merma", producto.Merma);
                            c2.Parameters.AddWithValue("@ClaveDepartamento", producto.ClaveDepartamento);
                            c2.ExecuteNonQuery();
                            break;
                        }
                    }
                }


                MessageBox.Show("Venta finalizada!!!", "Hecho!", MessageBoxButtons.OK);

                this.Hide();
            }
            else
            {
                MessageBox.Show("La cantidad a pagar no es igual o superior al total a pagar", "Error!", MessageBoxButtons.OK);
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            n = e.RowIndex;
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

            foreach(Venta_ venta in InicioSesion.ListaVentas)
            {
                if(venta.NumeroRecibo == numero)
                {
                    numero = GenerarNumero();
                    break;
                }
            }
            return numero;
        }
    }
}
