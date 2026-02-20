using CapaEntidad; // Importa el espacio de nombres CapaEntidad donde se encuentra la clase Permisos
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDatos
{
    public class CD_PERMISOS
    {
        // Método para listar los permisos de un usuario
        public List<Permisos> Listar(int idusuario)
        {
            List<Permisos> lista = new List<Permisos>(); // Lista para almacenar los permisos

            using (SqlConnection oconexion = new SqlConnection(Conexion.cadena))
            {
                try
                {
                    StringBuilder query = new StringBuilder();
                    query.AppendLine("select p.IdRol, p.NombreMenu from PERMISO p"); // Consulta para obtener los permisos
                    query.AppendLine("inner join rol r on r.IdRol = p.IdRol");
                    query.AppendLine("inner join USUARIO u on u.IdRol = r.IdRol");
                    query.AppendLine("where u.IdUsuario = @idusuario"); // Filtro por ID de usuario

                    SqlCommand cmd = new SqlCommand(query.ToString(), oconexion);
                    cmd.Parameters.AddWithValue("@idusuario", idusuario); // Pasar el ID de usuario como parámetro
                    cmd.CommandType = CommandType.Text;
                    oconexion.Open(); // Abrir la conexión a la base de datos

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            lista.Add(new Permisos()
                            {
                                oRol = new Rol { IdRol = Convert.ToInt32(dr["IdRol"]) }, // Crear una instancia de Rol con el ID obtenido
                                NombreMenu = dr["NombreMenu"].ToString(), // Obtener el nombre del menú
                            });
                        }
                    }
                }
                catch (Exception ex)
                {
                    lista = new List<Permisos>(); // Reiniciar la lista en caso de excepción
                }
            }
            return lista; // Devolver la lista de permisos
        }
    }
}
