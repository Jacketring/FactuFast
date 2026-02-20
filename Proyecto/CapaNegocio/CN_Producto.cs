using CapaDatos; // Importa el espacio de nombres CapaDatos donde se encuentra la clase CD_Productos
using CapaEntidad; // Importa el espacio de nombres CapaEntidad donde se encuentra la clase Producto
using System;
using System.Collections.Generic;

namespace CapaNegocio
{
    public class CN_Producto
    {
        private CD_Productos objcd_productos = new CD_Productos(); // Instancia de la clase CD_Productos para acceder a sus métodos

        // Método para listar todos los productos
        public List<Producto> Listar()
        {
            // Llama al método correspondiente de la capa de datos para obtener la lista de productos
            return objcd_productos.Listar();
        }

        // Método para registrar un nuevo producto
        public int Registrar(Producto obj, out string Mensaje)
        {
            Mensaje = string.Empty;
            // Validar los datos del producto
            if (obj.Codigo == "")
            {
                Mensaje += "Es necesario el código del producto.\n";
            }
            if (obj.Nombre == "")
            {
                Mensaje += "Es necesario el nombre del producto.\n";
            }
            if (obj.Descripcion == "")
            {
                Mensaje += "Es necesario especificar una descripción válida para el producto.\n";
            }

            // Si hay mensajes de error, devuelve 0
            if (Mensaje != string.Empty)
            {
                return 0;
            }
            else
            {
                // Llama al método correspondiente de la capa de datos para registrar el producto
                return objcd_productos.Registrar(obj, out Mensaje);
            }
        }

        // Método para editar un producto existente
        public bool Editar(Producto obj, out string Mensaje)
        {
            Mensaje = string.Empty;
            // Validar los datos del producto
            if (obj.Codigo == "")
            {
                Mensaje += "Es necesario el código del producto.\n";
            }
            if (obj.Nombre == "")
            {
                Mensaje += "Es necesario el nombre del producto.\n";
            }
            if (obj.Descripcion == "")
            {
                Mensaje += "Es necesario especificar una descripción válida para el producto.\n";
            }

            // Si hay mensajes de error, devuelve false
            if (Mensaje != string.Empty)
            {
                return false;
            }
            else
            {
                // Llama al método correspondiente de la capa de datos para editar el producto
                return objcd_productos.Editar(obj, out Mensaje);
            }
        }

        // Método para eliminar un producto
        public bool Eliminar(Producto obj, out string Mensaje)
        {
            // Llama al método correspondiente de la capa de datos para eliminar el producto
            return objcd_productos.Eliminar(obj, out Mensaje);
        }
    }
}
