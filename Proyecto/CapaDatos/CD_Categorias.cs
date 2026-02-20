using CapaEntidad; // Importa el espacio de nombres CapaEntidad donde se encuentra la clase Categoria
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;

namespace CapaDatos
{
    public class CD_Categorias
    {
        // Método para listar todas las categorías existentes en la base de datos
        public List<Categoria> Listar()
        {
            List<Categoria> lista = new List<Categoria>(); // Lista para almacenar las categorías recuperadas

            // Uso del bloque 'using' para garantizar la liberación de recursos
            using (SqlConnection oconexion = new SqlConnection(Conexion.cadena))
            {
                try
                {
                    StringBuilder query = new StringBuilder();
                    query.AppendLine("SELECT IdCategoria, Descripcion, Estado FROM CATEGORIA");

                    SqlCommand cmd = new SqlCommand(query.ToString(), oconexion); // Comando para ejecutar la consulta SQL
                    cmd.CommandType = CommandType.Text;
                    oconexion.Open(); // Abrir la conexión a la base de datos

                    // Usar un DataReader para leer los resultados de la consulta
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read()) // Iterar a través de los registros devueltos por la consulta
                        {
                            // Crear un nuevo objeto Categoria y agregarlo a la lista
                            lista.Add(new Categoria()
                            {
                                IdCategoria = Convert.ToInt32(dr["IdCategoria"]), // Obtener el ID de la categoría
                                Descripcion = dr["Descripcion"].ToString(), // Obtener la descripción de la categoría
                                Estado = dr["Estado"] != DBNull.Value ? Convert.ToBoolean(dr["Estado"]) : false // Manejar nulos en Estado
                            });
                        }
                    }
                }
                catch (Exception ex)
                {
                    // Manejar la excepción mostrando el mensaje de error
                    Console.WriteLine(ex.Message);
                }
            }

            return lista; // Devolver la lista de categorías recuperadas
        }

        // Método para registrar una nueva categoría en la base de datos
        public int Registrar(Categoria obj, out string Mensaje)
        {
            int idCategoriagenerado = 0; // Variable para almacenar el ID de la nueva categoría
            Mensaje = string.Empty; // Inicializar el mensaje como cadena vacía

            try
            {
                using (SqlConnection oconexion = new SqlConnection(Conexion.cadena))
                {
                    SqlCommand cmd = new SqlCommand("SP_RegistrarCategoria", oconexion); // Comando para llamar al procedimiento almacenado SP_RegistrarCategoria
                    cmd.Parameters.AddWithValue("@Descripcion", obj.Descripcion); // Pasar la descripción de la categoría como parámetro
                    cmd.Parameters.AddWithValue("@Estado", obj.Estado); // Pasar el estado de la categoría como parámetro
                    cmd.Parameters.Add("@Resultado", SqlDbType.Int).Direction = ParameterDirection.Output; // Parámetro de salida para obtener el ID generado
                    cmd.Parameters.Add("@Mensaje", SqlDbType.VarChar, 500).Direction = ParameterDirection.Output; // Parámetro de salida para obtener el mensaje de resultado
                    cmd.CommandType = CommandType.StoredProcedure;
                    oconexion.Open(); // Abrir la conexión a la base de datos

                    cmd.ExecuteNonQuery(); // Ejecutar el comando para registrar la categoría

                    // Obtener el ID generado y el mensaje de resultado desde los parámetros de salida
                    idCategoriagenerado = Convert.ToInt32(cmd.Parameters["@Resultado"].Value);
                    Mensaje = cmd.Parameters["@Mensaje"].Value.ToString();
                }
            }
            catch (Exception ex)
            {
                // Manejar la excepción mostrando el mensaje de error
                Console.WriteLine(ex.Message);
            }

            return idCategoriagenerado; // Devolver el ID de la nueva categoría
        }

        // Método para editar una categoría existente en la base de datos
        public bool Editar(Categoria obj, out string Mensaje)
        {
            bool resultado = false; // Variable para almacenar el resultado de la operación de edición
            Mensaje = string.Empty; // Inicializar el mensaje como cadena vacía

            try
            {
                using (SqlConnection oconexion = new SqlConnection(Conexion.cadena))
                {
                    SqlCommand cmd = new SqlCommand("SP_EditarCategoria", oconexion); // Comando para llamar al procedimiento almacenado SP_EditarCategoria
                    cmd.Parameters.AddWithValue("@IdCategoria", obj.IdCategoria); // Pasar el ID de la categoría como parámetro
                    cmd.Parameters.AddWithValue("@Descripcion", obj.Descripcion); // Pasar la nueva descripción de la categoría como parámetro
                    cmd.Parameters.AddWithValue("@Estado", obj.Estado); // Pasar el nuevo estado de la categoría como parámetro
                    cmd.Parameters.Add("@Resultado", SqlDbType.Int).Direction = ParameterDirection.Output; // Parámetro de salida para obtener el resultado de la operación
                    cmd.Parameters.Add("@Mensaje", SqlDbType.VarChar, 500).Direction = ParameterDirection.Output; // Parámetro de salida para obtener el mensaje de resultado
                    cmd.CommandType = CommandType.StoredProcedure;
                    oconexion.Open(); // Abrir la conexión a la base de datos

                    cmd.ExecuteNonQuery(); // Ejecutar el comando para editar la categoría

                    // Obtener el resultado de la operación y el mensaje de resultado desde los parámetros de salida
                    resultado = Convert.ToBoolean(cmd.Parameters["@Resultado"].Value);
                    Mensaje = cmd.Parameters["@Mensaje"].Value.ToString();
                }
            }
            catch (Exception ex)
            {
                // Manejar la excepción mostrando el mensaje de error
                Console.WriteLine(ex.Message);
            }

            return resultado; // Devolver el resultado de la operación de edición
        }

        // Método para eliminar una categoría de la base de datos
        public bool Eliminar(Categoria obj, out string Mensaje)
        {
            bool resultado = false; // Variable para almacenar el resultado de la operación de eliminación
            Mensaje = string.Empty; // Inicializar el mensaje como cadena vacía

            try
            {
                using (SqlConnection oconexion = new SqlConnection(Conexion.cadena))
                {
                    SqlCommand cmd = new SqlCommand("sp_ElimnarCategoria", oconexion); // Comando para llamar al procedimiento almacenado sp_ElimnarCategoria
                    cmd.Parameters.AddWithValue("@IdCategoria", obj.IdCategoria); // Pasar el ID de la categoría como parámetro
                    cmd.Parameters.Add("@Resultado", SqlDbType.Bit).Direction = ParameterDirection.Output; // Parámetro de salida para obtener el resultado de la operación
                    cmd.Parameters.Add("@Mensaje", SqlDbType.VarChar, 500).Direction = ParameterDirection.Output; // Parámetro de salida para obtener el mensaje de resultado
                    cmd.CommandType = CommandType.StoredProcedure;
                    oconexion.Open(); // Abrir la conexión a la base de datos

                    cmd.ExecuteNonQuery(); // Ejecutar el comando para eliminar la categoría

                    // Obtener el resultado de la operación y el mensaje de resultado desde los parámetros de salida
                    resultado = Convert.ToBoolean(cmd.Parameters["@Resultado"].Value);
                    Mensaje = cmd.Parameters["@Mensaje"].Value.ToString();
                }
            }
            catch (Exception ex)
            {
                // Manejar la excepción mostrando el mensaje de error
                Console.WriteLine(ex.Message);
            }

            return resultado; // Devolver el resultado de la operación de eliminación
        }

    }
}
