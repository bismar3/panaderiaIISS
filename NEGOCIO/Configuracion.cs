using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DATOS;
namespace NEGOCIO
{
    public class Configuracion : Conexion
    {
        private int id_config;
        private string clave;
        private string valor;
        private string descripcion;

        public Configuracion()
        {
            id_config = 0;
            clave = "";
            valor = "";
            descripcion = "";
        }
        public int IdConfig
        {
            get { return this.id_config; }
            set { this.id_config = value; }
        }
        public string Clave
        {
            get { return this.clave; }
            set { this.clave = value; }
        }
        public string Valor
        {
            get { return this.valor; }
            set { this.valor = value; }
        }
        public string Descripcion
        {
            get { return this.descripcion; }
            set { this.descripcion = value; }
        }
        public string ObtenerValor(string claveParam)
        {
            try
            {
                System.Diagnostics.Debug.WriteLine(">>> ObtenerValor llamado con clave: '" + claveParam + "'");

                iniciarSP("obtenerConfiguracion");
                parametroVarchar(claveParam, "clav", 100);

                System.Diagnostics.Debug.WriteLine(">>> SP iniciado, obteniendo datos...");

                DataTable dt = mostrarData();

                System.Diagnostics.Debug.WriteLine(">>> DataTable obtenido, Rows.Count = " + dt.Rows.Count);

                if (dt.Rows.Count > 0)
                {
                    string valorObtenido = dt.Rows[0]["valor"].ToString();
                    System.Diagnostics.Debug.WriteLine(">>> Valor obtenido: '" + valorObtenido + "'");
                    return valorObtenido;
                }

                System.Diagnostics.Debug.WriteLine(">>> No se encontraron filas para la clave: " + claveParam);
                return "";
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(">>> ❌ ERROR en ObtenerValor:");
                System.Diagnostics.Debug.WriteLine(">>> Clave: " + claveParam);
                System.Diagnostics.Debug.WriteLine(">>> Tipo: " + ex.GetType().Name);
                System.Diagnostics.Debug.WriteLine(">>> Mensaje: " + ex.Message);
                System.Diagnostics.Debug.WriteLine(">>> Stack: " + ex.StackTrace);
                return "";
            }
        }
        public DataTable Listar()
        {
            iniciarSP("listarConfiguracion");
            return mostrarData();
        }
    }
}