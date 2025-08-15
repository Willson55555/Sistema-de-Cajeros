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
    public partial class MetodosPago : Form
    {
        public int n { get; set; }

        public MetodosPago()
        {
            InitializeComponent();
        }

        private void MetodosPago_Load(object sender, EventArgs e)
        {
            SqlCommand c = new SqlCommand("BuscarMetodoPago", InicioSesion.conexion.Conectarbd);
            c.CommandType = CommandType.StoredProcedure;
            c.Parameters.AddWithValue("@Condicion", "");
            SqlDataAdapter sd = new SqlDataAdapter(c);
            DataTable tabla = new DataTable();
            sd.Fill(tabla);
            dataGridView1.DataSource = tabla;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int bandera = 0;
            //ID METODO DE PAGO
            if (string.IsNullOrEmpty(textBox2.Text))
            {
                MessageBox.Show("No se ha ingresado el ID", "Error!", MessageBoxButtons.OK);
            }
            else
            {
                if (textBox2.Text.All(char.IsDigit) == true)
                {
                    bool v = false;

                    foreach (var a in InicioSesion.ListaMetodosPago)
                    {
                        if (a.Pago_ID == Int32.Parse(textBox2.Text))
                        {
                            v = true;
                            break;
                        }
                    }
                    if (v == true)
                    {
                        MessageBox.Show("Esta ID ya existe", "Error!", MessageBoxButtons.OK);
                    }
                    else
                    {
                        bandera = 1;
                    }
                }
                else
                {
                    MessageBox.Show("Solo se deben ingresar numeros en el ID", "Error!", MessageBoxButtons.OK);

                }
               
            }
            //NOMBRE METODO DE PAGO
            if (bandera == 1)
            {
                if (string.IsNullOrEmpty(textBox3.Text))
                {
                    MessageBox.Show("El nombre no ha sido ingresado", "Error!", MessageBoxButtons.OK);
                }
                else
                {
                    bool v = false;
                    for (int i = 0; i < textBox3.Text.Length; i++)
                    {
                        if (((textBox3.Text[i] >= 65 && textBox3.Text[i] <= 90) || (textBox3.Text[i] >= 97 && textBox3.Text[i] <= 122) || textBox3.Text[i] == 32 || textBox3.Text[i] == 'ñ') == false)
                        {
                            v = true;
                            break;
                        }
                    }
                    if (v == true)
                    {
                        MessageBox.Show("El nombre solo acepta letras", "Error!", MessageBoxButtons.OK);
                    }
                    else
                    {
                        bandera = 2;
                    }
                }
            }
            //INSERTAR METODO DE PAGO
            if (bandera == 2)
            {
                MetodPago MetodoInsertar = new MetodPago();
                MetodoInsertar.Pago_ID = Int32.Parse(textBox2.Text);
                MetodoInsertar.NombreMetodo = textBox3.Text;
                InicioSesion.ListaMetodosPago.Add(MetodoInsertar);

                SqlCommand c = new SqlCommand("InsertarMetodoPago", InicioSesion.conexion.Conectarbd);
                c.CommandType = CommandType.StoredProcedure;
                c.Parameters.AddWithValue("@Pago_ID", MetodoInsertar.Pago_ID);
                c.Parameters.AddWithValue("@NombreMetodo", MetodoInsertar.NombreMetodo);
                c.ExecuteNonQuery();

                MessageBox.Show("Se ha ingresado el metodo de pago", "Hecho!", MessageBoxButtons.OK);

                SqlCommand a = new SqlCommand("BuscarMetodoPago", InicioSesion.conexion.Conectarbd);
                a.CommandType = CommandType.StoredProcedure;
                a.Parameters.AddWithValue("@Condicion", "");
                SqlDataAdapter sd = new SqlDataAdapter(a);
                DataTable tabla = new DataTable();
                sd.Fill(tabla);
                dataGridView1.DataSource = tabla;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            int bandera = 0;
            bool v = false;

            foreach (var b in InicioSesion.ListaMetodosPago)
            {
                if (dataGridView1.Rows[n].Cells[0].Value.ToString() == b.Pago_ID.ToString())
                {
                    //NOMBRE METODO
                    if (bandera == 0)
                    {
                        if (string.IsNullOrEmpty(textBox3.Text))
                        {
                            MessageBox.Show("No se ha ingresado el nombre", "Error!", MessageBoxButtons.OK);
                        }
                        else
                        {
                            bandera = 1;
                        }
                    }

                    //INSERTAR Y ACTUALIZAR DATOS
                    if (bandera == 1)
                    {
                        b.NombreMetodo = textBox3.Text;

                        SqlCommand c = new SqlCommand("ActualizarMetodoPago", InicioSesion.conexion.Conectarbd);
                        c.CommandType = CommandType.StoredProcedure;
                        c.Parameters.AddWithValue("@Pago_ID", b.Pago_ID);
                        c.Parameters.AddWithValue("@NombreMetodo", b.NombreMetodo);
                        c.ExecuteNonQuery();

                        SqlCommand a = new SqlCommand("BuscarProducto", InicioSesion.conexion.Conectarbd);
                        a.CommandType = CommandType.StoredProcedure;
                        a.Parameters.AddWithValue("@Condicion", "");
                        SqlDataAdapter sd = new SqlDataAdapter(a);
                        DataTable tabla = new DataTable();
                        sd.Fill(tabla);
                        dataGridView1.DataSource = tabla;

                        MessageBox.Show("Se ha actualizado el metodo de pago ", "Hecho!", MessageBoxButtons.OK);
                    }
                    v = true;
                    break;
                }
            }
            if (v == false)
            {
                MessageBox.Show("No se ha escogido ningun metodo para editar", "Error!", MessageBoxButtons.OK);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (n != -1)
            {
                bool v = false;
                foreach (var a in InicioSesion.ListaMetodosPago)
                {
                    if (dataGridView1.Rows[n].Cells[0].Value.ToString() == a.Pago_ID.ToString())
                    {


                        SqlCommand c = new SqlCommand("EliminarMetodoPago", InicioSesion.conexion.Conectarbd);
                        c.CommandType = CommandType.StoredProcedure;
                        c.Parameters.AddWithValue("@Pago_ID", a.Pago_ID);
                        c.ExecuteNonQuery();

                        InicioSesion.ListaMetodosPago.Remove(a);

                        MessageBox.Show("Se ha eliminado el metodo de pago", "Hecho!", MessageBoxButtons.OK);
                        v = true;
                        break;
                    }
                }
                if (v == true)
                {
                    SqlCommand a = new SqlCommand("BuscarMetodoPago", InicioSesion.conexion.Conectarbd);
                    a.CommandType = CommandType.StoredProcedure;
                    a.Parameters.AddWithValue("@Condicion", "");
                    SqlDataAdapter sd = new SqlDataAdapter(a);
                    DataTable tabla = new DataTable();
                    sd.Fill(tabla);
                    dataGridView1.DataSource = tabla;
                }
                else
                {
                    MessageBox.Show("No se encontro el metodo de pago", "Error!", MessageBoxButtons.OK);
                }
            }
            else
            {
                MessageBox.Show("No se ha seleccionado ninguna fila", "Error!", MessageBoxButtons.OK);
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            SqlCommand c = new SqlCommand("BuscarMetodoPago", InicioSesion.conexion.Conectarbd);
            c.CommandType = CommandType.StoredProcedure;
            c.Parameters.AddWithValue("@Condicion", textBox1.Text);

            SqlDataAdapter sd = new SqlDataAdapter(c);
            DataTable tabla = new DataTable();
            sd.Fill(tabla);
            dataGridView1.DataSource = tabla;
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            n = e.RowIndex;

            if (n > -1)
            {
                foreach (var a in InicioSesion.ListaMetodosPago)
                {
                    if (dataGridView1.Rows[n].Cells[0].Value.ToString() == a.Pago_ID.ToString())
                    {
                        textBox2.Text = a.Pago_ID.ToString();
                        textBox3.Text = a.NombreMetodo.ToString();
                        break;
                    }
                }
            }
        }
    }
}
