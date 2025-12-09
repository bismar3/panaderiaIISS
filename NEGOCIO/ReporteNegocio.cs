using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace NEGOCIO
{
    public class ReporteNegocio
    {
        public ReporteNegocio()
        {
        }
        public DataTable GenerarReporteVentas(DateTime fechaInicio, DateTime fechaFin)
        {
            Reporte reporte = new Reporte();
            return reporte.VentasPorPeriodo(fechaInicio, fechaFin);
        }
        public DataTable GenerarResumen(DateTime fechaInicio, DateTime fechaFin)
        {
            Reporte reporte = new Reporte();
            return reporte.ResumenVentas(fechaInicio, fechaFin);
        }
        public DataTable GenerarReporteProductos(DateTime fechaInicio, DateTime fechaFin, int top)
        {
            Reporte reporte = new Reporte();
            return reporte.ProductosMasVendidos(fechaInicio, fechaFin, top);
        }
        public string GenerarHTMLReporte(DataTable datos, string titulo, DateTime fechaInicio, DateTime fechaFin)
        {
            StringBuilder html = new StringBuilder();
            html.Append("<html><head>");
            html.Append("<style>");
            html.Append("body { font-family: Arial, sans-serif; margin: 20px; }");
            html.Append("h2 { color: #2c3e50; }");
            html.Append("table { border-collapse: collapse; width: 100%; margin-top: 20px; }");
            html.Append("th { background-color: #3498db; color: white; padding: 10px; text-align: left; }");
            html.Append("td { border: 1px solid #ddd; padding: 8px; }");
            html.Append("tr:nth-child(even) { background-color: #f2f2f2; }");
            html.Append(".footer { margin-top: 20px; color: #7f8c8d; font-size: 12px; }");
            html.Append("</style></head><body>");
            html.Append("<h2>" + titulo + "</h2>");
            html.Append("<p><strong>Período:</strong> " + fechaInicio.ToString("dd/MM/yyyy") + " - " + fechaFin.ToString("dd/MM/yyyy") + "</p>");
            html.Append("<table>");
            html.Append("<tr>");
            foreach (DataColumn col in datos.Columns)
            {
                html.Append("<th>" + col.ColumnName + "</th>");
            }
            html.Append("</tr>");
            foreach (DataRow row in datos.Rows)
            {
                html.Append("<tr>");
                foreach (var item in row.ItemArray)
                {
                    html.Append("<td>" + item.ToString() + "</td>");
                }
                html.Append("</tr>");
            }
            html.Append("</table>");
            Configuracion config = new Configuracion();
            html.Append("<div class='footer'>");
            html.Append("<hr/>");
            html.Append("<p>" + config.ObtenerValor("EMPRESA_NOMBRE") + "<br/>");
            html.Append("NIT: " + config.ObtenerValor("EMPRESA_NIT") + "<br/>");
            html.Append(config.ObtenerValor("EMPRESA_DIRECCION") + "</p>");
            html.Append("<p>Generado: " + DateTime.Now.ToString("dd/MM/yyyy HH:mm") + "</p>");
            html.Append("</div>");
            html.Append("</body></html>");
            return html.ToString();
        }
        public bool EnviarReportePorCorreo(string destinatario, string titulo, string contenidoHTML)
        {
            EmailService email = new EmailService();
            return email.EnviarReporte(destinatario, titulo, contenidoHTML);
        }
    }
}