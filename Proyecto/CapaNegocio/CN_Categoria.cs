using CapaDatos;
using CapaEntidad;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaNegocio
{
    public class CN_Categoria
    {
        private CD_Categorias objcd_Categoria = new CD_Categorias();

        // Método para listar todas las categorías
        public List<Categoria> Listar()
        {
            return objcd_Categoria.Listar();
        }

        // Método para registrar una nueva categoría
        public int Registrar(Categoria obj, out string Mensaje)
        {
            Mensaje = string.Empty;
            if (obj.Descripcion == "")
            {
                Mensaje += "Es necesario el descripción de la categoría\n";
            }
            if (Mensaje != string.Empty)
            {
                // Si hay mensajes de error, devuelve el resultado de la operación de registro
                return objcd_Categoria.Registrar(obj, out Mensaje);
            }
            else
            {
                // Si no hay mensajes de error, intenta registrar la categoría
                return objcd_Categoria.Registrar(obj, out Mensaje);
            }
        }

        // Método para editar una categoría existente
        public bool Editar(Categoria obj, out string Mensaje)
        {
            Mensaje = string.Empty;
            if (obj.Descripcion == "")
            {
                Mensaje += "Es necesario la descripción de la categoría\n";
            }
            if (Mensaje != string.Empty)
            {
                // Si hay mensajes de error, devuelve el resultado de la operación de edición
                return objcd_Categoria.Editar(obj, out Mensaje);
            }
            if (Mensaje != string.Empty)
            {
                // Si hay mensajes de error, devuelve falso
                return false;
            }
            else
            {
                // Si no hay mensajes de error, intenta editar la categoría
                return objcd_Categoria.Editar(obj, out Mensaje);
            }
        }

        // Método para eliminar una categoría
        public bool Eliminar(Categoria obj, out string Mensaje)
        {
            return objcd_Categoria.Eliminar(obj, out Mensaje);
        }
    }
}
