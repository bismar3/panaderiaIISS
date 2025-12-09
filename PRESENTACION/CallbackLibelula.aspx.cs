using NEGOCIO;
using System;
using System.IO;
using System.Web;

namespace PRESENTACION
{
    public partial class CallbackLibelula : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                string rawData = "";
                using (StreamReader reader = new StreamReader(Request.InputStream))
                {
                    rawData = reader.ReadToEnd();
                }

                File.WriteAllText(@"C:\temp\callback_libelula.txt",
                    DateTime.Now.ToString() + " - " +
                    Request.QueryString.ToString() + " - " +
                    rawData);

                string transactionId = Request.QueryString["id_transaccion"];
                string estado = Request.QueryString["estado"];

                if (!string.IsNullOrEmpty(transactionId))
                {
                    if (estado == "PAGADO" || estado == "CONFIRMADO")
                    {
                        Venta venta = new Venta();
                        venta.ActualizarDatosLibelula(0, transactionId, "", "", "");
                    }
                }

                Response.ContentType = "text/plain";
                Response.Write("OK");
            }
            catch (Exception ex)
            {
                Response.ContentType = "text/plain";
                Response.Write("ERROR: " + ex.Message);
            }
        }
    }
}