using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net;
using System.Net.Mail;
namespace NEGOCIO
{
    public class EmailService
    {
        private string smtpHost;
        private int smtpPort;
        private string smtpUsuario;
        private string smtpPassword;
        private bool smtpSSL;
        private string empresaNombre;
        private string empresaEmail;
        public EmailService()
        {
            Configuracion config = new Configuracion();

            this.smtpHost = config.ObtenerValor("SMTP_HOST");
            this.smtpPort = string.IsNullOrEmpty(config.ObtenerValor("SMTP_PORT")) ? 587 : int.Parse(config.ObtenerValor("SMTP_PORT"));
            this.smtpUsuario = config.ObtenerValor("SMTP_USUARIO");
            this.smtpPassword = config.ObtenerValor("SMTP_PASSWORD");
            this.smtpSSL = config.ObtenerValor("SMTP_SSL") == "true";
            this.empresaNombre = config.ObtenerValor("EMPRESA_NOMBRE");
            this.empresaEmail = config.ObtenerValor("EMPRESA_EMAIL");

            // ✅ AGREGAR ESTOS LOGS EN EL CONSTRUCTOR
            System.Diagnostics.Debug.WriteLine("╔════════════════════════════════════════╗");
            System.Diagnostics.Debug.WriteLine("║   CONSTRUCTOR EmailService             ║");
            System.Diagnostics.Debug.WriteLine("╚════════════════════════════════════════╝");
            System.Diagnostics.Debug.WriteLine("SMTP_HOST leído: '" + this.smtpHost + "'");
            System.Diagnostics.Debug.WriteLine("SMTP_PORT leído: " + this.smtpPort);
            System.Diagnostics.Debug.WriteLine("SMTP_USUARIO leído: '" + this.smtpUsuario + "'");
            System.Diagnostics.Debug.WriteLine("SMTP_PASSWORD leído: '" + (string.IsNullOrEmpty(this.smtpPassword) ? "VACÍO" : "***") + "'");
            System.Diagnostics.Debug.WriteLine("SMTP_SSL leído: " + this.smtpSSL);
            System.Diagnostics.Debug.WriteLine("EMPRESA_NOMBRE leído: '" + this.empresaNombre + "'");
            System.Diagnostics.Debug.WriteLine("EMPRESA_EMAIL leído: '" + this.empresaEmail + "'");
            System.Diagnostics.Debug.WriteLine("════════════════════════════════════════");
        }
        public bool EnviarComprobantePago(string destinatario, int idVenta, decimal monto, string transactionId, string facturaUrl)
        {
            try
            {
                if (string.IsNullOrEmpty(smtpUsuario) || string.IsNullOrEmpty(smtpPassword))
                {
                    return true;
                }
                SmtpClient smtp = new SmtpClient(smtpHost, smtpPort);
                smtp.EnableSsl = smtpSSL;
                smtp.Credentials = new NetworkCredential(smtpUsuario, smtpPassword);
                MailMessage correo = new MailMessage();
                correo.From = new MailAddress(smtpUsuario, empresaNombre);
                correo.To.Add(destinatario);
                correo.Subject = "Comprobante de Pago - Venta #" + idVenta;
                correo.IsBodyHtml = true;
                correo.Body = GenerarHTMLComprobante(idVenta, monto, transactionId, facturaUrl);
                smtp.Send(correo);
                return true;
            }
            catch
            {
                return false;
            }
        }
        public bool EnviarNotificacionVenta(string destinatario, int idVenta, decimal monto)
        {
            try
            {
                if (string.IsNullOrEmpty(smtpUsuario) || string.IsNullOrEmpty(smtpPassword))
                {
                    return true;
                }
                SmtpClient smtp = new SmtpClient(smtpHost, smtpPort);
                smtp.EnableSsl = smtpSSL;
                smtp.Credentials = new NetworkCredential(smtpUsuario, smtpPassword);
                MailMessage correo = new MailMessage();
                correo.From = new MailAddress(smtpUsuario, empresaNombre);
                correo.To.Add(destinatario);
                correo.Subject = "Notificación de Venta - Venta #" + idVenta;
                correo.IsBodyHtml = true;
                correo.Body = GenerarHTMLNotificacion(idVenta, monto);
                smtp.Send(correo);
                return true;
            }
            catch
            {
                return false;
            }
        }
        public bool EnviarReporte(string destinatario, string tituloReporte, string contenidoHTML)
        {
            try
            {
                // Log de configuración
                System.Diagnostics.Debug.WriteLine("========================================");
                System.Diagnostics.Debug.WriteLine("🔍 INICIANDO ENVÍO DE EMAIL");
                System.Diagnostics.Debug.WriteLine("========================================");
                System.Diagnostics.Debug.WriteLine("SMTP Host: " + smtpHost);
                System.Diagnostics.Debug.WriteLine("SMTP Port: " + smtpPort);
                System.Diagnostics.Debug.WriteLine("SMTP Usuario: " + smtpUsuario);
                System.Diagnostics.Debug.WriteLine("SMTP Password: " + (string.IsNullOrEmpty(smtpPassword) ? "VACÍO" : "***"));
                System.Diagnostics.Debug.WriteLine("SMTP SSL: " + smtpSSL);
                System.Diagnostics.Debug.WriteLine("Destinatario: " + destinatario);
                System.Diagnostics.Debug.WriteLine("Asunto: Reporte de " + tituloReporte);
                System.Diagnostics.Debug.WriteLine("========================================");

                // Validaciones
                if (string.IsNullOrEmpty(smtpHost))
                {
                    throw new Exception("SMTP_HOST no está configurado en la base de datos");
                }

                if (string.IsNullOrEmpty(smtpUsuario))
                {
                    throw new Exception("SMTP_USUARIO no está configurado en la base de datos");
                }

                if (string.IsNullOrEmpty(smtpPassword))
                {
                    throw new Exception("SMTP_PASSWORD no está configurado en la base de datos");
                }

                // Crear cliente SMTP
                SmtpClient smtp = new SmtpClient(smtpHost, smtpPort);
                smtp.EnableSsl = smtpSSL;
                smtp.Credentials = new NetworkCredential(smtpUsuario, smtpPassword);
                smtp.Timeout = 30000; // 30 segundos

                System.Diagnostics.Debug.WriteLine("✅ Cliente SMTP creado correctamente");

                // Crear mensaje
                MailMessage correo = new MailMessage();
                correo.From = new MailAddress(smtpUsuario, empresaNombre);
                correo.To.Add(destinatario);
                correo.Subject = "Reporte de " + tituloReporte;
                correo.IsBodyHtml = true;
                correo.Body = contenidoHTML;

                System.Diagnostics.Debug.WriteLine("✅ Mensaje de correo creado correctamente");
                System.Diagnostics.Debug.WriteLine("📧 Intentando enviar...");

                // Enviar
                smtp.Send(correo);

                System.Diagnostics.Debug.WriteLine("========================================");
                System.Diagnostics.Debug.WriteLine("✅✅✅ EMAIL ENVIADO EXITOSAMENTE ✅✅✅");
                System.Diagnostics.Debug.WriteLine("========================================");

                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("========================================");
                System.Diagnostics.Debug.WriteLine("❌❌❌ ERROR AL ENVIAR EMAIL ❌❌❌");
                System.Diagnostics.Debug.WriteLine("========================================");
                System.Diagnostics.Debug.WriteLine("Tipo de error: " + ex.GetType().Name);
                System.Diagnostics.Debug.WriteLine("Mensaje: " + ex.Message);
                System.Diagnostics.Debug.WriteLine("Stack Trace: " + ex.StackTrace);

                if (ex.InnerException != null)
                {
                    System.Diagnostics.Debug.WriteLine("--- Inner Exception ---");
                    System.Diagnostics.Debug.WriteLine("Mensaje: " + ex.InnerException.Message);
                }

                System.Diagnostics.Debug.WriteLine("========================================");

                throw new Exception("Error al enviar correo: " + ex.Message, ex);
            }
        }
        private string GenerarHTMLComprobante(int idVenta, decimal monto, string transactionId, string facturaUrl)
        {
            string html = "<html><body style='font-family:Arial;'>";
            html += "<h2 style='color:#2c3e50;'>Comprobante de Pago</h2>";
            html += "<p>Su pago ha sido procesado exitosamente.</p>";
            html += "<p><strong>Venta:</strong> #" + idVenta + "</p>";
            html += "<p><strong>Monto:</strong> Bs. " + monto.ToString("N2") + "</p>";
            html += "<p><strong>Transaction ID:</strong> " + transactionId + "</p>";
            if (!string.IsNullOrEmpty(facturaUrl))
            {
                html += "<p><a href='" + facturaUrl + "'>Ver Factura</a></p>";
            }
            html += "<hr/><p style='color:#7f8c8d;'>Gracias por su compra.<br/>" + empresaNombre + "</p>";
            html += "</body></html>";
            return html;
        }
        private string GenerarHTMLNotificacion(int idVenta, decimal monto)
        {
            string html = "<html><body style='font-family:Arial;'>";
            html += "<h2 style='color:#27ae60;'>Venta Registrada</h2>";
            html += "<p>Se ha registrado una nueva venta.</p>";
            html += "<p><strong>Venta:</strong> #" + idVenta + "</p>";
            html += "<p><strong>Monto:</strong> Bs. " + monto.ToString("N2") + "</p>";
            html += "<hr/><p style='color:#7f8c8d;'>" + empresaNombre + "</p>";
            html += "</body></html>";
            return html;
        }
    }
}