using CapaEntidad; // Importa el espacio de nombres CapaEntidad donde está definida la entidad Rol
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDatos
{
    public class CD_Rol
    {
        // Método para listar roles
        public List<Rol> Listar()
        {
            List<Rol> lista = new List<Rol>(); // Crea una lista para almacenar los roles

            using (SqlConnection oconexion = new SqlConnection(Conexion.cadena)) // Crea la conexión a la base de datos
            {
                try
                {
                    StringBuilder query = new StringBuilder(); // Crea un constructor de cadena para construir la consulta SQL
                    query.AppendLine("select IdRol, Descripcion from ROL"); // Construye la consulta SQL para seleccionar roles

                    SqlCommand cmd = new SqlCommand(query.ToString(), oconexion); // Crea un comando SQL para ejecutar la consulta
                    cmd.CommandType = CommandType.Text; // Indica que el comando es de tipo Texto (consulta SQL)
                    oconexion.Open(); // Abre la conexión a la base de datos

                    using (SqlDataReader dr = cmd.ExecuteReader()) // Ejecuta el comando y crea un lector de datos
                    {
                        while (dr.Read()) // Lee los resultados de la consulta
                        {
                            // Crea un objeto Rol y agrega los datos leídos de la base de datos
                            lista.Add(new Rol()
                            {
                                IdRol = Convert.ToInt32(dr["IdRol"]),
                                Descripcion = dr["Descripcion"].ToString()
                            });
                        }
                    }
                }
                catch (Exception ex)
                {
                    lista = new List<Rol>(); // En caso de error, se crea una lista vacía
                }
            }
            return lista; // Devuelve la lista de roles
        }
    }
}
