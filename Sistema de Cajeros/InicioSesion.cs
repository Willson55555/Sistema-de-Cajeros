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
    public partial class InicioSesion : Form
    {
        public static List<Cajero> ListaCajeros { get; set; }
        public static List<Departamento> ListaDepartamentos { get; set; }
        public static List<MetodPago> ListaMetodosPago { get; set; }
        public static List<Producto> ListaProductos { get; set; }
        public static List<Descuento> ListaDescuentos { get; set; }
        public static List<Venta_> ListaVentas { get; set; }
        public static List<NotaDeCredito> ListaNotas { get; set; }
        public static List<Caja> ListaCajas { get; set; }
        public static Cajero EmpleadoSistema { get; set; }
        public static int Caja { get; set; }
        public static ConexionBD conexion;
        public InicioSesion()
        {
            InitializeComponent();
        }

        private void InicioSesion_Load(object sender, EventArgs e)
        {
            conexion = new ConexionBD();
            conexion.conexionbd();
            conexion.abrir();

            SqlDataReader lector;
            SqlCommand c = new SqlCommand();
            c.Connection = conexion.Conectarbd;
            c.CommandType = CommandType.StoredProcedure;

            c.CommandText = "ConsultarCajero";
            lector = c.ExecuteReader();
            ListaCajeros = new List<Cajero>();
            while (lector.Read())
            {
                ListaCajeros.Add(new Cajero { 
                    ClaveUsuario=lector.GetString(0),
                    Contraseña = lector.GetString(1),
                    Nombrecompleto=lector.GetString(2),
                    CURP = lector.GetString(3),
                    FechaNacimiento = lector.GetDateTime(4),
                    NumeroNomina = lector.GetString(5),
                    CorreoElectronico = lector.GetString(6),
                    FechaIngreso = lector.GetDateTime(7),
                    Rol = lector.GetInt32(8)
                });
            }
            lector.Close();

            c.CommandText = "BuscarDepartamento";
            c.Parameters.AddWithValue("@Condicion","");
            lector = c.ExecuteReader();
            ListaDepartamentos = new List<Departamento>();
            while (lector.Read())
            {
                ListaDepartamentos.Add(new Departamento
                {
                    ClaveDepartamento = lector.GetString(0),
                    NombreDepartamento = lector.GetString(1)
                });
            }
            c.Parameters.RemoveAt(0);
            lector.Close();

            c.CommandText = "BuscarMetodoPago";
            c.Parameters.AddWithValue("@Condicion", "");
            lector = c.ExecuteReader();
            ListaMetodosPago = new List<MetodPago>();
            while (lector.Read())
            {
                ListaMetodosPago.Add(new MetodPago
                {
                    Pago_ID = lector.GetInt32(0),
                    NombreMetodo = lector.GetString(1)
                });
            }
            c.Parameters.RemoveAt(0);
            lector.Close();

            c.CommandText = "BuscarProducto";
            c.Parameters.AddWithValue("@Condicion", "");
            lector = c.ExecuteReader();
            ListaProductos = new List<Producto>();
            while (lector.Read())
            {
                ListaProductos.Add(new Producto
                {
                    CodigoProducto = lector.GetString(0),
                    Nombre = lector.GetString(1),
                    Descripcion = lector.GetString(2),
                    UnidadMedida = lector.GetString(3),
                    Costo = lector.GetDouble(4),
                    PrecioUnitario = lector.GetDouble(5),
                    FechaAlta = lector.GetDateTime(6),
                    Existencia = lector.GetInt32(7),
                    PuntoReorden = lector.GetInt32(8),
                    UnidadesVendidas = lector.GetInt32(9),
                    Merma = lector.GetInt32(10),
                    ClaveDepartamento = lector.GetString(11)
                });
            }
            c.Parameters.RemoveAt(0);
            lector.Close();

            c.CommandText = "ConsultarDescuentos";
            lector = c.ExecuteReader();
            ListaDescuentos = new List<Descuento>();
            while (lector.Read())
            {
                ListaDescuentos.Add(new Descuento
                {
                    Descuento_ID = lector.GetInt32(0),
                    FechaInicio = lector.GetDateTime(1),
                    FechaFin = lector.GetDateTime(2),
                    Valor = lector.GetDouble(3),
                    CodigoProducto = lector.GetString(4)
                });
            }
            lector.Close();

            c.CommandText = "BuscarVenta";
            c.Parameters.AddWithValue("@Condicion", "");
            lector = c.ExecuteReader();
            ListaVentas = new List<Venta_>();
            while (lector.Read())
            {
                ListaVentas.Add(new Venta_
                {
                    NumeroRecibo = lector.GetString(0),
                    Subtotal = lector.GetDouble(1),
                    Total = lector.GetDouble(2),
                    FechaVenta = lector.GetDateTime(3),
                    NumeroCaja = lector.GetInt32(4),
                    Cambio = lector.GetDouble(5),
                    NotaCredito_ID = lector.GetString(6)
                    
                });
            }
            c.Parameters.RemoveAt(0);
            lector.Close();

            c.CommandText = "ConsultarNotas";
            lector = c.ExecuteReader();
            ListaNotas = new List<NotaDeCredito>();
            while (lector.Read())
            {
                ListaNotas.Add(new NotaDeCredito
                {
                    NotaCredito_ID = lector.GetString(0),
                    Subtotal = lector.GetDouble(1),
                    Total = lector.GetDouble(2),
                    FechaCreacion=lector.GetDateTime(3),
                    NumeroCaja=lector.GetInt32(4)
                });
            }
            lector.Close();

            c.CommandText = "ConsultarCaja";
            lector = c.ExecuteReader();
            ListaCajas = new List<Caja>();
            while (lector.Read())
            {
                ListaCajas.Add(new Caja
                {
                    NumeroCaja = lector.GetInt32(0),
                    Abierta = lector.GetInt32(1)
                });
            }
            lector.Close();

            foreach (Caja box in ListaCajas) {
                if (box.Abierta == 1) {
                    comboBox1.Items.Add(box.NumeroCaja);
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string ClaveAux = "", ContraseñaAux = "";
            int RolAux = 0;

            if (!String.IsNullOrEmpty(textBox1.Text) && !String.IsNullOrEmpty(textBox2.Text) && !String.IsNullOrEmpty(comboBox1.Text))
            {
                SqlCommand c = new SqlCommand("IniciarSesion", conexion.Conectarbd);
                c.CommandType = CommandType.StoredProcedure;
                c.Parameters.AddWithValue("@ClaveUsuario", textBox1.Text);
                c.Parameters.AddWithValue("@Contraseña", textBox2.Text);

                SqlDataReader lector = c.ExecuteReader();
                while (lector.Read())
                {
                    ClaveAux = lector.GetString(0);
                    ContraseñaAux = lector.GetString(1);
                    RolAux = lector.GetInt32(2);
                }
                lector.Close();

                if (string.IsNullOrEmpty(ClaveAux))
                {
                    MessageBox.Show("El usuario no se encuentra en el sistema");
                }
                else
                {
                    if (Int32.TryParse(comboBox1.Text, out int caja_) == true && caja_>0 && caja_<11)
                    {
                        Caja = caja_;
                        foreach (var a in ListaCajeros)
                        {
                            string ClaveU = a.ClaveUsuario.ToString();
                            if (textBox1.Text == ClaveU && textBox2.Text == a.Contraseña)
                            {
                                EmpleadoSistema = new Cajero();
                                EmpleadoSistema = a;
                                break;
                            }
                        }
                        if (RolAux == 1)
                        {
                            this.Hide();
                            Menu NuevaVentana = new Menu();
                            NuevaVentana.Show();
                        }
                        else
                        {
                            this.Hide();
                            Menu2 NuevaVentana = new Menu2();
                            NuevaVentana.Show();
                        }
                    }
                    else
                    {
                        MessageBox.Show("No se ha seleccionado una caja");
                    }
                }
            }
            else
            {
                MessageBox.Show("No se han insertado todos los datos");
            }
        }

        private void InicioSesion_FormClosing(object sender, FormClosingEventArgs e)
        {
            conexion.cerrar();
            Application.Exit();
        }


    }
}
