using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DATOS;
namespace NEGOCIO
{
    public class MetodoPago : Conexion
    {
        private int id_metodo_pago;
        private string nombre;
        private string codigo;
        private bool activo;

        public MetodoPago()
        {
            id_metodo_pago = 0;
            nombre = "";
            codigo = "";
            activo = true;
        }
        public int IdMetodoPago
        {
            get { return this.id_metodo_pago; }
            set { this.id_metodo_pago = value; }
        }
        public string Nombre
        {
            get { return this.nombre; }
            set { this.nombre = value; }
        }
        public string Codigo
        {
            get { return this.codigo; }
            set { this.codigo = value; }
        }
        public bool Activo
        {
            get { return this.activo; }
            set { this.activo = value; }
        }
        public DataTable Listar()
        {
            iniciarSP("selectMetodoPago");
            return mostrarData();
        }
        public DataTable BuscarPorCodigo(string cod)
        {
            iniciarSP("buscarMetodoPagoCodigo");
            parametroVarchar(cod, "cod", 50);
            return mostrarData();
        }
    }
}