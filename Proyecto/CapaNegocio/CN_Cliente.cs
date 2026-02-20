using CapaDatos;
using CapaEntidad;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaNegocio
{
    public class CN_Cliente
    {
        private CD_Cliente objcd_Cliente = new CD_Cliente(); // Instancia de la clase de acceso a datos de Cliente

        // Método para listar todos los clientes
        public List<Cliente> Listar()
        {
            return objcd_Cliente.Listar(); // Llama al método Listar de la clase de acceso a datos de Cliente
        }

        // Método para registrar un nuevo cliente
        public int Registrar(Cliente obj, out string Mensaje)
        {
            Mensaje = string.Empty; // Inicializa el mensaje de salida

            // Validación de campos obligatorios
            if (obj.Documento == "")
            {
                Mensaje += "Es necesario el Documento de Cliente\n";
            }
            if (obj.NombreCompleto == "")
            {
                Mensaje += "Es necesario el nombre de Cliente\n";
            }
            if (obj.Telefono == "")
            {
                Mensaje += "Es necesario la telefono del Cliente\n";
            }
            if (obj.Correo == "")
            {
                Mensaje += "Es necesario la correo del Cliente\n";
            }

            // Si hay mensajes de error, devuelve 0
            if (Mensaje != string.Empty)
            {
                return 0;
            }
            // Si no hay mensajes de error, intenta registrar el cliente
            else
            {
                return objcd_Cliente.Registrar(obj, out Mensaje);
            }
        }

        // Método para editar un cliente existente
        public bool Editar(Cliente obj, out string Mensaje)
        {
            Mensaje = string.Empty; // Inicializa el mensaje de salida

            // Validación de campos obligatorios
            if (obj.Documento == "")
            {
                Mensaje += "Es necesario el Documento de Cliente\n";
            }
            if (obj.NombreCompleto == "")
            {
                Mensaje += "Es necesario el nombre de Cliente\n";
            }
            if (obj.Telefono == "")
            {
                Mensaje += "Es necesario la telefono del Cliente\n";
            }
            if (obj.Correo == "")
            {
                Mensaje += "Es necesario la correo del Cliente\n";
            }

            // Si hay mensajes de error, devuelve false
            if (Mensaje != string.Empty)
            {
                return false;
            }
            // Si no hay mensajes de error, intenta editar el cliente
            else
            {
                return objcd_Cliente.Editar(obj, out Mensaje);
            }
        }

        // Método para eliminar un cliente
        public bool Eliminar(Cliente obj, out string Mensaje)
        {
            return objcd_Cliente.Eliminar(obj, out Mensaje); // Llama al método Eliminar de la clase de acceso a datos de Cliente
        }
    }
}
