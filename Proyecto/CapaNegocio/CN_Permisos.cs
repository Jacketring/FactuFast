using CapaDatos;
using CapaEntidad;
using System;
using System.Collections.Generic;

namespace CapaNegocio
{
    public class CN_Permisos
    {
        // Instancia de la capa de datos para acceder a sus métodos
        private CD_PERMISOS objcd_permisos = new CD_PERMISOS();

        // Método para listar los permisos de un usuario
        public List<Permisos> Listar(int IdUsuario)
        {
            // Llama al método correspondiente de la capa de datos
            return objcd_permisos.Listar(IdUsuario);
        }
    }
}
