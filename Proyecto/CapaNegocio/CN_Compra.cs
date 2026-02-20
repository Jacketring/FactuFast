using CapaDatos;
using CapaEntidad;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaNegocio
{
    public class CN_Compra
    {
        private CD_COMPRA objcd_Compra = new CD_COMPRA();

        public int ObtenerCorrelativo()
        {
            return objcd_Compra.ObtenerCorrecalitvo();

        }

        public bool Registrar(Compra obj, DataTable DetalleCompra, out string Mensaje)
        {
            Mensaje = string.Empty;

            return objcd_Compra.Registrar(obj, DetalleCompra, out Mensaje);



        }
        public Compra ObtenerCompra(string numero)
        {
            // Obtener la compra
           Compra oCompraw = objcd_Compra.ObtenerCompra(numero);
            if (oCompraw != null)
            {
                // Obtener el detalle de la compra
                List<Detalle_Compra> oDetalleCompra = objcd_Compra.ObtenerDetalleCompra(oCompraw.IdCompra);
                // Asignar el detalle de la compra a la compra
                oCompraw.oDetalleCompra = oDetalleCompra;
           }
          
            return oCompraw;
        } 
    }
}