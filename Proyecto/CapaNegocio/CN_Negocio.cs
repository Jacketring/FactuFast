using CapaDatos;
using CapaEntidad;
using System;
using System.Collections.Generic;

namespace CapaNegocio
{
    public class CN_Negocio
    {
        // Instancia de la capa de datos para acceder a sus métodos
        private CD_Negocio objcd_Negocio = new CD_Negocio();

        // Método para obtener los datos del negocio
        public Negocio ObtenerDatos()
        {
            // Llama al método correspondiente de la capa de datos
            return objcd_Negocio.ObtenerDatos();
        }

        // Método para guardar los datos del negocio
        public bool GuardarDatos(Negocio obj, out string Mensaje)
        {
            Mensaje = string.Empty;

            // Validar los datos del negocio
            if (obj.Nombre == "")
            {
                Mensaje += "Es necesario el nombre completo del Negocio\n";
            }
            if (obj.RUC == "")
            {
                Mensaje += "Es necesario el RUC del Negocio\n";
            }
            if (obj.Direccion == "")
            {
                Mensaje += "Es necesario la dirección del Negocio\n";
            }

            // Si hay mensajes de error, devuelve falso
            if (Mensaje != string.Empty)
            {
                return false;
            }
            else
            {
                // Llama al método correspondiente de la capa de datos para guardar los datos
                return objcd_Negocio.GuardarDatos(obj, out Mensaje);
            }
        }

        // Método para obtener el logo del negocio
        public byte[] ObtenerLogo(out bool obtenido)
        {
            // Llama al método correspondiente de la capa de datos
            return objcd_Negocio.ObtenerLogo(out obtenido);
        }

        // Método para actualizar el logo del negocio
        public bool ActualizarLogo(byte[] imagen, out string mensaje)
        {
            // Llama al método correspondiente de la capa de datos
            return objcd_Negocio.ActualizarLogo(imagen, out mensaje);
        }
    }
}
