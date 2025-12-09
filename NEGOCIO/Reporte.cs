using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DATOS;
namespace NEGOCIO
{
    public class Reporte : Conexion
    {
        public Reporte()
        {
        }
        public DataTable VentasPorPeriodo(DateTime fechaInicio, DateTime fechaFin)
        {
            iniciarSP("reporteVentasPorPeriodo");
            parametroFecha(fechaInicio, "fecha_inicio");
            parametroFecha(fechaFin, "fecha_fin");
            return mostrarData();
        }
        public DataTable ResumenVentas(DateTime fechaInicio, DateTime fechaFin)
        {
            iniciarSP("reporteResumenVentas");
            parametroFecha(fechaInicio, "fecha_inicio");
            parametroFecha(fechaFin, "fecha_fin");
            return mostrarData();
        }
        public DataTable ProductosMasVendidos(DateTime fechaInicio, DateTime fechaFin, int limite)
        {
            iniciarSP("reporteProductosMasVendidos");
            parametroFecha(fechaInicio, "fecha_inicio");
            parametroFecha(fechaFin, "fecha_fin");
            parametroInt(limite, "limite");
            return mostrarData();
        }
    }
}