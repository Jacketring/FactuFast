using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
using CapaEntidad; // Importa el espacio de nombres CapaEntidad donde está definida la entidad Usuario
using System.Runtime.Remoting.Messaging;
using System.Collections;

namespace CapaDatos
{
    public class CD_Usuario
    {
        // Método para listar usuarios
        public List<Usuario> Listar()
        {
            List<Usuario> lista = new List<Usuario>(); // Crea una lista para almacenar los usuarios

            using (SqlConnection oconexion = new SqlConnection(Conexion.cadena)) // Crea la conexión a la base de datos
            {
                try
                {
                    StringBuilder query = new StringBuilder(); // Crea un constructor de cadena para construir la consulta SQL
                    query.AppendLine("select u.IdUsuario, u.Documento, u.NombreCompleto, u.Correo, u.Clave, u.Estado,r.IdRol,r.Descripcion from  usuario u");
                    query.AppendLine("inner join rol r on r.IdRol = u.IdRol"); // Construye la consulta SQL para seleccionar usuarios y sus roles

                    SqlCommand cmd = new SqlCommand(query.ToString(), oconexion); // Crea un comando SQL para ejecutar la consulta
                    cmd.CommandType = CommandType.Text; // Indica que el comando es de tipo Texto (consulta SQL)
                    oconexion.Open(); // Abre la conexión a la base de datos

                    using (SqlDataReader dr = cmd.ExecuteReader()) // Ejecuta el comando y crea un lector de datos
                    {
                        while (dr.Read()) // Lee los resultados de la consulta
                        {
                            // Crea un objeto Usuario y agrega los datos leídos de la base de datos
                            lista.Add(new Usuario()
                            {
                                IdUsuario = Convert.ToInt32(dr["IdUsuario"]),
                                Documento = dr["Documento"].ToString(),
                                NombreCompleto = dr["NombreCompleto"].ToString(),
                                Correo = dr["Correo"].ToString(),
                                Clave = dr["Clave"].ToString(),
                                Estado = Convert.ToBoolean(dr["Estado"]),
                                // Crea un objeto Rol y agrega los datos leídos del rol asociado al usuario
                                oRol = new Rol() { IdRol = Convert.ToInt32(dr["IdRol"]), Descripcion = dr["Descripcion"].ToString() }
                            });
                        }
                    }
                }
                catch (Exception ex)
                {
                    lista = new List<Usuario>(); // En caso de error, se crea una lista vacía
                }
            }
            return lista; // Devuelve la lista de usuarios
        }

        // Método para registrar un nuevo usuario
        public int Registrar(Usuario obj, out string Mensaje)
        {
            int idusuariogenerado = 0;
            Mensaje = string.Empty;

            try
            {
                using (SqlConnection oconexion = new SqlConnection(Conexion.cadena)) // Crea la conexión a la base de datos
                {
                    SqlCommand cmd = new SqlCommand("SP_REGISTRARUSUARIO", oconexion); // Crea un comando SQL para ejecutar el procedimiento almacenado de registro
                    cmd.Parameters.AddWithValue("Documento", obj.Documento);
                    cmd.Parameters.AddWithValue("NombreCompleto", obj.NombreCompleto);
                    cmd.Parameters.AddWithValue("Correo", obj.Correo);
                    cmd.Parameters.AddWithValue("Clave", obj.Clave);
                    cmd.Parameters.AddWithValue("IdRol", obj.oRol.IdRol);
                    cmd.Parameters.AddWithValue("Estado", obj.Estado);

                    cmd.Parameters.Add("IdUsuarioResultado", SqlDbType.Int).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Mensaje", SqlDbType.VarChar, 500).Direction = ParameterDirection.Output;

                    cmd.CommandType = CommandType.StoredProcedure; // Indica que el comando es de tipo Procedimiento Almacenado
                    oconexion.Open(); // Abre la conexión a la base de datos

                    cmd.ExecuteNonQuery(); // Ejecuta el procedimiento almacenado

                    // Obtiene el ID del usuario generado y el mensaje de respuesta del procedimiento almacenado
                    idusuariogenerado = Convert.ToInt32(cmd.Parameters["IdUsuarioResultado"].Value);
                    Mensaje = cmd.Parameters["Mensaje"].Value.ToString();
                }
            }
            catch (Exception ex)
            {
                idusuariogenerado = 0; // En caso de error, se establece el ID en 0
                Mensaje = ex.Message; // Se guarda el mensaje de error
            }

            return idusuariogenerado; // Devuelve el ID del usuario generado
        }

