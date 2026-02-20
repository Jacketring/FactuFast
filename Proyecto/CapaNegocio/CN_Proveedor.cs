using CapaDatos; // Importa el espacio de nombres CapaDatos donde se encuentra la clase CD_Proveedor
using CapaEntidad; // Importa el espacio de nombres CapaEntidad donde se encuentra la clase Proveedor
using System;
using System.Collections.Generic;

namespace CapaNegocio
{
    public class CN_Proveedor
    {
        // Instancia de la clase CD_Proveedor para acceder a sus métodos
        private CD_Proveedor objcd_Proveedor = new CD_Proveedor();

        // Método para listar todos los proveedores
        public List<Proveedor> Listar()
        {
            // Llama al método correspondiente de la capa de datos para obtener la lista de proveedores
            return objcd_Proveedor.Listar();
        }

        // Método para registrar un nuevo proveedor
        public int Registrar(Proveedor obj, out string Mensaje)
        {
            Mensaje = string.Empty;
            // Validar los datos del proveedor
            if (obj.Documento == "")
            {
                Mensaje += "Es necesario el Documento de Proveedor\n";
            }
            if (obj.RazonSocial == "")
            {
                Mensaje += "Es necesario la razón social del Proveedor\n";
            }
            if (obj.Correo == "")
            {
                Mensaje += "Es necesario el correo del Proveedor\n";
            }

            // Si hay mensajes de error, devuelve 0
            if (Mensaje != string.Empty)
            {
                return 0;
            }
            else
            {
                // Llama al método correspondiente de la capa de datos para registrar el proveedor
                return objcd_Proveedor.Registrar(obj, out Mensaje);
            }
        }

        // Método para editar un proveedor existente
        public bool Editar(Proveedor obj, out string Mensaje)
        {
            Mensaje = string.Empty;
            // Validar los datos del proveedor
            if (obj.Documento == "")
            {
                Mensaje += "Es necesario el Documento de Proveedor\n";
            }
            if (obj.RazonSocial == "")
            {
                Mensaje += "Es necesario la razón social del Proveedor\n";
            }
            if (obj.Correo == "")
            {
                Mensaje += "Es necesario el correo del Proveedor\n";
            }

            // Si hay mensajes de error, devuelve false
            if (Mensaje != string.Empty)
            {
                return false;
            }
            else
            {
                // Llama al método correspondiente de la capa de datos para editar el proveedor
                return objcd_Proveedor.Editar(obj, out Mensaje);
            }
        }

        // Método para eliminar un proveedor
        public bool Eliminar(Proveedor obj, out string Mensaje)
        {
            // Llama al método correspondiente de la capa de datos para eliminar el proveedor
            return objcd_Proveedor.Eliminar(obj, out Mensaje);
        }
    }
}
