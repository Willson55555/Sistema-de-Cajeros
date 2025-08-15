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
using System.Text.RegularExpressions;
using System.Globalization;

namespace Sistema_de_Cajeros
{
    public partial class Cajeros : Form
    {
        public int n { get; set; }

        public Cajeros()
        {
            InitializeComponent();
        }

        private void Cajeros_Load(object sender, EventArgs e)
        {
            SqlCommand c = new SqlCommand("exec ConsultarCajero", InicioSesion.conexion.Conectarbd);
            SqlDataAdapter sd = new SqlDataAdapter(c);
            DataTable tabla = new DataTable();
            sd.Fill(tabla);
            dataGridView1.DataSource = tabla;
        }

        //AGREGAR CAJERO
        private void button1_Click(object sender, EventArgs e)
        {
            int bandera = 0;
            //CLAVE USUARIO
            if (string.IsNullOrEmpty(textBox2.Text))
            {
                MessageBox.Show("No se ha ingresado la clave de empleado", "Error!", MessageBoxButtons.OK);
            }
            else {
                bool v = false;
                
                foreach (var a in InicioSesion.ListaCajeros)
                {
                    if (a.ClaveUsuario == textBox2.Text)
                    {
                        v = true;
                        break;
                    }
                }
                if (v == true)
                {
                    MessageBox.Show("Esta clave de usuario ya existe", "Error!", MessageBoxButtons.OK);
                }
                else
                {
                    bandera = 1;
                }
            }
            //CONTRASEÑA
            if (bandera == 1)
            {
                if (string.IsNullOrEmpty(textBox3.Text))
                {
                    MessageBox.Show("No se ha ingresado la contraseña", "Error!", MessageBoxButtons.OK);
                }
                else
                {
                    bandera = 2;
                }
            }
            //NOMBRE COMPLETO
            if (bandera == 2)
            {
                if (string.IsNullOrEmpty(textBox4.Text))
                {
                    MessageBox.Show("El nombre no ha sido ingresado", "Error!", MessageBoxButtons.OK);
                }
                else
                {
                    bool v = false;
                    for (int i = 0; i < textBox4.Text.Length; i++)
                    {
                        if (((textBox4.Text[i] >= 65 && textBox4.Text[i] <= 90) || (textBox4.Text[i] >= 97 && textBox4.Text[i] <= 122) || textBox4.Text[i] == 32 || textBox4.Text[i] == 'ñ') == false)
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
                        bandera = 3;
                    }
                }
            }
            //CURP
            if (bandera == 3)
            {
                if (string.IsNullOrEmpty(textBox5.Text))
                {
                    MessageBox.Show("El CURP no ha sido ingresado", "Error en el CURP", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    bool v = false;
                    foreach (var a in InicioSesion.ListaCajeros)
                    {
                        if (a.CURP == textBox5.Text)
                        {
                            v = true;
                            break;
                        }
                    }
                    if (v == true)
                    {
                        MessageBox.Show("Este CURP ya se ha usado", "Error!", MessageBoxButtons.OK);
                    }
                    else
                    {
                        if (textBox5.Text.Length == 18 && textBox5.Text.All(char.IsLetterOrDigit))
                        {
                            bandera = 4;
                        }
                        else
                        {
                            MessageBox.Show("El CURP solo puede tener un largo de 18 caracteres alfanumericos\nlargo: " + textBox5.Text.Length, "Error!", MessageBoxButtons.OK);
                        }
                    }
                }
            }
            //FECHA DE INGRESO
            if (bandera == 4)
            {
                if (dateTimePicker1.Value >= DateTime.Now)
                {
                    MessageBox.Show("La fecha de nacimiento solo puede ser menor o igual a la fecha actual", "Error!", MessageBoxButtons.OK);
                }
                else
                {
                    bandera = 5;
                }
            }
            //NUMERO DE NOMINA
            if (bandera == 5)
            {
                if (string.IsNullOrEmpty(textBox7.Text))
                {
                    MessageBox.Show("No se ha ingresado el numero de cuenta", "Error!", MessageBoxButtons.OK);
                }
                else
                {
                    bool v = false;

                    foreach (var a in InicioSesion.ListaCajeros)
                    {
                        if (a.NumeroNomina == textBox7.Text)
                        {
                            v = true;
                            break;
                        }
                    }
                    if (v == true)
                    {
                        MessageBox.Show("Este numero de nomina ya se ha usado", "Error!", MessageBoxButtons.OK);
                    }
                    else
                    {
                        long numAux = 0;
                        //if (Int64.TryParse(textBox7.Text, out numAux) == false)
                        if(textBox7.Text.All(char.IsDigit) == false)
                        {
                            MessageBox.Show("El numero de cuenta solo debe contener numeros", "Error!", MessageBoxButtons.OK);
                        }
                        else
                        {
                            bandera = 6;
                        }
                    }
                }
            }
            //FECHA DE INGRESO
            if (bandera == 6)
            {
                if (dateTimePicker2.Value > DateTime.Now)
                {
                    MessageBox.Show("La fecha de ingreso solo puede ser menor o igual a la fecha actual", "Error!", MessageBoxButtons.OK);
                }
                else
                {
                    bandera = 7;
                }
            }
            //CORREO ELECTRONICO
            if (bandera == 7)
            {
                if (string.IsNullOrEmpty(textBox9.Text))
                {
                    MessageBox.Show("No se ha ingresado un correo electronico", "Error!", MessageBoxButtons.OK);
                }
                else
                {
                    if (IsValidEmail(textBox9.Text))
                    {
                        bandera = 8;
                    }
                    else
                    {
                        MessageBox.Show("El formato del email es incorrecto\nEjemplos:\nFran123@gmail.com\nhola@xyz.com", "Error!", MessageBoxButtons.OK);
                    }
                }
            }
            //ROL
            if (bandera == 8)
            {
                if (comboBox1.Text[0] == '0' || comboBox1.Text[0] == '1')
                {
                    bandera = 9;
                }
                else
                {
                    MessageBox.Show("No se ha escogido un rol:\n Escoja '1' para Administrador\no '0' para usuario", "Error!",MessageBoxButtons.OK);
                }
            }
            //INSERTAR
            if (bandera == 9)
            {
                Cajero CajeroInsertar = new Cajero();
                CajeroInsertar.ClaveUsuario = textBox2.Text;
                CajeroInsertar.Contraseña = textBox3.Text;
                CajeroInsertar.Nombrecompleto = textBox4.Text;
                CajeroInsertar.CURP = textBox5.Text;
                CajeroInsertar.FechaNacimiento = dateTimePicker1.Value.Date;
                CajeroInsertar.NumeroNomina = textBox7.Text;
                CajeroInsertar.FechaIngreso = dateTimePicker2.Value.Date;
                CajeroInsertar.CorreoElectronico = textBox9.Text;
                CajeroInsertar.Rol = (int)char.GetNumericValue(comboBox1.Text, 0);
                InicioSesion.ListaCajeros.Add(CajeroInsertar);

                SqlCommand c = new SqlCommand("InsertarCajero", InicioSesion.conexion.Conectarbd);
                c.CommandType = CommandType.StoredProcedure;
                c.Parameters.AddWithValue("@ClaveUsuario", CajeroInsertar.ClaveUsuario);
                c.Parameters.AddWithValue("@Contraseña", CajeroInsertar.Contraseña);
                c.Parameters.AddWithValue("@Nombrecompleto", CajeroInsertar.Nombrecompleto);
                c.Parameters.AddWithValue("@CURP", CajeroInsertar.CURP);
                c.Parameters.AddWithValue("@FechaNacimiento", CajeroInsertar.FechaNacimiento.Date);
                c.Parameters.AddWithValue("@NumeroNomina", CajeroInsertar.NumeroNomina);
                c.Parameters.AddWithValue("@CorreoElectronico", CajeroInsertar.CorreoElectronico);
                c.Parameters.AddWithValue("@FechaIngreso", CajeroInsertar.FechaIngreso.Date);
                c.Parameters.AddWithValue("@Rol", CajeroInsertar.Rol);
                c.ExecuteNonQuery();

                SqlCommand a = new SqlCommand("BuscarCajero", InicioSesion.conexion.Conectarbd);
                a.CommandType = CommandType.StoredProcedure;
                a.Parameters.AddWithValue("@Condicion", "");

                MessageBox.Show("Se ha ingresaod el departamento", "Hecho!", MessageBoxButtons.OK);

                SqlDataAdapter sd = new SqlDataAdapter(a);
                DataTable tabla = new DataTable();
                sd.Fill(tabla);
                dataGridView1.DataSource = tabla;
            }
        }
        //EDITAR CAJERO
        private void button2_Click(object sender, EventArgs e)
        {
            int bandera = 1;
            bool v = false;

            foreach (var b in InicioSesion.ListaCajeros)
            {
                if (dataGridView1.Rows[n].Cells[0].Value.ToString() == b.ClaveUsuario.ToString())
                {
                    //CONTRASEÑA
                    if (bandera == 1)
                    {
                        if (string.IsNullOrEmpty(textBox3.Text))
                        {
                            MessageBox.Show("No se ha ingresado la contraseña", "Error!", MessageBoxButtons.OK);
                        }
                        else
                        {
                            bandera = 2;
                        }
                    }
                    //NOMBRE COMPLETO
                    if (bandera == 2)
                    {

                        if (string.IsNullOrEmpty(textBox4.Text))
                        {
                            MessageBox.Show("El nombre no ha sido ingresado", "Error!", MessageBoxButtons.OK);
                        }
                        else
                        {
                            bool d = false;
                            for (int i = 0; i < textBox4.Text.Length; i++)
                            {
                                if (((textBox4.Text[i] >= 65 && textBox4.Text[i] <= 90) || (textBox4.Text[i] >= 97 && textBox4.Text[i] <= 122) || textBox4.Text[i] == 32 || textBox4.Text[i] == 'ñ') == false)
                                {
                                    d = true;
                                    break;
                                }
                            }
                            if (d == true)
                            {
                                MessageBox.Show("El nombre solo acepta letras", "Error!", MessageBoxButtons.OK);
                            }
                            else
                            {
                                bandera = 3;
                            }
                        }
                    }
                    //CURP
                    if (bandera == 3)
                    {
                        if (string.IsNullOrEmpty(textBox5.Text))
                        {
                            MessageBox.Show("El CURP no ha sido ingresado", "Error en el CURP", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                        else
                        {

                                if (textBox5.Text.Length == 18 && textBox5.Text.All(char.IsLetterOrDigit))
                                {
                                    bandera = 4;
                                }
                                else
                                {
                                    MessageBox.Show("El CURP solo puede tener un largo de 18 caracteres alfanumericos\nlargo: " + textBox5.Text.Length, "Error!", MessageBoxButtons.OK);
                                }
                            
                        }
                    }
                    //FECHA DE INGRESO
                    if (bandera == 4)
                    {
                        if (dateTimePicker1.Value >= DateTime.Now)
                        {
                            MessageBox.Show("La fecha de nacimiento solo puede ser menor o igual a la fecha actual", "Error!", MessageBoxButtons.OK);
                        }
                        else
                        {
                            bandera = 5;
                        }
                    }
                    //NUMERO DE NOMINA
                    if (bandera == 5)
                    {
                        if (string.IsNullOrEmpty(textBox7.Text))
                        {
                            MessageBox.Show("No se ha ingresado el numero de cuenta", "Error!", MessageBoxButtons.OK);
                        }
                        else
                        {

                                long numAux = 0;
                                //if (Int64.TryParse(textBox7.Text, out numAux) == false)
                                if (textBox7.Text.All(char.IsDigit) == false)
                                {
                                    MessageBox.Show("El numero de cuenta solo debe contener numeros", "Error!", MessageBoxButtons.OK);
                                }
                                else
                                {
                                    bandera = 6;
                                }
                            
                        }
                    }
                    //FECHA DE INGRESO
                    if (bandera == 6)
                    {
                        if (dateTimePicker2.Value > DateTime.Now)
                        {
                            MessageBox.Show("La fecha de ingreso solo puede ser menor o igual a la fecha actual", "Error!", MessageBoxButtons.OK);
                        }
                        else
                        {
                            bandera = 7;
                        }
                    }
                    //CORREO ELECTRONICO
                    if (bandera == 7)
                    {
                        if (string.IsNullOrEmpty(textBox9.Text))
                        {
                            MessageBox.Show("No se ha ingresado un correo electronico", "Error!", MessageBoxButtons.OK);
                        }
                        else
                        {
                            if (IsValidEmail(textBox9.Text))
                            {
                                bandera = 8;
                            }
                            else
                            {
                                MessageBox.Show("El formato del email es incorrecto\nEjemplos:\nFran123@gmail.com\nhola@xyz.com", "Error!", MessageBoxButtons.OK);
                            }
                        }
                    }
                    //ROL
                    if (bandera == 8)
                    {
                        if (comboBox1.Text[0] == '0' || comboBox1.Text[0] == '1')
                        {
                            bandera = 9;
                        }
                        else
                        {
                            MessageBox.Show("No se ha introducido un rol adecuado:\n Escoja '1' para Administrador\no '0' para usuario", "Error!", MessageBoxButtons.OK);
                        }
                    }
                    //INSERTAR Y ACTUALIZAR DATOS
                    if (bandera == 9)
                    {
                        b.Contraseña = textBox3.Text;
                        b.Nombrecompleto = textBox4.Text;
                        b.CURP = textBox5.Text;
                        b.FechaNacimiento = dateTimePicker1.Value.Date;
                        b.NumeroNomina = textBox7.Text;
                        b.FechaIngreso = dateTimePicker2.Value.Date; ;
                        b.CorreoElectronico = textBox9.Text;
                        b.Rol = (int)char.GetNumericValue(comboBox1.Text, 0);

                        SqlCommand c = new SqlCommand("ActualizarCajero", InicioSesion.conexion.Conectarbd);
                        c.CommandType = CommandType.StoredProcedure;
                        c.Parameters.AddWithValue("@ClaveUsuario", b.ClaveUsuario);
                        c.Parameters.AddWithValue("@Contraseña", b.Contraseña);
                        c.Parameters.AddWithValue("@Nombrecompleto", b.Nombrecompleto);
                        c.Parameters.AddWithValue("@CURP", b.CURP);
                        c.Parameters.AddWithValue("@FechaNacimiento", b.FechaNacimiento.Date);
                        c.Parameters.AddWithValue("@NumeroNomina", b.NumeroNomina);
                        c.Parameters.AddWithValue("@CorreoElectronico", b.CorreoElectronico);
                        c.Parameters.AddWithValue("@FechaIngreso", b.FechaIngreso.Date);
                        c.Parameters.AddWithValue("@Rol", b.Rol);
                        c.ExecuteNonQuery();

                        SqlCommand a = new SqlCommand("ConsultarCajero", InicioSesion.conexion.Conectarbd);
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
        //ELIMINAR CAJERO
        private void button3_Click(object sender, EventArgs e)
        {
            if (n != -1)
            {
                bool v = false;
                foreach (var a in InicioSesion.ListaCajeros)
                {
                    if (dataGridView1.Rows[n].Cells[0].Value.ToString() == a.ClaveUsuario.ToString())
                    {
                        v = true;
                        if (a.ClaveUsuario != InicioSesion.EmpleadoSistema.ClaveUsuario)
                        {
                            SqlCommand c = new SqlCommand("EliminarCajero", InicioSesion.conexion.Conectarbd);
                            c.CommandType = CommandType.StoredProcedure;
                            c.Parameters.AddWithValue("@ClaveUsuario", a.ClaveUsuario);
                            c.ExecuteNonQuery();

                            InicioSesion.ListaCajeros.Remove(a);

                            MessageBox.Show("Se ha eliminado el empleado", "Hecho!",MessageBoxButtons.OK);

                        }
                        else
                        {
                            MessageBox.Show("No se puede eliminar el empleado que se encuentra usando el sistema", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                        break;
                    }
                }
                if (v == true)
                {
                    SqlCommand a = new SqlCommand("ConsultarCajero", InicioSesion.conexion.Conectarbd);
                    a.CommandType = CommandType.StoredProcedure;
                    SqlDataAdapter sd = new SqlDataAdapter(a);
                    DataTable tabla = new DataTable();
                    sd.Fill(tabla);
                    dataGridView1.DataSource = tabla;
                }
                else
                {
                    MessageBox.Show("No se encontro el empleado", "Error!", MessageBoxButtons.OK);
                }
            }
            else
            {
                MessageBox.Show("No se ha seleccionado ninguna fila", "Error!", MessageBoxButtons.OK);
            }
        }
        //BUSCAR CAJERO
        private void button4_Click(object sender, EventArgs e)
        {
            SqlCommand c = new SqlCommand("BuscarCajero", InicioSesion.conexion.Conectarbd);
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
                foreach (var a in InicioSesion.ListaCajeros)
                {
                    if (dataGridView1.Rows[n].Cells[0].Value.ToString() == a.ClaveUsuario.ToString())
                    {
                        textBox2.Text = a.ClaveUsuario.ToString();
                        textBox3.Text = a.Contraseña.ToString();
                        textBox4.Text = a.Nombrecompleto.ToString();
                        textBox5.Text = a.CURP.ToString();
                        dateTimePicker1.Text = a.FechaNacimiento.ToString();
                        textBox7.Text = a.NumeroNomina.ToString();
                        dateTimePicker2.Text = a.FechaIngreso.ToString();
                        textBox9.Text = a.CorreoElectronico.ToString();
                        comboBox1.Text = a.Rol.ToString();
                        break;
                    }
                }
            }
        }

        public static bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;

            try
            {
                // Normalize the domain
                email = Regex.Replace(email, @"(@)(.+)$", DomainMapper,
                                      RegexOptions.None, TimeSpan.FromMilliseconds(200));

                // Examines the domain part of the email and normalizes it.
                string DomainMapper(Match match)
                {
                    // Use IdnMapping class to convert Unicode domain names.
                    var idn = new IdnMapping();

                    // Pull out and process domain name (throws ArgumentException on invalid)
                    string domainName = idn.GetAscii(match.Groups[2].Value);

                    return match.Groups[1].Value + domainName;
                }
            }
            catch (RegexMatchTimeoutException e)
            {
                return false;
            }
            catch (ArgumentException e)
            {
                return false;
            }

            try
            {
                return Regex.IsMatch(email,
                    @"^[^@\s]+@[^@\s]+\.[^@\s]+$",
                    RegexOptions.IgnoreCase, TimeSpan.FromMilliseconds(250));
            }
            catch (RegexMatchTimeoutException)
            {
                return false;
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            SqlCommand c = new SqlCommand("BuscarCajero", InicioSesion.conexion.Conectarbd);
            c.CommandType = CommandType.StoredProcedure;
            c.Parameters.AddWithValue("@Condicion", textBox1.Text);

            SqlDataAdapter sd = new SqlDataAdapter(c);
            DataTable tabla = new DataTable();
            sd.Fill(tabla);
            dataGridView1.DataSource = tabla;
        }
    }
}