        // Método para editar un usuario existente
        public bool Editar(Usuario obj, out string Mensaje)
        {
            bool respuesta = false;
            Mensaje = string.Empty;

            try
            {
                using (SqlConnection oconexion = new SqlConnection(Conexion.cadena)) // Crea la conexión a la base de datos
                {
                    SqlCommand cmd = new SqlCommand("SP_EDITARUSUARIO", oconexion); // Crea un comando SQL para ejecutar el procedimiento almacenado de edición
                    cmd.Parameters.AddWithValue("IdUsuario ", obj.IdUsuario);
                    cmd.Parameters.AddWithValue("Documento", obj.Documento);
                    cmd.Parameters.AddWithValue("NombreCompleto", obj.NombreCompleto);
                    cmd.Parameters.AddWithValue("Correo", obj.Correo);
                    cmd.Parameters.AddWithValue("Clave", obj.Clave);
                    cmd.Parameters.AddWithValue("IdRol", obj.oRol.IdRol);
                    cmd.Parameters.AddWithValue("Estado", obj.Estado);

                    cmd.Parameters.Add("Respuesta", SqlDbType.Int).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Mensaje", SqlDbType.VarChar, 500).Direction = ParameterDirection.Output;

                    cmd.CommandType = CommandType.StoredProcedure; // Indica que el comando es de tipo Procedimiento Almacenado
                    oconexion.Open(); // Abre la conexión a la base de datos

                    cmd.ExecuteNonQuery(); // Ejecuta el procedimiento almacenado

                    // Obtiene la respuesta del procedimiento almacenado y el mensaje de respuesta
                    respuesta = Convert.ToBoolean(cmd.Parameters["Respuesta"].Value);
                    Mensaje = cmd.Parameters["Mensaje"].Value.ToString();
                }
            }
            catch (Exception ex)
            {
                respuesta = false; // En caso de error, se establece la respuesta como false
                Mensaje = ex.Message; // Se guarda el mensaje de error
            }

            return respuesta; // Devuelve la respuesta
        }

        // Método para eliminar un usuario
        public bool Eliminar(Usuario obj, out string Mensaje)
        {
            bool respuesta = false;
            Mensaje = string.Empty;

            try
            {
                using (SqlConnection oconexion = new SqlConnection(Conexion.cadena)) // Crea la conexión a la base de datos
                {
                    SqlCommand cmd = new SqlCommand("SP_ELIMINARUSUARIO", oconexion); // Crea un comando SQL para ejecutar el procedimiento almacenado de eliminación
                    cmd.Parameters.AddWithValue("IdUsuario ", obj.IdUsuario);
                    cmd.Parameters.Add("Respuesta", SqlDbType.Int).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Mensaje", SqlDbType.VarChar, 500).Direction = ParameterDirection.Output;

                    cmd.CommandType = CommandType.StoredProcedure; // Indica que el comando es de tipo Procedimiento Almacenado
                    oconexion.Open(); // Abre la conexión a la base de datos

                    cmd.ExecuteNonQuery(); // Ejecuta el procedimiento almacenado

                    // Obtiene la respuesta del procedimiento almacenado y el mensaje de respuesta
                    respuesta = Convert.ToBoolean(cmd.Parameters["Respuesta"].Value);
                    Mensaje = cmd.Parameters["Mensaje"].Value.ToString();
                }
            }
            catch (Exception ex)
            {
                respuesta = false; // En caso de error, se establece la respuesta como false
                Mensaje = ex.Message; // Se guarda el mensaje de error
            }

            return respuesta; // Devuelve la respuesta
        }
    }
}
