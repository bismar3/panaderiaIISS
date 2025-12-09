    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;
    using System.Net.Http;
    using Newtonsoft.Json;
    namespace NEGOCIO
    {
        public class LibelulaResponse
        {
            public string TransactionId { get; set; }
            public string PaymentUrl { get; set; }
            public string QrUrl { get; set; }
            public string CodigoRecaudacion { get; set; }
            public bool Exito { get; set; }
            public string Mensaje { get; set; }
        }
        public class LibelulaService
        {
            private string appKey;
            private string apiUrl;
            private string ambiente;
            public LibelulaService()
            {
                Configuracion config = new Configuracion();
                this.appKey = config.ObtenerValor("LIBELULA_APPKEY");
                this.apiUrl = config.ObtenerValor("LIBELULA_API_URL");
                this.ambiente = config.ObtenerValor("LIBELULA_AMBIENTE");
            }
            public LibelulaResponse RegistrarDeuda(int idVenta, string emailCliente, decimal monto, List<DetalleVentaInfo> detalles)
            {
                try
                {
                var deuda = new
                {
                    appkey = this.appKey,
                    email_cliente = emailCliente,
                    identificador_deuda = "VENTA-" + DateTime.Now.Ticks.ToString(),
                    descripcion = "Venta #" + idVenta.ToString(),
                    callback_url = new Configuracion().ObtenerValor("LIBELULA_CALLBACK_URL"),
                    lineas_detalle_deuda = detalles.Select(d => new
                    {
                        concepto = d.Descripcion,
                        cantidad = d.Cantidad,
                        costo_unitario = Math.Round(d.Precio, 2),
                        descuento_unitario = 0
                    }).ToList(),
                    lineas_metapago = new List<object>()
                };
                string json = JsonConvert.SerializeObject(deuda);
                System.IO.File.WriteAllText(@"C:\temp\libelula_request.txt", json);
                using (HttpClient client = new HttpClient())
                {
                        client.BaseAddress = new Uri("https://api.libelula.bo/");
                        var content = new StringContent(json, Encoding.UTF8, "application/json");
                        var response = client.PostAsync("rest/deuda/registrar", content).Result;
                        if (response.IsSuccessStatusCode)
                        {
                            string resultado = response.Content.ReadAsStringAsync().Result;

                            System.IO.File.WriteAllText(@"C:\temp\libelula_response.txt", resultado);

                            dynamic obj = JsonConvert.DeserializeObject(resultado);
                            return new LibelulaResponse
                            {
                                TransactionId = obj.id_transaccion != null ? obj.id_transaccion.ToString() : "",
                                PaymentUrl = obj.url_pasarela_pagos != null ? obj.url_pasarela_pagos.ToString() : "",
                                QrUrl = obj.qr_simple_url != null ? obj.qr_simple_url.ToString() : "",
                                CodigoRecaudacion = obj.codigo_recaudacion != null ? obj.codigo_recaudacion.ToString() : "",
                                Exito = true,
                                Mensaje = "QR generado exitosamente"
                            };
                        }
                        else
                        {
                            return new LibelulaResponse
                            {
                                Exito = false,
                                Mensaje = "Error al conectar con Libélula: " + response.StatusCode
                            };
                        }
                    }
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
        }
        public class DetalleVentaInfo
        {
            public int IdProducto { get; set; }
            public string Descripcion { get; set; }
            public decimal Precio { get; set; }
            public int Cantidad { get; set; }
        }
    }
