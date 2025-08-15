using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sistema_de_Cajeros
{
    public class Cajero
    {
        public string ClaveUsuario { get; set; }
        public string Contraseña { get; set; }
        public string Nombrecompleto { get; set; }
        public string CURP { get; set; }
        public DateTime FechaNacimiento { get; set; }
        public string NumeroNomina { get; set; }
        public string CorreoElectronico { get; set; }
        public DateTime FechaIngreso { get; set; }
        public int Rol { get; set; }
    }

    public class Departamento
    {
        public string ClaveDepartamento { get; set; }
        public string NombreDepartamento { get; set; }
    }

    public class MetodPago
    {
        public int Pago_ID { get; set; }
        public string NombreMetodo { get; set; }
    }

    public class Producto{
    public string CodigoProducto { get; set; }
    public string Nombre  { get; set; }
    public string Descripcion { get; set; }
    public string UnidadMedida { get; set; }
    public double Costo { get; set; }
    public double PrecioUnitario { get; set; }
    public DateTime FechaAlta { get; set; }
    public int Existencia { get; set; }
    public int PuntoReorden { get; set; }
    public int UnidadesVendidas { get; set; }
    public int Merma { get; set; }
    public string ClaveDepartamento { get; set; }
}

    public class Descuento
    {
        public int Descuento_ID { get; set; }
        public DateTime FechaInicio { get; set; }
        public DateTime FechaFin { get; set; }
        public double Valor { get; set; }
        public string CodigoProducto { get; set; }
    }

    public class Venta_
    {
        public string NumeroRecibo { get; set; }
        public double Subtotal { get; set; }
        public double Total { get; set; }
        public double Cambio { get; set; }
        public DateTime FechaVenta { get; set; }
        public int NumeroCaja { get; set; }
        public string NotaCredito_ID { get; set; }
    }

    public class NotaDeCredito
    {
        public string NotaCredito_ID { get; set; }
        public double Subtotal { get; set; }
        public double Total { get; set; }
        public DateTime FechaCreacion { get; set; }
        public int NumeroCaja { get; set; }
    }

    public class Caja
    {
        public int NumeroCaja { get; set; }
        public int Abierta { get; set; }
    }

}
