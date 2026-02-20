using CapaDatos; // Importa el espacio de nombres CapaDatos donde se encuentra la clase CD_Venta
using CapaEntidad; // Importa el espacio de nombres CapaEntidad donde se encuentra la clase Venta y Detalle_Venta
using System;
using System.Collections.Generic;
using System.Data;

namespace CapaNegocio
{
    public class CN_Venta
    {
        // Instancia de la clase CD_Venta para acceder a sus métodos
        private CD_Venta objcd_venta = new CD_Venta();

        // Método para restar stock de un producto
        public bool RestarStock(int idproducto, int cantidad)
        {
            // Llama al método correspondiente de la capa de datos para restar el stock del producto
            return objcd_venta.RestarSTock(idproducto, cantidad);
        }

        // Método para sumar stock a un producto
        public bool SumarStock(int idproducto, int cantidad)
        {
            // Llama al método correspondiente de la capa de datos para sumar el stock al producto
            return objcd_venta.SumarStock(idproducto, cantidad);
        }

        // Método para obtener el siguiente correlativo de venta
        public int ObtenerCorrelativo()
        {
            // Llama al método correspondiente de la capa de datos para obtener el correlativo de venta
            return objcd_venta.ObtenerCorrecalitvo ();
        }

        // Método para registrar una venta
        public bool Registrar(Venta obj, DataTable DetalleVenta, out string Mensaje)
        {
            // Llama al método correspondiente de la capa de datos para registrar la venta
            return objcd_venta.Registrar(obj, DetalleVenta, out Mensaje);
        }

        // Método para obtener los detalles de una venta
        public Venta ObtenerVenta(string numero)
        {
            // Crea una nueva instancia de Venta
            Venta oVenta = objcd_venta.ObtenerVenta(numero);
            // Si el IdVenta de la venta es diferente de 0, obtiene los detalles de la venta
            if (oVenta.IdVenta != 0)
            {
                List<Detalle_Venta> oDetalleVenta = objcd_venta.ObtenerDetalleVenta(oVenta.IdVenta);
                oVenta.oDetalle = oDetalleVenta;
            }
            return oVenta;
        }
    }
}
