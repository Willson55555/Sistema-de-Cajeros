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
    public partial class GestionProductos : Form
    {
        public int n { get; set; }
        public GestionProductos()
        {
            InitializeComponent();
        }

        private void GestionProductos_Load(object sender, EventArgs e)
        {
            SqlCommand c = new SqlCommand("BuscarProducto", InicioSesion.conexion.Conectarbd);
            c.CommandType = CommandType.StoredProcedure;
            c.Parameters.AddWithValue("@Condicion", "");
            SqlDataAdapter sd = new SqlDataAdapter(c);
            DataTable tabla = new DataTable();
            sd.Fill(tabla);
            foreach(DataRow row in tabla.Rows)
            {
               foreach (var b in InicioSesion.ListaDepartamentos)
                {
                    if (row.Field<string>("Departamento") == b.ClaveDepartamento)
                    {
                        row.SetField(11, b.NombreDepartamento);
                    }
                }
            }
            dataGridView1.DataSource = tabla;

            foreach (var dep in InicioSesion.ListaDepartamentos)
            {
                comboBox1.Items.Add(dep.NombreDepartamento);
            }

            //int n = 0;
            //foreach (var a in InicioSesion.ListaProductos)
            //{
            //    n = dataGridView1.Rows.Add();
            //    dataGridView1.Rows[n].Cells[0].Value = a.CodigoProducto;
            //    dataGridView1.Rows[n].Cells[1].Value = a.Nombre;
            //    dataGridView1.Rows[n].Cells[2].Value = a.Descripcion;
            //    foreach (var b in InicioSesion.ListaDepartamentos)
            //    {
            //        if (a.ClaveDepartamento == b.ClaveDepartamento)
            //        {
            //            dataGridView1.Rows[n].Cells[3].Value = b.NombreDepartamento;
            //        }
            //    }
            //    dataGridView1.Rows[n].Cells[4].Value = a.UnidadMedida;
            //    dataGridView1.Rows[n].Cells[5].Value = a.Costo;
            //    dataGridView1.Rows[n].Cells[6].Value = a.PrecioUnitario;
            //    dataGridView1.Rows[n].Cells[7].Value = a.FechaAlta;
            //    dataGridView1.Rows[n].Cells[8].Value = a.Existencia;
            //    dataGridView1.Rows[n].Cells[9].Value = a.PuntoReorden;
            //    dataGridView1.Rows[n].Cells[10].Value = a.UnidadesVendidas;
            //    dataGridView1.Rows[n].Cells[11].Value = a.Merma;
            //}
        }
        //AÑADIR PRODUCTO
        private void button2_Click(object sender, EventArgs e)
        {
            int bandera = 0;
            //CODIGO DE PRODUCTO
            if (string.IsNullOrEmpty(textBox2.Text))
            {
                MessageBox.Show("No se ha ingresado el codigo de producto", "Error!", MessageBoxButtons.OK);
            }
            else
            {
                bool v = false;

                foreach (var a in InicioSesion.ListaProductos)
                {
                    if (a.CodigoProducto == textBox2.Text)
                    {
                        v = true;
                        break;
                    }
                }
                if (v == true)
                {
                    MessageBox.Show("Este codigo de producto ya existe", "Error!", MessageBoxButtons.OK);
                }
                else
                {
                    bandera = 1;
                }
            }
            //NOMBRE
            if (bandera == 1)
            {
                if (string.IsNullOrEmpty(textBox9.Text))
                {
                    MessageBox.Show("No se ha ingresado el nombre", "Error!", MessageBoxButtons.OK);
                }
                else
                {
                    bandera = 2;
                }
            }
            //DESCRIPCION
            if (bandera == 2)
            {
                if (string.IsNullOrEmpty(textBox3.Text))
                {
                    MessageBox.Show("No se ha ingresado la descripcion", "Error!", MessageBoxButtons.OK);
                }
                else
                {
                    bandera = 3;
                }
            }
            //DEPARTAMENTO
            if (bandera == 3)
            {
                bool v = false;

                foreach (var a in InicioSesion.ListaDepartamentos)
                {
                    if (a.NombreDepartamento == comboBox1.Text)
                    {
                        v = true;
                        break;
                    }
                }
                if (v == true)
                {
                    bandera = 4;
                }
                else
                {
                    MessageBox.Show("No se ha escogido un departamento", "Error!", MessageBoxButtons.OK);
                }
            }
            //UNIDAD DE MEDIDA
            if (bandera == 4)
            {
                if (string.IsNullOrEmpty(textBox4.Text))
                {
                    MessageBox.Show("No se ha ingresado la unidad de medida", "Error!", MessageBoxButtons.OK);
                }
                else
                {
                    bandera = 5;
                }
            }
            //COSTO
            if (bandera == 5)
            {
                if (string.IsNullOrEmpty(textBox5.Text))
                {
                    MessageBox.Show("No se ha ingresado el costo", "Error!", MessageBoxButtons.OK);
                }
                else
                {
                    double numAux = 0;

                    //if (textBox5.Text.All(char.IsDigit) == false)
                    if (double.TryParse(textBox5.Text, out numAux) == false)
                    {
                        MessageBox.Show("El costo solo debe contener numeros", "Error!", MessageBoxButtons.OK);
                    }
                    else
                    {
                        bandera = 6;
                    }
                }
            }
            //PRECIO UNITARIO
            if (bandera == 6)
            {
                if (string.IsNullOrEmpty(textBox6.Text))
                {
                    MessageBox.Show("No se ha ingresado el precio unitario", "Error!", MessageBoxButtons.OK);
                }
                else
                {
                    double numAux = 0;

                    //if (textBox5.Text.All(char.IsDigit) == false)
                    if (double.TryParse(textBox6.Text, out numAux) == false)
                    {
                        MessageBox.Show("El precio unitario solo debe contener numeros", "Error!", MessageBoxButtons.OK);
                    }
                    else
                    {
                        bandera = 7;
                    }
                }
            }
            //FECHA DE ALTA
            if (bandera == 7)
            {
                if (dateTimePicker1.Value >= DateTime.Now)
                {
                    MessageBox.Show("La fecha de alta solo puede ser menor o igual a la fecha actual", "Error!", MessageBoxButtons.OK);
                }
                else
                {
                    bandera = 8;
                }
            }
            //EXISTENCIA
            if (bandera == 8)
            {
                if (string.IsNullOrEmpty(textBox8.Text))
                {
                    MessageBox.Show("No se ingresado la existencia", "Error!", MessageBoxButtons.OK);
                }
                else
                {
                    if (Int32.TryParse(textBox8.Text, out int aux) == false)
                    {
                        MessageBox.Show("La existencia solo debe contener numeros", "Error!", MessageBoxButtons.OK);
                    }
                    else
                    {
                        bandera = 9;
                    }
                }
            }
            //PUNTO DE REORDEN
            if (bandera == 9)
            {
                if (string.IsNullOrEmpty(textBox7.Text))
                {
                    MessageBox.Show("No se ingresado el punto de reorden", "Error!", MessageBoxButtons.OK);
                }
                else
                {
                    if (Int32.TryParse(textBox7.Text, out int aux) == false)
                    {
                        MessageBox.Show("El punto de reorden solo debe contener numeros", "Error!", MessageBoxButtons.OK);
                    }
                    else
                    {
                        bandera = 10;
                    }
                }
            }
            //UNIDADES VENDIDAS
            if (bandera == 10)
            {
                if (string.IsNullOrEmpty(textBox8.Text))
                {
                    MessageBox.Show("No se ha ingresado las unidades vendidas", "Error!", MessageBoxButtons.OK);
                }
                else
                {
                    if (Int32.TryParse(textBox8.Text, out int aux) == false)
                    {
                        MessageBox.Show("Unidades vendidas solo debe contener numeros", "Error!", MessageBoxButtons.OK);
                    }
                    else
                    {
                        bandera = 11;
                    }
                }
            }
            //MERMA
            if (bandera == 11)
            {
                if (string.IsNullOrEmpty(textBox11.Text))
                {
                    MessageBox.Show("No se ha ingresado la merma", "Error!", MessageBoxButtons.OK);
                }
                else
                {
                    if (Int32.TryParse(textBox11.Text, out int aux) == false)
                    {
                        MessageBox.Show("La merma solo debe contener numeros", "Error!", MessageBoxButtons.OK);
                    }
                    else
                    {
                        bandera = 12;
                    }
                }
            }
            //INSERTAR
            if (bandera == 12)
            {
                Producto ProductoInsertar = new Producto();
                ProductoInsertar.CodigoProducto = textBox2.Text;
                ProductoInsertar.Nombre = textBox9.Text;
                ProductoInsertar.Descripcion = textBox3.Text;
                foreach (var b in InicioSesion.ListaDepartamentos)
                {
                    if (comboBox1.Text == b.NombreDepartamento)
                    {
                        ProductoInsertar.ClaveDepartamento = b.ClaveDepartamento;
                    }
                }
                ProductoInsertar.UnidadMedida = textBox4.Text;
                ProductoInsertar.Costo = Convert.ToDouble(textBox5.Text);
                ProductoInsertar.PrecioUnitario = Convert.ToDouble(textBox6.Text);
                ProductoInsertar.FechaAlta = dateTimePicker1.Value.Date;
                ProductoInsertar.Existencia = Convert.ToInt32(textBox8.Text);
                ProductoInsertar.PuntoReorden = Convert.ToInt32(textBox7.Text);
                ProductoInsertar.UnidadesVendidas = Convert.ToInt32(textBox10.Text);
                ProductoInsertar.Merma = Convert.ToInt32(textBox11.Text);
                InicioSesion.ListaProductos.Add(ProductoInsertar);

                SqlCommand c = new SqlCommand("InsertarProducto", InicioSesion.conexion.Conectarbd);
                c.CommandType = CommandType.StoredProcedure;
                c.Parameters.AddWithValue("@CodigoProducto", ProductoInsertar.CodigoProducto);
                c.Parameters.AddWithValue("@Nombre", ProductoInsertar.Nombre);
                c.Parameters.AddWithValue("@Descripcion", ProductoInsertar.Descripcion);
                c.Parameters.AddWithValue("@UnidadMedida", ProductoInsertar.UnidadMedida);
                c.Parameters.AddWithValue("@Costo", ProductoInsertar.Costo);
                c.Parameters.AddWithValue("@PrecioUnitario", ProductoInsertar.PrecioUnitario);
                c.Parameters.AddWithValue("@FechaAlta", ProductoInsertar.FechaAlta.Date);
                c.Parameters.AddWithValue("@Existencia", ProductoInsertar.Existencia);
                c.Parameters.AddWithValue("@PuntoReorden", ProductoInsertar.PuntoReorden);
                c.Parameters.AddWithValue("@UnidadesVendidas", ProductoInsertar.UnidadesVendidas);
                c.Parameters.AddWithValue("@Merma", ProductoInsertar.Merma);
                c.Parameters.AddWithValue("@ClaveDepartamento", ProductoInsertar.ClaveDepartamento);
                c.ExecuteNonQuery();

                SqlCommand a = new SqlCommand("BuscarProducto", InicioSesion.conexion.Conectarbd);
                a.CommandType = CommandType.StoredProcedure;
                a.Parameters.AddWithValue("@Condicion", "");

                MessageBox.Show("Se ha ingresado el producto", "Hecho!", MessageBoxButtons.OK);

                SqlDataAdapter sd = new SqlDataAdapter(a);
                DataTable tabla = new DataTable();
                sd.Fill(tabla);
                foreach (DataRow row in tabla.Rows)
                {
                    foreach (var b in InicioSesion.ListaDepartamentos)
                    {
                        if (row.Field<string>("Departamento") == b.ClaveDepartamento)
                        {
                            row.SetField(11, b.NombreDepartamento);
                        }
                    }
                }
                dataGridView1.DataSource = tabla;

                SqlCommand com = new SqlCommand("PRODUCTO_CAJERO_HISTORIAL", InicioSesion.conexion.Conectarbd);
                com.CommandType = CommandType.StoredProcedure;
                com.Parameters.AddWithValue("@CodigoProducto", ProductoInsertar.CodigoProducto);
                com.Parameters.AddWithValue("@ClaveUsuario", InicioSesion.EmpleadoSistema.ClaveUsuario);
                com.ExecuteNonQuery();
            }
        }
        //EDITAR PRODUCTO
        private void button3_Click(object sender, EventArgs e)
        {
            int bandera = 1;
            bool verificador = false;

            foreach (var pro in InicioSesion.ListaProductos)
            {
                if (dataGridView1.Rows[n].Cells[0].Value.ToString() == pro.CodigoProducto.ToString())
                {
                    //NOMBRE
                    if (bandera == 1)
                    {
                        if (string.IsNullOrEmpty(textBox9.Text))
                        {
                            MessageBox.Show("No se ha ingresado el nombre", "Error!", MessageBoxButtons.OK);
                        }
                        else
                        {
                            bandera = 2;
                        }
                    }
                    //DESCRIPCION
                    if (bandera == 2)
                    {
                        if (string.IsNullOrEmpty(textBox3.Text))
                        {
                            MessageBox.Show("No se ha ingresado la descripcion", "Error!", MessageBoxButtons.OK);
                        }
                        else
                        {
                            bandera = 3;
                        }
                    }
                    //DEPARTAMENTO
                    if (bandera == 3)
                    {
                        bool v = false;

                        foreach (var a in InicioSesion.ListaDepartamentos)
                        {
                            if (a.NombreDepartamento == comboBox1.Text)
                            {
                                v = true;
                                break;
                            }
                        }
                        if (v == true)
                        {
                            bandera = 4;
                        }
                        else
                        {
                            MessageBox.Show("No se ha escogido un departamento", "Error!", MessageBoxButtons.OK);
                        }
                    }
                    //UNIDAD DE MEDIDA
                    if (bandera == 4)
                    {
                        if (string.IsNullOrEmpty(textBox4.Text))
                        {
                            MessageBox.Show("No se ha ingresado la unidad de medida", "Error!", MessageBoxButtons.OK);
                        }
                        else
                        {
                            bandera = 5;
                        }
                    }
                    //COSTO
                    if (bandera == 5)
                    {
                        if (string.IsNullOrEmpty(textBox5.Text))
                        {
                            MessageBox.Show("No se ha ingresado el costo", "Error!", MessageBoxButtons.OK);
                        }
                        else
                        {
                            double numAux = 0;

                            //if (textBox5.Text.All(char.IsDigit) == false)
                            if (double.TryParse(textBox5.Text, out numAux) == false)
                            {
                                MessageBox.Show("El costo solo debe contener numeros", "Error!", MessageBoxButtons.OK);
                            }
                            else
                            {
                                bandera = 6;
                            }
                        }
                    }
                    //PRECIO UNITARIO
                    if (bandera == 6)
                    {
                        if (string.IsNullOrEmpty(textBox6.Text))
                        {
                            MessageBox.Show("No se ha ingresado el precio unitario", "Error!", MessageBoxButtons.OK);
                        }
                        else
                        {
                            double numAux = 0;

                            //if (textBox5.Text.All(char.IsDigit) == false)
                            if (double.TryParse(textBox6.Text, out numAux) == false)
                            {
                                MessageBox.Show("El precio unitario solo debe contener numeros", "Error!", MessageBoxButtons.OK);
                            }
                            else
                            {
                                bandera = 7;
                            }
                        }
                    }
                    //FECHA DE ALTA
                    if (bandera == 7)
                    {
                        if (dateTimePicker1.Value >= DateTime.Now)
                        {
                            MessageBox.Show("La fecha de alta solo puede ser menor o igual a la fecha actual", "Error!", MessageBoxButtons.OK);
                        }
                        else
                        {
                            bandera = 8;
                        }
                    }
                    //EXISTENCIA
                    if (bandera == 8)
                    {
                        if (string.IsNullOrEmpty(textBox8.Text))
                        {
                            MessageBox.Show("No se ingresado la existencia", "Error!", MessageBoxButtons.OK);
                        }
                        else
                        {
                            if (Int32.TryParse(textBox8.Text, out int aux) == false)
                            {
                                MessageBox.Show("La existencia solo debe contener numeros", "Error!", MessageBoxButtons.OK);
                            }
                            else
                            {
                                bandera = 9;
                            }
                        }
                    }
                    //PUNTO DE REORDEN
                    if (bandera == 9)
                    {
                        if (string.IsNullOrEmpty(textBox7.Text))
                        {
                            MessageBox.Show("No se ingresado el punto de reorden", "Error!", MessageBoxButtons.OK);
                        }
                        else
                        {
                            if (Int32.TryParse(textBox7.Text, out int aux) == false)
                            {
                                MessageBox.Show("El punto de reorden solo debe contener numeros", "Error!", MessageBoxButtons.OK);
                            }
                            else
                            {
                                bandera = 10;
                            }
                        }
                    }
                    //UNIDADES VENDIDAS
                    if (bandera == 10)
                    {
                        if (string.IsNullOrEmpty(textBox8.Text))
                        {
                            MessageBox.Show("No se ha ingresado las unidades vendidas", "Error!", MessageBoxButtons.OK);
                        }
                        else
                        {
                            if (Int32.TryParse(textBox8.Text, out int aux) == false)
                            {
                                MessageBox.Show("Unidades vendidas solo debe contener numeros", "Error!", MessageBoxButtons.OK);
                            }
                            else
                            {
                                bandera = 11;
                            }
                        }
                    }
                    //MERMA
                    if (bandera == 11)
                    {
                        if (string.IsNullOrEmpty(textBox11.Text))
                        {
                            MessageBox.Show("No se ha ingresado la merma", "Error!", MessageBoxButtons.OK);
                        }
                        else
                        {
                            if (Int32.TryParse(textBox11.Text, out int aux) == false)
                            {
                                MessageBox.Show("La merma solo debe contener numeros", "Error!", MessageBoxButtons.OK);
                            }
                            else
                            {
                                bandera = 12;
                            }
                        }
                    }
                    //EDITAR
                    if (bandera == 12)
                    {
                        pro.Nombre = textBox9.Text;
                        pro.Descripcion = textBox3.Text;
                        foreach (var b in InicioSesion.ListaDepartamentos)
                        {
                            if (comboBox1.Text == b.NombreDepartamento)
                            {
                                pro.ClaveDepartamento = b.ClaveDepartamento;
                            }
                        }
                        pro.UnidadMedida = textBox4.Text;
                        pro.Costo = Convert.ToDouble(textBox5.Text);
                        pro.PrecioUnitario = Convert.ToDouble(textBox6.Text);
                        pro.FechaAlta = dateTimePicker1.Value.Date;
                        pro.Existencia = Convert.ToInt32(textBox8.Text);
                        pro.PuntoReorden = Convert.ToInt32(textBox7.Text);
                        pro.UnidadesVendidas = Convert.ToInt32(textBox10.Text);
                        pro.Merma = Convert.ToInt32(textBox11.Text);

                        SqlCommand c = new SqlCommand("ActualizarProducto", InicioSesion.conexion.Conectarbd);
                        c.CommandType = CommandType.StoredProcedure;
                        c.Parameters.AddWithValue("@CodigoProducto", pro.CodigoProducto);
                        c.Parameters.AddWithValue("@Nombre", pro.Nombre);
                        c.Parameters.AddWithValue("@Descripcion", pro.Descripcion);
                        c.Parameters.AddWithValue("@UnidadMedida", pro.UnidadMedida);
                        c.Parameters.AddWithValue("@Costo", pro.Costo);
                        c.Parameters.AddWithValue("@PrecioUnitario", pro.PrecioUnitario);
                        c.Parameters.AddWithValue("@FechaAlta", pro.FechaAlta.Date);
                        c.Parameters.AddWithValue("@Existencia", pro.Existencia);
                        c.Parameters.AddWithValue("@PuntoReorden", pro.PuntoReorden);
                        c.Parameters.AddWithValue("@UnidadesVendidas", pro.UnidadesVendidas);
                        c.Parameters.AddWithValue("@Merma", pro.Merma);
                        c.Parameters.AddWithValue("@ClaveDepartamento", pro.ClaveDepartamento);
                        c.ExecuteNonQuery();

                        SqlCommand a = new SqlCommand("BuscarProducto", InicioSesion.conexion.Conectarbd);
                        a.CommandType = CommandType.StoredProcedure;
                        a.Parameters.AddWithValue("@Condicion", "");

                        MessageBox.Show("Se ha actualizado el producto", "Hecho!", MessageBoxButtons.OK);

                        SqlDataAdapter sd = new SqlDataAdapter(a);
                        DataTable tabla = new DataTable();
                        sd.Fill(tabla);
                        foreach (DataRow row in tabla.Rows)
                        {
                            foreach (var b in InicioSesion.ListaDepartamentos)
                            {
                                if (row.Field<string>("Departamento") == b.ClaveDepartamento)
                                {
                                    row.SetField(11, b.NombreDepartamento);
                                }
                            }
                        }
                        dataGridView1.DataSource = tabla;

                        SqlCommand com = new SqlCommand("PRODUCTO_CAJERO_HISTORIAL", InicioSesion.conexion.Conectarbd);
                        com.CommandType = CommandType.StoredProcedure;
                        com.Parameters.AddWithValue("@CodigoProducto", pro.CodigoProducto);
                        com.Parameters.AddWithValue("@ClaveUsuario", InicioSesion.EmpleadoSistema.ClaveUsuario);
                        com.ExecuteNonQuery();
                    }

                    verificador = true;
                    break;
                }
            }
            if (verificador == false)
            {
                MessageBox.Show("No se ha escogido ningun producto para editar", "Error!", MessageBoxButtons.OK);
            }
        }
        //ELIMINAR PRODUCTO
        private void button1_Click(object sender, EventArgs e)
        {
            if (n != -1)
            {
                bool v = false;
                foreach (var a in InicioSesion.ListaProductos)
                {
                    if (dataGridView1.Rows[n].Cells[0].Value.ToString() == a.CodigoProducto.ToString())
                    {
                        SqlCommand com = new SqlCommand("PRODUCTO_CAJERO_HISTORIAL", InicioSesion.conexion.Conectarbd);
                        com.CommandType = CommandType.StoredProcedure;
                        com.Parameters.AddWithValue("@CodigoProducto", a.CodigoProducto);
                        com.Parameters.AddWithValue("@ClaveUsuario", InicioSesion.EmpleadoSistema.ClaveUsuario);
                        com.ExecuteNonQuery();

                        SqlCommand c = new SqlCommand("EliminarProducto", InicioSesion.conexion.Conectarbd);
                        c.CommandType = CommandType.StoredProcedure;
                        c.Parameters.AddWithValue("@CodigoProducto", a.CodigoProducto);
                        c.ExecuteNonQuery();

                        InicioSesion.ListaProductos.Remove(a);

                        MessageBox.Show("Se ha eliminado el producto", "Hecho!", MessageBoxButtons.OK);

                        v = true;
                        break;
                    }
                }
                if (v == true)
                {
                    SqlCommand a = new SqlCommand("BuscarProducto", InicioSesion.conexion.Conectarbd);
                    a.CommandType = CommandType.StoredProcedure;
                    a.Parameters.AddWithValue("@Condicion", "");
                    SqlDataAdapter sd = new SqlDataAdapter(a);
                    DataTable tabla = new DataTable();
                    sd.Fill(tabla);
                    foreach (DataRow row in tabla.Rows)
                    {
                        foreach (var b in InicioSesion.ListaDepartamentos)
                        {
                            if (row.Field<string>("Departamento") == b.ClaveDepartamento)
                            {
                                row.SetField(11, b.NombreDepartamento);
                            }
                        }
                    }
                    dataGridView1.DataSource = tabla;


                }
                else
                {
                    MessageBox.Show("No se encontro el producto", "Error!", MessageBoxButtons.OK);
                }
            }
            else
            {
                MessageBox.Show("No se ha seleccionado ninguna fila", "Error!", MessageBoxButtons.OK);
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            n = e.RowIndex;

            if (n > -1)
            {
                foreach (var a in InicioSesion.ListaProductos)
                {
                    if (dataGridView1.Rows[n].Cells[0].Value.ToString() == a.CodigoProducto.ToString())
                    {
                        textBox2.Text = a.CodigoProducto.ToString();
                        textBox9.Text = a.Nombre.ToString();
                        textBox3.Text = a.Descripcion.ToString();
                        foreach (var b in InicioSesion.ListaDepartamentos)
                        {
                            if (a.ClaveDepartamento == b.ClaveDepartamento)
                            {
                                comboBox1.Text = b.NombreDepartamento.ToString();
                            }
                        }
                        textBox4.Text = a.UnidadMedida.ToString();
                        textBox5.Text = a.Costo.ToString();
                        textBox6.Text = a.PrecioUnitario.ToString();
                        dateTimePicker1.Text = a.FechaAlta.ToString();
                        textBox8.Text = a.Existencia.ToString();
                        textBox7.Text = a.PuntoReorden.ToString();
                        textBox10.Text = a.UnidadesVendidas.ToString();
                        textBox11.Text = a.Merma.ToString();
                        break;
                    }
                }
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
            foreach (DataRow row in tabla.Rows)
            {
                foreach (var b in InicioSesion.ListaDepartamentos)
                {
                    if (row.Field<string>("Departamento") == b.ClaveDepartamento)
                    {
                        row.SetField(11, b.NombreDepartamento);
                    }
                }
            }
            dataGridView1.DataSource = tabla;
        }
    }
}
