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
    public partial class Departamentos : Form
    {
        public int n { get; set; }
        public Departamentos()
        {
            InitializeComponent();
        }

        private void Departamentos_Load(object sender, EventArgs e)
        {
            SqlCommand c = new SqlCommand("BuscarDepartamento", InicioSesion.conexion.Conectarbd);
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
            //CLAVE DEPARTAMENTO
            if (string.IsNullOrEmpty(textBox2.Text))
            {
                MessageBox.Show("No se ha ingresado la clave de departamento", "Error!", MessageBoxButtons.OK);
            }
            else
            {
                bool v = false;

                foreach (var a in InicioSesion.ListaDepartamentos)
                {
                    if (a.ClaveDepartamento == textBox2.Text)
                    {
                        v = true;
                        break;
                    }
                }
                if (v == true)
                {
                    MessageBox.Show("Esta clave de departamento ya existe", "Error!", MessageBoxButtons.OK);
                }
                else
                {
                    bandera = 1;
                }
            }
            //NOMBRE DEPARTAMENTO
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
            //INSERTAR DEPARTAMENTO
            if (bandera == 2)
            {
                Departamento DepInsertar = new Departamento();
                DepInsertar.ClaveDepartamento = textBox2.Text;
                DepInsertar.NombreDepartamento = textBox3.Text;
                InicioSesion.ListaDepartamentos.Add(DepInsertar);

                SqlCommand c = new SqlCommand("InsertarDepartamento", InicioSesion.conexion.Conectarbd);
                c.CommandType = CommandType.StoredProcedure;
                c.Parameters.AddWithValue("@ClaveDepartamento", DepInsertar.ClaveDepartamento);
                c.Parameters.AddWithValue("@NombreDepartamento", DepInsertar.NombreDepartamento);
                c.ExecuteNonQuery();

                MessageBox.Show("Se ha ingresado el departamento", "Hecho!", MessageBoxButtons.OK);

                SqlCommand a = new SqlCommand("BuscarDepartamento", InicioSesion.conexion.Conectarbd);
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

            foreach (var b in InicioSesion.ListaDepartamentos)
            {
                if (dataGridView1.Rows[n].Cells[0].Value.ToString() == b.ClaveDepartamento.ToString())
                {
                    //NOMBRE DEPARTAMENTO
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
                        b.NombreDepartamento = textBox3.Text;

                        SqlCommand c = new SqlCommand("ActualizarDepartamento", InicioSesion.conexion.Conectarbd);
                        c.CommandType = CommandType.StoredProcedure;
                        c.Parameters.AddWithValue("@ClaveDepartamento", b.ClaveDepartamento);
                        c.Parameters.AddWithValue("@NombreDepartamento", b.NombreDepartamento);
                        c.ExecuteNonQuery();

                        SqlCommand a = new SqlCommand("BuscarDepartamento", InicioSesion.conexion.Conectarbd);
                        a.CommandType = CommandType.StoredProcedure;
                        a.Parameters.AddWithValue("@Condicion", "");
                        SqlDataAdapter sd = new SqlDataAdapter(a);
                        DataTable tabla = new DataTable();
                        sd.Fill(tabla);
                        dataGridView1.DataSource = tabla;

                        MessageBox.Show("Se ha actualizado el cajero ", "Hecho!", MessageBoxButtons.OK);
                    }
                    v = true;
                    break;
                }
            }
            if (v == false)
            {
                MessageBox.Show("No se ha escogido ningun cajero para editar", "Error!", MessageBoxButtons.OK);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (n != -1)
            {
                bool v = false;
                foreach (var a in InicioSesion.ListaDepartamentos)
                {
                    if (dataGridView1.Rows[n].Cells[0].Value.ToString() == a.ClaveDepartamento.ToString())
                    {
                        

                        SqlCommand c = new SqlCommand("EliminarDepartamento", InicioSesion.conexion.Conectarbd);
                        c.CommandType = CommandType.StoredProcedure;
                        c.Parameters.AddWithValue("@ClaveDepartamento", a.ClaveDepartamento);
                        c.ExecuteNonQuery();

                        InicioSesion.ListaDepartamentos.Remove(a);

                        MessageBox.Show("Se ha eliminado el departamento", "Hecho!", MessageBoxButtons.OK);
                        v = true;
                        break;
                    }
                }
                if (v == true)
                {
                    SqlCommand a = new SqlCommand("BuscarDepartamento", InicioSesion.conexion.Conectarbd);
                    a.CommandType = CommandType.StoredProcedure;
                    a.Parameters.AddWithValue("@Condicion", "");
                    SqlDataAdapter sd = new SqlDataAdapter(a);
                    DataTable tabla = new DataTable();
                    sd.Fill(tabla);
                    dataGridView1.DataSource = tabla;
                }
                else
                {
                    MessageBox.Show("No se encontro el departamento", "Error!", MessageBoxButtons.OK);
                }
            }
            else
            {
                MessageBox.Show("No se ha seleccionado ninguna fila", "Error!", MessageBoxButtons.OK);
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            SqlCommand c = new SqlCommand("BuscarDepartamento", InicioSesion.conexion.Conectarbd);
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
                foreach (var a in InicioSesion.ListaDepartamentos)
                {
                    if (dataGridView1.Rows[n].Cells[0].Value.ToString() == a.ClaveDepartamento.ToString())
                    {
                        textBox2.Text = a.ClaveDepartamento.ToString();
                        textBox3.Text = a.NombreDepartamento.ToString();
                        break;
                    }
                }
            }
        }
    }
}
