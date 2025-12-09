using NEGOCIO;
using System;
using System.Data;
using System.Text;
using System.Web.UI;

namespace PRESENTACION
{
    public partial class frmReportes : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                txtFechaInicio.Text = DateTime.Now.AddMonths(-1).ToString("yyyy-MM-dd");
                txtFechaFin.Text = DateTime.Now.ToString("yyyy-MM-dd");
            }
        }

        protected void btnGenerar_Click(object sender, EventArgs e)
        {
            try
            {
                DateTime fechaInicio = Convert.ToDateTime(txtFechaInicio.Text);
                DateTime fechaFin = Convert.ToDateTime(txtFechaFin.Text);
                string tipoReporte = ddlTipoReporte.SelectedValue;

                ReporteNegocio reporteNeg = new ReporteNegocio();
                DataTable datos = null;
                string tituloReporte = "";

                switch (tipoReporte)
                {
                    case "1": // Ventas por Período
                        datos = reporteNeg.GenerarReporteVentas(fechaInicio, fechaFin);
                        tituloReporte = "Ventas por Período";
                        lblMensaje.Text = "Reporte de Ventas generado";
                        lblMensaje.ForeColor = System.Drawing.Color.Green;
                        pnlResumen.Visible = false;
                        break;

                    case "2": // Resumen de Ventas
                        datos = reporteNeg.GenerarResumen(fechaInicio, fechaFin);
                        tituloReporte = "Resumen de Ventas";

                        if (datos.Rows.Count > 0)
                        {
                            DataRow row = datos.Rows[0];
                            StringBuilder resumen = new StringBuilder();
                            resumen.Append("<table style='width:100%; border-collapse: collapse;'>");
                            resumen.Append("<tr><td style='padding:8px; border:1px solid #ddd;'><b>Total Ventas:</b></td><td style='padding:8px; border:1px solid #ddd;'>" + row["total_ventas"].ToString() + "</td></tr>");
                            resumen.Append("<tr><td style='padding:8px; border:1px solid #ddd;'><b>Monto Total:</b></td><td style='padding:8px; border:1px solid #ddd;'>Bs. " + Convert.ToDecimal(row["monto_total"]).ToString("N2") + "</td></tr>");
                            resumen.Append("<tr><td style='padding:8px; border:1px solid #ddd;'><b>Monto Promedio:</b></td><td style='padding:8px; border:1px solid #ddd;'>Bs. " + Convert.ToDecimal(row["monto_promedio"]).ToString("N2") + "</td></tr>");
                            resumen.Append("<tr><td style='padding:8px; border:1px solid #ddd;'><b>Monto Pagado:</b></td><td style='padding:8px; border:1px solid #ddd;'>Bs. " + Convert.ToDecimal(row["monto_pagado"]).ToString("N2") + "</td></tr>");
                            resumen.Append("<tr><td style='padding:8px; border:1px solid #ddd;'><b>Monto Pendiente:</b></td><td style='padding:8px; border:1px solid #ddd;'>Bs. " + Convert.ToDecimal(row["monto_pendiente"]).ToString("N2") + "</td></tr>");
                            resumen.Append("</table>");
                            lblResumen.Text = resumen.ToString();
                            pnlResumen.Visible = true;
                        }
                        lblMensaje.Text = "Resumen de Ventas generado";
                        lblMensaje.ForeColor = System.Drawing.Color.Green;
                        break;

                    case "3": // Productos Más Vendidos
                        datos = reporteNeg.GenerarReporteProductos(fechaInicio, fechaFin, 10);
                        tituloReporte = "Productos Más Vendidos (Top 10)";
                        lblMensaje.Text = "Reporte de Productos Más Vendidos generado";
                        lblMensaje.ForeColor = System.Drawing.Color.Green;
                        pnlResumen.Visible = false;
                        break;
                }

                if (datos != null && datos.Rows.Count > 0)
                {
                    gvReporte.DataSource = datos;
                    gvReporte.DataBind();

                    // Guardar en sesión para enviar por correo
                    Session["DatosReporte"] = datos;
                    Session["TituloReporte"] = tituloReporte;
                    Session["FechaInicio"] = fechaInicio;
                    Session["FechaFin"] = fechaFin;
                }
                else
                {
                    lblMensaje.Text = "No hay datos para el período seleccionado";
                    lblMensaje.ForeColor = System.Drawing.Color.Orange;
                    gvReporte.DataSource = null;
                    gvReporte.DataBind();
                }
            }
            catch (Exception ex)
            {
                lblMensaje.Text = "Error: " + ex.Message;
                lblMensaje.ForeColor = System.Drawing.Color.Red;
            }
        }

        protected void btnEnviarCorreo_Click(object sender, EventArgs e)
        {
            try
            {
                if (Session["DatosReporte"] == null)
                {
                    lblMensaje.Text = "⚠️ Primero debe generar un reporte";
                    lblMensaje.ForeColor = System.Drawing.Color.Red;
                    return;
                }

                DataTable datos = (DataTable)Session["DatosReporte"];
                string tituloReporte = Session["TituloReporte"].ToString();
                DateTime fechaInicio = (DateTime)Session["FechaInicio"];
                DateTime fechaFin = (DateTime)Session["FechaFin"];

                // Obtener email destino desde configuración
                Configuracion config = new Configuracion();
                string emailDestino = config.ObtenerValor("EMPRESA_EMAIL");

                if (string.IsNullOrEmpty(emailDestino))
                {
                    emailDestino = "admin@www.tecnoweb.com";
                }

                // Generar HTML y enviar
                ReporteNegocio reporteNeg = new ReporteNegocio();
                string htmlReporte = reporteNeg.GenerarHTMLReporte(datos, tituloReporte, fechaInicio, fechaFin);

                bool enviado = reporteNeg.EnviarReportePorCorreo(emailDestino, tituloReporte, htmlReporte);

                if (enviado)
                {
                    lblMensaje.Text = "✅ Reporte enviado exitosamente a " + emailDestino;
                    lblMensaje.ForeColor = System.Drawing.Color.Green;
                }
                else
                {
                    lblMensaje.Text = "❌ Error al enviar el reporte";
                    lblMensaje.ForeColor = System.Drawing.Color.Red;
                }
            }
            catch (Exception ex)
            {
                lblMensaje.Text = "❌ Error: " + ex.Message;
                lblMensaje.ForeColor = System.Drawing.Color.Red;
            }
        }
    }
}