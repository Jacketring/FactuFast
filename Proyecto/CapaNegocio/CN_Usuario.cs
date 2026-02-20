using CapaDatos; // Importa el espacio de nombres CapaDatos donde se encuentra la clase CD_Usuario
using CapaEntidad; // Importa el espacio de nombres CapaEntidad donde se encuentra la clase Usuario
using System;
using System.Collections.Generic;

namespace CapaNegocio
{
    public class CN_Usuario
    {
        // Instancia de la clase CD_Usuario para acceder a sus métodos
        private CD_Usuario objcd_usuario = new CD_Usuario();

        // Método para listar todos los usuarios
        public List<Usuario> Listar()
        {
            // Llama al método correspondiente de la capa de datos para obtener la lista de usuarios
            return objcd_usuario.Listar();
        }

        // Método para registrar un nuevo usuario
        public int Registrar(Usuario obj, out string Mensaje)
        {
            Mensaje = string.Empty;
            // Validar los datos del usuario
            if (obj.Documento == "")
            {
                Mensaje += "Es necesario el Documento de usuario\n";
            }
            if (obj.NombreCompleto == "")
            {
                Mensaje += "Es necesario el nombre de usuario\n";
            }
            if (obj.Clave == "")
            {
                Mensaje += "Es necesario la contraseña del Usuario\n";
            }

            // Si hay mensajes de error, devuelve 0
            if (Mensaje != string.Empty)
            {
                return 0;
            }
            else
            {
                // Llama al método correspondiente de la capa de datos para registrar el usuario
                return objcd_usuario.Registrar(obj, out Mensaje);
            }
        }

        // Método para editar un usuario existente
        public bool Editar(Usuario obj, out string Mensaje)
        {
            Mensaje = string.Empty;
            // Validar los datos del usuario
            if (obj.Documento == "")
            {
                Mensaje += "Es necesario el Documento de usuario\n";
            }
            if (obj.NombreCompleto == "")
            {
                Mensaje += "Es necesario el nombre de usuario\n";
            }
            if (obj.Clave == "")
            {
                Mensaje += "Es necesario la contraseña del Usuario\n";
            }

            // Si hay mensajes de error, devuelve false
            if (Mensaje != string.Empty)
            {
                return false;
            }
            else
            {
                // Llama al método correspondiente de la capa de datos para editar el usuario
                return objcd_usuario.Editar(obj, out Mensaje);
            }
        }

        // Método para eliminar un usuario
        public bool Eliminar(Usuario obj, out string Mensaje)
        {
            // Llama al método correspondiente de la capa de datos para eliminar el usuario
            return objcd_usuario.Eliminar(obj, out Mensaje);
        }
    }
}
