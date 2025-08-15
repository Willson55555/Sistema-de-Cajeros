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
    public partial class Descuentos : Form
    {
        public int m { get; set; }
        public int n { get; set; }
        public Descuentos()
        {
            InitializeComponent();
        }

        private void Descuentos_Load(object sender, EventArgs e)
        {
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
            tabla.Columns.Remove("Existencia");
            tabla.Columns.Remove("Punto de reorden");
            tabla.Columns.Remove("Unidades vendidas");
            tabla.Columns.Remove("Merma");
            tabla.Columns.Remove("Departamento");
            dataGridView2.DataSource = tabla;

            SqlCommand c1 = new SqlCommand("ConsultarDescuentos", InicioSesion.conexion.Conectarbd);
            c1.CommandType = CommandType.StoredProcedure;
            SqlDataAdapter sdd = new SqlDataAdapter(c1);
            DataTable tabla2 = new DataTable();
            sdd.Fill(tabla2);
            dataGridView1.DataSource = tabla2;
        }
        //AGREGAR DESCUENTO
        private void button1_Click(object sender, EventArgs e)
        {
            int bandera = 0;
            //iD
            if (Int32.TryParse(textBox2.Text, out int numAux) == false) {
                MessageBox.Show("El ID solo debe contener numeros enteros", "Error!", MessageBoxButtons.OK);
            }
            else
            {
                bool v = false;

                foreach (var a in InicioSesion.ListaDescuentos)
                {
                    int idaux = Convert.ToInt32(textBox2.Text);
                    if (a.Descuento_ID == idaux)
                    {
                        v = true;
                        break;
                    }
                }
                if (v == true)
                {
                    MessageBox.Show("Este ID ya existe", "Error!", MessageBoxButtons.OK);
                }
                else
                {
                    bandera = 1;
                }
            }
            //FECHA INICIO
            if (bandera == 1)
            {
                if (dateTimePicker1.Value.Date < DateTime.Now.Date)
                {
                    MessageBox.Show("La fecha de inicio debe ser mayor o igual de la fecha actual", "Error!", MessageBoxButtons.OK);
                }
                else if (dateTimePicker1.Value.Date <= dateTimePicker2.Value.Date)
                {
                    bandera = 2;
                }
                else
                {
                    MessageBox.Show("La fecha de inicio debe ser menor o igual a la fecha de fin", "Error!", MessageBoxButtons.OK);
                }
            }
            //FECHA FIN
            if (bandera == 2)
            {
                if (dateTimePicker2.Value.Date < DateTime.Now.Date)
                {
                    MessageBox.Show("La fecha de fin debe ser mayor o igual de la fecha actual", "Error!", MessageBoxButtons.OK);
                }
                else if (dateTimePicker2.Value.Date >= dateTimePicker1.Value.Date)
                {
                    bandera = 3;
                }
                else {
                    MessageBox.Show("La fecha de fin debe ser mayor o igual a la fecha de inicio", "Error!", MessageBoxButtons.OK);
                }
            }
            //VALOR
            if (bandera == 3)
            {
                double aux;
                if (double.TryParse(textBox3.Text, out aux) == false)
                {
                    MessageBox.Show("El valor solo debe contener numeros decimales", "Error!", MessageBoxButtons.OK);
                }
                else if(aux>0 && aux <= 1)
                {
                    bandera = 4;
                }
                else
                {
                    MessageBox.Show("El valor deber mayor a 0 y menor o igual a 1", "Error!", MessageBoxButtons.OK);
                }
            }
            //PRODUCTO
            if (bandera == 4)
            {
                if (string.IsNullOrEmpty(textBox4.Text) == false)
                {
                    bool v = false;

                    foreach (var a in InicioSesion.ListaProductos)
                    {
                        if (a.CodigoProducto == textBox4.Text)
                        {
                            v = true;
                            break;
                        }
                    }
                    if (v == true)
                    {
                        bandera = 5;
                    }
                    else
                    {
                        MessageBox.Show("No se ha seleccionado el producto", "Error!", MessageBoxButtons.OK);
                    }
                }
                else
                {
                    MessageBox.Show("No se ha seleccionado el producto", "Error!", MessageBoxButtons.OK);
                }
            }
            //INSERTAR
            if (bandera == 5)
            {
                Descuento DescuentoIngresar = new Descuento();
                DescuentoIngresar.Descuento_ID = Convert.ToInt32(textBox2.Text);
                DescuentoIngresar.FechaInicio = dateTimePicker1.Value.Date;
                DescuentoIngresar.FechaFin = dateTimePicker2.Value.Date;
                DescuentoIngresar.Valor = Convert.ToDouble(textBox3.Text);
                DescuentoIngresar.CodigoProducto = textBox4.Text;
                InicioSesion.ListaDescuentos.Add(DescuentoIngresar);

                SqlCommand c = new SqlCommand("InsertarDescuento", InicioSesion.conexion.Conectarbd);
                c.CommandType = CommandType.StoredProcedure;
                c.Parameters.AddWithValue("@Descuento_ID", DescuentoIngresar.Descuento_ID);
                c.Parameters.AddWithValue("@FechaInicio", DescuentoIngresar.FechaInicio);
                c.Parameters.AddWithValue("@FechaFin", DescuentoIngresar.FechaFin);
                c.Parameters.AddWithValue("@Valor", DescuentoIngresar.Valor);
                c.Parameters.AddWithValue("@CodigoProducto", DescuentoIngresar.CodigoProducto);
                c.ExecuteNonQuery();

                SqlCommand a = new SqlCommand("ConsultarDescuentos", InicioSesion.conexion.Conectarbd);
                a.CommandType = CommandType.StoredProcedure;

                MessageBox.Show("Se ha ingresado el descuento", "Hecho!", MessageBoxButtons.OK);

                SqlDataAdapter sd = new SqlDataAdapter(a);
                DataTable tabla = new DataTable();
                sd.Fill(tabla);
                dataGridView1.DataSource = tabla;
            }
        }
        //EDITAR DESCUENTO
        private void button2_Click(object sender, EventArgs e)
        {
            if (n > -1)
            {
                foreach (var des in InicioSesion.ListaDescuentos)
                {
                    if (dataGridView1.Rows[n].Cells[0].Value.ToString() == des.Descuento_ID.ToString())
                    {
                        int bandera = 1;
                        //FECHA INICIO
                        if (bandera == 1)
                        {
                            if (dateTimePicker1.Value.Date < DateTime.Now.Date)
                            {
                                MessageBox.Show("La fecha de inicio debe ser mayor o igual de la fecha actual", "Error!", MessageBoxButtons.OK);
                            }
                            else if (dateTimePicker1.Value.Date <= dateTimePicker2.Value.Date)
                            {
                                bandera = 2;
                            }
                            else
                            {
                                MessageBox.Show("La fecha de inicio debe ser menor o igual a la fecha de fin", "Error!", MessageBoxButtons.OK);
                            }
                        }
                        //FECHA FIN
                        if (bandera == 2)
                        {
                            if (dateTimePicker2.Value.Date < DateTime.Now.Date)
                            {
                                MessageBox.Show("La fecha de fin debe ser mayor o igual de la fecha actual", "Error!", MessageBoxButtons.OK);
                            }
                            else if (dateTimePicker2.Value.Date >= dateTimePicker1.Value.Date)
                            {
                                bandera = 3;
                            }
                            else
                            {
                                MessageBox.Show("La fecha de fin debe ser mayor o igual a la fecha de inicio", "Error!", MessageBoxButtons.OK);
                            }
                        }
                        //VALOR
                        if (bandera == 3)
                        {
                            double aux;
                            if (double.TryParse(textBox2.Text, out aux) == false)
                            {
                                MessageBox.Show("El valor solo debe contener numeros decimales", "Error!", MessageBoxButtons.OK);
                            }
                            else if (aux > 0 && aux <= 1)
                            {
                                bandera = 4;
                            }
                            else
                            {
                                MessageBox.Show("El valor deber mayor a 0 y menor o igual a 1", "Error!", MessageBoxButtons.OK);
                            }
                        }
                        //PRODUCTO
                        if (bandera == 4)
                        {
                            if (string.IsNullOrEmpty(textBox4.Text) == false)
                            {
                                bool v = false;

                                foreach (var a in InicioSesion.ListaProductos)
                                {
                                    if (a.CodigoProducto == textBox4.Text)
                                    {
                                        v = true;
                                        break;
                                    }
                                }
                                if (v == true)
                                {
                                    bandera = 5;
                                }
                                else
                                {
                                    MessageBox.Show("No se ha seleccionado el producto", "Error!", MessageBoxButtons.OK);
                                }
                            }
                            else
                            {
                                MessageBox.Show("No se ha seleccionado el producto", "Error!", MessageBoxButtons.OK);
                            }
                        }
                        //EDITAR
                        if (bandera == 5)
                        {
                            des.FechaInicio = dateTimePicker1.Value.Date;
                            des.FechaFin = dateTimePicker2.Value.Date;
                            des.Valor = Convert.ToDouble(textBox3.Text);
                            des.CodigoProducto = textBox4.Text;

                            SqlCommand c = new SqlCommand("ActualizarDescuento", InicioSesion.conexion.Conectarbd);
                            c.CommandType = CommandType.StoredProcedure;
                            c.Parameters.AddWithValue("@Descuento_ID", des.Descuento_ID);
                            c.Parameters.AddWithValue("@FechaInicio", des.FechaInicio);
                            c.Parameters.AddWithValue("@FechaFin", des.FechaFin);
                            c.Parameters.AddWithValue("@Valor", des.Valor);
                            c.Parameters.AddWithValue("@CodigoProducto", des.CodigoProducto);
                            c.ExecuteNonQuery();

                            SqlCommand a = new SqlCommand("ConsultarDescuentos", InicioSesion.conexion.Conectarbd);
                            a.CommandType = CommandType.StoredProcedure;

                            MessageBox.Show("Se ha ingresado el descuento", "Hecho!", MessageBoxButtons.OK);

                            SqlDataAdapter sd = new SqlDataAdapter(a);
                            DataTable tabla = new DataTable();
                            sd.Fill(tabla);
                            dataGridView1.DataSource = tabla;

                            n = -1;
                            break;
                        }
                    }
                }
            }
            else
            {
                MessageBox.Show("No se ha escogido ningun descuento para editar", "Error!", MessageBoxButtons.OK);
            }

        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            n = e.RowIndex;
            if (n > -1)
            {
                foreach (var a in InicioSesion.ListaDescuentos)
                {
                    if (dataGridView1.Rows[n].Cells[0].Value.ToString() == a.Descuento_ID.ToString())
                    {
                        textBox2.Text = a.Descuento_ID.ToString();
                        dateTimePicker1.Text = a.FechaInicio.ToString();
                        dateTimePicker2.Text = a.FechaFin.ToString();
                        textBox3.Text = a.Valor.ToString();
                        textBox4.Text = a.CodigoProducto.ToString();
                        break;
                    }
                }
            }
        }
        private void dataGridView2_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            m = e.RowIndex;
            if (m > -1)
            {
                foreach (var a in InicioSesion.ListaProductos)
                {
                    if (dataGridView2.Rows[m].Cells[0].Value.ToString() == a.CodigoProducto.ToString())
                    {
                        textBox4.Text = a.CodigoProducto.ToString();
                        break;
                    }
                }
            }
        }

        private void textBox1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(textBox1.Text) == false)
            {
                SqlCommand a = new SqlCommand("BuscarDescuento", InicioSesion.conexion.Conectarbd);
                a.CommandType = CommandType.StoredProcedure;
                a.Parameters.AddWithValue("@Condicion", Convert.ToInt32(textBox1.Text));
                SqlDataAdapter sd = new SqlDataAdapter(a);
                DataTable tabla = new DataTable();
                sd.Fill(tabla);
                dataGridView1.DataSource = tabla;
            }
            else if (string.IsNullOrEmpty(textBox1.Text) == true)
            {
                SqlCommand a = new SqlCommand("ConsultarDescuentos", InicioSesion.conexion.Conectarbd);
                a.CommandType = CommandType.StoredProcedure;
                SqlDataAdapter sd = new SqlDataAdapter(a);
                DataTable tabla = new DataTable();
                sd.Fill(tabla);
                dataGridView1.DataSource = tabla;
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (n > -1)
            {
                foreach (var a in InicioSesion.ListaDescuentos)
                {
                    if (dataGridView1.Rows[n].Cells[0].Value.ToString() == a.Descuento_ID.ToString())
                    {
                        //HACER LO MISMO AQUI QUE EN CAJAS
                        //Y SI PUEDO LOS PRECIOS EN GENERAL
                        SqlCommand c = new SqlCommand("EliminarDescuento", InicioSesion.conexion.Conectarbd);
                        c.CommandType = CommandType.StoredProcedure;
                        c.Parameters.AddWithValue("@Descuento_ID", a.Descuento_ID);
                        c.ExecuteNonQuery();

                        SqlCommand c1 = new SqlCommand("ConsultarDescuentos", InicioSesion.conexion.Conectarbd);
                        c1.CommandType = CommandType.StoredProcedure;
                        SqlDataAdapter sd = new SqlDataAdapter(c1);
                        DataTable tabla = new DataTable();
                        sd.Fill(tabla);
                        dataGridView1.DataSource = tabla;

                        InicioSesion.ListaDescuentos.Remove(a);

                        MessageBox.Show("Se ha eliminado el descuento", "Hecho!", MessageBoxButtons.OK);

                        break;
                        
                    }
                }
            }
            else
            {
                MessageBox.Show("No se ha escogido un descuento para eliminar", "Error!", MessageBoxButtons.OK);
            }
        }
    }
}
