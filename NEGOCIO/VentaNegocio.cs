using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace NEGOCIO
{
    public class VentaNegocio
    {
        public VentaNegocio()
        {
        }
        public int GuardarVentaConDetalle(DateTime fecha, int idCliente, decimal monto, int idMetodoPago, List<DetalleVentaInfo> detalles)
        {
            try
            {
                Venta venta = new Venta();
                venta.Fecha = fecha;
                venta.Monto = monto;
                venta.Idcliente = idCliente;
                if (venta.guardar())
                {
                    Venta ventaAux = new Venta();
                    DataTable dt = ventaAux.buscar("");
                    int idVenta = 0;
                    if (dt.Rows.Count > 0)
                    {
                        idVenta = Convert.ToInt32(dt.Rows[0]["id_venta"]);
                    }
                    foreach (DetalleVentaInfo detalle in detalles)
                    {
                        DetalleVenta dv = new DetalleVenta();
                        dv.Idventa = idVenta;
                        dv.Idproducto = detalle.IdProducto;
                        dv.Preciov = detalle.Precio;
                        dv.Cantidad = detalle.Cantidad;
                        dv.guardar();
                    }
                    return idVenta;
                }
                return 0;
            }
            catch
            {
                return 0;
            }
        }
        public LibelulaResponse ProcesarPagoQR(int idVenta, string emailCliente, decimal monto, List<DetalleVentaInfo> detalles)
        {
            try
            {
                LibelulaService libelula = new LibelulaService();
                LibelulaResponse response = libelula.RegistrarDeuda(idVenta, emailCliente, monto, detalles);
                if (response.Exito)
                {
                    Venta venta = new Venta();
                    venta.ActualizarDatosLibelula(idVenta, response.TransactionId, response.PaymentUrl, response.QrUrl, response.CodigoRecaudacion);
                }
                return response;
            }
            catch (Exception ex)
            {
                return new LibelulaResponse
                {
                    Exito = false,
                    Mensaje = "Error: " + ex.Message
                };
            }
        }
        public bool ConfirmarPago(string transactionId, string facturaUrl)
        {
            try
            {
                EmailService email = new EmailService();
                return true;
            }
            catch
            {
                return false;
            }
        }
        public DataTable ObtenerVentaPorId(int idVenta)
        {
            Venta venta = new Venta();
            return venta.buscar("");
        }
    }
}