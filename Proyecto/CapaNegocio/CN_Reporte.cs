using CapaDatos; // Importa el espacio de nombres CapaDatos donde se encuentra la clase CD_Reporte
using CapaEntidad; // Importa el espacio de nombres CapaEntidad donde se encuentra la clase ReporteCompra y ReporteVenta
using System;
using System.Collections.Generic;

namespace CapaNegocio
{
    public class CN_Reporte
    {
        // Instancia de la clase CD_Reporte para acceder a sus métodos
        private CD_Reporte objcd_reporte = new CD_Reporte();

        // Método para generar un reporte de compras
        public List<ReporteCompra> Compra(string fechainicio, string fechafin, int idproveedor)
        {
            // Llama al método correspondiente de la capa de datos para generar el reporte de compras
            return objcd_reporte.Compra(fechainicio, fechafin, idproveedor);
        }

        // Método para generar un reporte de ventas
        public List<ReporteVenta> Venta(string fechainicio, string fechafin)
        {
            // Llama al método correspondiente de la capa de datos para generar el reporte de ventas
            return objcd_reporte.Venta(fechainicio, fechafin);
        }
    }
}
