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
    public partial class Cajas : Form
    {
        public int n { get; set; }
        public Cajas()
        {
            InitializeComponent();
        }

        private void Cajas_Load(object sender, EventArgs e)
        {
            SqlCommand c = new SqlCommand("ConsultarCaja", InicioSesion.conexion.Conectarbd);
            c.CommandType = CommandType.StoredProcedure;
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
                textBox2.Text = dataGridView1.Rows[n].Cells[0].Value.ToString();

                if(Convert.ToInt32(dataGridView1.Rows[n].Cells[1].Value) == 1)
                {
                    checkBox1.Checked=true;
                }
                else
                {
                    checkBox1.Checked = false;
                }
            }
        }
        //AGREGAR CAJA
        private void button1_Click(object sender, EventArgs e)
        {
            int bandera = 0;
            //NUMERO CAJA
            if (Int32.TryParse(textBox2.Text, out int idcaja) == false)
            {
                MessageBox.Show("El numero de caja solo acepta enteros mayores a cero", "Error!", MessageBoxButtons.OK);
            }
            else
            {
                if (idcaja < 0)
                {
                    MessageBox.Show("El numero de caja solo acepta enteros mayores a cero", "Error!", MessageBoxButtons.OK);

                }
                else
                {
                    bool v = false;

                    foreach (var a in InicioSesion.ListaCajas)
                    {
                        if (a.NumeroCaja == Convert.ToInt32(textBox2.Text))
                        {
                            v = true;
                            break;
                        }
                    }
                    if (v == true)
                    {
                        MessageBox.Show("Este numero de caja ya existe", "Error!", MessageBoxButtons.OK);
                    }
                    else
                    {
                        bandera = 1;
                    }
                }
            }
            //INSERTAR CAJA
            if (bandera == 1)
            {
                Caja cajanueva = new Caja();
                cajanueva.NumeroCaja = Int32.Parse(textBox2.Text);
                if (checkBox1.Checked == true)
                {
                    cajanueva.Abierta = 1;
                }
                else
                {
                    cajanueva.Abierta = 0;
                }
                InicioSesion.ListaCajas.Add(cajanueva);

                SqlCommand c = new SqlCommand("InsertarCaja", InicioSesion.conexion.Conectarbd);
                c.CommandType = CommandType.StoredProcedure;
                c.Parameters.AddWithValue("@NumeroCaja", cajanueva.NumeroCaja);
                c.Parameters.AddWithValue("@Abierta", cajanueva.Abierta);
                c.ExecuteNonQuery();

                MessageBox.Show("Se ha ingresado la caja", "Hecho!", MessageBoxButtons.OK);

                SqlCommand a = new SqlCommand("ConsultarCaja", InicioSesion.conexion.Conectarbd);
                a.CommandType = CommandType.StoredProcedure;
                SqlDataAdapter sd = new SqlDataAdapter(a);
                DataTable tabla = new DataTable();
                sd.Fill(tabla);
                dataGridView1.DataSource = tabla;
            }
        }
        //EDITAR CAJA
        private void button2_Click(object sender, EventArgs e)
        {
            if (n > -1)
            {
                int bandera = 0;
                //bool v = false;

                foreach (var b in InicioSesion.ListaCajas)
                {
                    if (dataGridView1.Rows[n].Cells[0].Value.ToString() == b.NumeroCaja.ToString())
                    {
                        //CAJA ACTUAL?
                        if (b.NumeroCaja == InicioSesion.Caja)
                        {
                            MessageBox.Show("No se puede editar la caja en la que estas", "Error!", MessageBoxButtons.OK);
                        }
                        else
                        {
                            bandera = 1;
                        }
                        //EDITAR
                        if (bandera == 1)
                        {
                            if (checkBox1.Checked == true)
                            {
                                b.Abierta = 1;
                            }
                            else
                            {
                                b.Abierta = 0;
                            }

                            SqlCommand c = new SqlCommand("ActualizarCaja", InicioSesion.conexion.Conectarbd);
                            c.CommandType = CommandType.StoredProcedure;
                            c.Parameters.AddWithValue("@NumeroCaja", b.NumeroCaja);
                            c.Parameters.AddWithValue("@Abierta", b.Abierta);
                            c.ExecuteNonQuery();

                            SqlCommand a = new SqlCommand("ConsultarCaja", InicioSesion.conexion.Conectarbd);
                            a.CommandType = CommandType.StoredProcedure;
                            SqlDataAdapter sd = new SqlDataAdapter(a);
                            DataTable tabla = new DataTable();
                            sd.Fill(tabla);
                            dataGridView1.DataSource = tabla;

                            MessageBox.Show("Se ha actualizado la caja", "Hecho!", MessageBoxButtons.OK);

                            //v = true;
                            break;
                        }
                    }
                }
                //if (v == false)
                //{
                //    MessageBox.Show("No se ha escogido ninguna caja para editar", "Error!", MessageBoxButtons.OK);
                //}
            }
            else
            {
                MessageBox.Show("No se ha escogido ninguna caja para editar", "Error!", MessageBoxButtons.OK);
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(textBox1.Text) == false)
            {
                SqlCommand a = new SqlCommand("BuscarCaja", InicioSesion.conexion.Conectarbd);
                a.CommandType = CommandType.StoredProcedure;
                a.Parameters.AddWithValue("@NumeroCaja", Convert.ToInt32(textBox1.Text));
                SqlDataAdapter sd = new SqlDataAdapter(a);
                DataTable tabla = new DataTable();
                sd.Fill(tabla);
                dataGridView1.DataSource = tabla;
            }
            else if (string.IsNullOrEmpty(textBox1.Text) == true)
            {
                SqlCommand a = new SqlCommand("ConsultarCaja", InicioSesion.conexion.Conectarbd);
                a.CommandType = CommandType.StoredProcedure;
                SqlDataAdapter sd = new SqlDataAdapter(a);
                DataTable tabla = new DataTable();
                sd.Fill(tabla);
                dataGridView1.DataSource = tabla;
            }
        }

        private void textBox1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }

        //ELIMINAR
        private void button3_Click(object sender, EventArgs e)
        {
            if (n > -1)
            {
                foreach (var a in InicioSesion.ListaCajas)
                {
                    if (dataGridView1.Rows[n].Cells[0].Value.ToString() == a.NumeroCaja.ToString())
                    {
                        if (a.NumeroCaja == InicioSesion.Caja)
                        {
                            MessageBox.Show("No se puede eliminar la caja en la que estas", "Error!", MessageBoxButtons.OK);
                            break;
                        }
                        else
                        {
                            SqlCommand c = new SqlCommand("EliminarCaja", InicioSesion.conexion.Conectarbd);
                            c.CommandType = CommandType.StoredProcedure;
                            c.Parameters.AddWithValue("@NumeroCaja", a.NumeroCaja);
                            c.ExecuteNonQuery();

                            SqlCommand c1 = new SqlCommand("ConsultarCaja", InicioSesion.conexion.Conectarbd);
                            c1.CommandType = CommandType.StoredProcedure;
                            SqlDataAdapter sd = new SqlDataAdapter(c1);
                            DataTable tabla = new DataTable();
                            sd.Fill(tabla);
                            dataGridView1.DataSource = tabla;

                            InicioSesion.ListaCajas.Remove(a);

                            MessageBox.Show("Se ha eliminado la caja", "Hecho!", MessageBoxButtons.OK);
                            n = -1;
                            break;
                        }
                    }
                }
            }
            else
            {
                MessageBox.Show("No se ha escogido ninguna caja para eliminar", "Error!", MessageBoxButtons.OK);
            }
        }

    }
}
