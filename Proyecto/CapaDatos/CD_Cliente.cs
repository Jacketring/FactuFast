using CapaEntidad; // Importa el espacio de nombres CapaEntidad donde se encuentra la clase Cliente
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDatos
{
    public class CD_Cliente
    {
        // Método para listar todos los clientes existentes en la base de datos
        public List<Cliente> Listar()
        {
            List<Cliente> lista = new List<Cliente>(); // Lista para almacenar los clientes recuperados

            // Uso del bloque 'using' para garantizar la liberación de recursos
            using (SqlConnection oconexion = new SqlConnection(Conexion.cadena))
            {
                try
                {
                    StringBuilder query = new StringBuilder();
                    query.AppendLine("select IdCliente, Documento, NombreCompleto, Correo, Telefono, Estado from CLIENTE");

                    SqlCommand cmd = new SqlCommand(query.ToString(), oconexion); // Comando para ejecutar la consulta SQL
                    cmd.CommandType = CommandType.Text;
                    oconexion.Open(); // Abrir la conexión a la base de datos

                    // Usar un DataReader para leer los resultados de la consulta
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read()) // Iterar a través de los registros devueltos por la consulta
                        {
                            // Crear un nuevo objeto Cliente y agregarlo a la lista
                            lista.Add(new Cliente()
                            {
                                IdCliente = Convert.ToInt32(dr["IdCliente"]), // Obtener el ID del cliente
                                Documento = dr["Documento"].ToString(), // Obtener el documento del cliente
                                NombreCompleto = dr["NombreCompleto"].ToString(), // Obtener el nombre completo del cliente
                                Correo = dr["Correo"].ToString(), // Obtener el correo del cliente
                                Telefono = dr["Telefono"].ToString(), // Obtener el teléfono del cliente
                                Estado = Convert.ToBoolean(dr["Estado"]) // Obtener el estado del cliente
                            });
                        }
                    }
                }
                catch (Exception ex)
                {
                    lista = new List<Cliente>(); // Reiniciar la lista en caso de excepción
                }
            }
            return lista; // Devolver la lista de clientes recuperados
        }

        // Método para registrar un nuevo cliente en la base de datos
        public int Registrar(Cliente obj, out string Mensaje)
        {
            int idClientegenerado = 0; // Variable para almacenar el ID del nuevo cliente
            Mensaje = string.Empty; // Inicializar el mensaje como cadena vacía

            try
            {
                using (SqlConnection oconexion = new SqlConnection(Conexion.cadena))
                {
                    SqlCommand cmd = new SqlCommand("sp_RegistrarClientes", oconexion); // Comando para llamar al procedimiento almacenado sp_RegistrarClientes
                    cmd.Parameters.AddWithValue("Documento", obj.Documento); // Pasar el documento del cliente como parámetro
                    cmd.Parameters.AddWithValue("NombreCompleto", obj.NombreCompleto); // Pasar el nombre completo del cliente como parámetro
                    cmd.Parameters.AddWithValue("Correo", obj.Correo); // Pasar el correo del cliente como parámetro
                    cmd.Parameters.AddWithValue("Telefono", obj.Telefono); // Pasar el teléfono del cliente como parámetro
                    cmd.Parameters.AddWithValue("Estado", obj.Estado); // Pasar el estado del cliente como parámetro

                    cmd.Parameters.Add("Resultado", SqlDbType.Int).Direction = ParameterDirection.Output; // Parámetro de salida para obtener el ID generado
                    cmd.Parameters.Add("Mensaje", SqlDbType.VarChar, 500).Direction = ParameterDirection.Output; // Parámetro de salida para obtener el mensaje de resultado

                    cmd.CommandType = CommandType.StoredProcedure;
                    oconexion.Open(); // Abrir la conexión a la base de datos

                    cmd.ExecuteNonQuery(); // Ejecutar el comando para registrar el cliente

                    // Obtener el ID generado y el mensaje de resultado desde los parámetros de salida
                    idClientegenerado = Convert.ToInt32(cmd.Parameters["Resultado"].Value);
                    Mensaje = cmd.Parameters["Mensaje"].Value.ToString();
                }
            }
            catch (Exception ex)
            {
                idClientegenerado = 0; // Reiniciar el ID generado en caso de excepción
                Mensaje = ex.Message; // Obtener el mensaje de error
            }

            return idClientegenerado; // Devolver el ID del nuevo cliente
        }

        // Método para editar un cliente existente en la base de datos
        public bool Editar(Cliente obj, out string Mensaje)
        {
            bool respuesta = false; // Variable para almacenar el resultado de la operación de edición
            Mensaje = string.Empty; // Inicializar el mensaje como cadena vacía

            try
            {
                using (SqlConnection oconexion = new SqlConnection(Conexion.cadena))
                {
                    SqlCommand cmd = new SqlCommand("sp_ModificarCliente", oconexion); // Comando para llamar al procedimiento almacenado sp_ModificarCliente
                    cmd.Parameters.AddWithValue("IdCliente", obj.IdCliente); // Pasar el ID del cliente como parámetro
                    cmd.Parameters.AddWithValue("Documento", obj.Documento); // Pasar el nuevo documento del cliente como parámetro
                    cmd.Parameters.AddWithValue("NombreCompleto", obj.NombreCompleto); // Pasar el nuevo nombre completo del cliente como parámetro
                    cmd.Parameters.AddWithValue("Correo", obj.Correo); // Pasar el nuevo correo del cliente como parámetro
                    cmd.Parameters.AddWithValue("Telefono", obj.Telefono); // Pasar el nuevo teléfono del cliente como parámetro
                    cmd.Parameters.AddWithValue("Estado", obj.Estado); // Pasar el nuevo estado del cliente como parámetro

                    cmd.Parameters.Add("Resultado", SqlDbType.Int).Direction = ParameterDirection.Output; // Parámetro de salida para obtener el resultado de la operación
                    cmd.Parameters.Add("Mensaje", SqlDbType.VarChar, 500).Direction = ParameterDirection.Output; // Parámetro de salida para obtener el mensaje de resultado

                    cmd.CommandType = CommandType.StoredProcedure;
                    oconexion.Open(); // Abrir la conexión a la base de datos

                    cmd.ExecuteNonQuery(); // Ejecutar el comando para editar el cliente

                    // Obtener el resultado de la operación y el mensaje de resultado desde los parámetros de salida
                    respuesta = Convert.ToBoolean(cmd.Parameters["Respuesta"].Value);
                    Mensaje = cmd.Parameters["Mensaje"].Value.ToString();
                }
            }
            catch (Exception ex)
            {
                respuesta = false; // Establecer el resultado de la operación como falso en caso de excepción
                Mensaje = ex.Message; // Obtener el mensaje de error
            }

            return respuesta; // Devolver el resultado de la operación de edición
        }

        // Método para eliminar un cliente de la base de datos
        public bool Eliminar(Cliente obj, out string Mensaje)
        {
            bool respuesta = false; // Variable para almacenar el resultado de la operación de eliminación
            Mensaje = string.Empty; // Inicializar el mensaje como cadena vacía

            try
            {
                using (SqlConnection oconexion = new SqlConnection(Conexion.cadena))
                {
                    oconexion.Open(); // Abrir la conexión antes de ejecutar la consulta

                    SqlCommand cmd = new SqlCommand("DELETE FROM cliente WHERE IdCliente = @id", oconexion); // Comando para eliminar el cliente
                    cmd.Parameters.AddWithValue("@id", obj.IdCliente); // Pasar el ID del cliente como parámetro
                    cmd.CommandType = CommandType.Text;

                    respuesta = cmd.ExecuteNonQuery() > 0 ? true : false; // Verificar si se eliminó al menos un registro

                    oconexion.Close(); // Cerrar la conexión después de usarla
                }
            }
            catch (Exception ex)
            {
                respuesta = false; // Establecer el resultado de la operación como falso en caso de excepción
                Mensaje = ex.Message; // Obtener el mensaje de error
            }

            return respuesta; // Devolver el resultado de la operación de eliminación
        }

    }
}
