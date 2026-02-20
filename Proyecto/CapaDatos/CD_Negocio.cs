using CapaEntidad; // Importa el espacio de nombres CapaEntidad donde se encuentra la clase Negocio
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Runtime.Remoting.Messaging;

namespace CapaDatos
{
    public class CD_Negocio
    {
        // Método para obtener los datos del negocio
        public Negocio ObtenerDatos()
        {
            Negocio obj = new Negocio(); // Instancia de la clase Negocio para almacenar los datos

            try
            {
                using (SqlConnection conexion = new SqlConnection(Conexion.cadena))
                {
                    conexion.Open(); // Abrir la conexión a la base de datos

                    string query = "select IdNegocio, Nombre, RUC, Direccion from NEGOCIO where IdNegocio = 1"; // Consulta para obtener los datos del negocio
                    SqlCommand cmd = new SqlCommand(query, conexion);
                    cmd.CommandType = CommandType.Text;

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            // Asignar los datos del negocio a la instancia de la clase Negocio
                            obj = new Negocio()
                            {
                                IdNegocio = int.Parse(dr["IdNegocio"].ToString()),
                                Nombre = dr["Nombre"].ToString(),
                                RUC = dr["RUC"].ToString(),
                                Direccion = dr["Direccion"].ToString()
                            };
                        }
                    }
                }
            }
            catch
            {
                obj = new Negocio(); // En caso de error, se crea una instancia vacía de Negocio
            }

            return obj; // Devolver los datos del negocio
        }

        // Método para guardar los datos del negocio
        public bool GuardarDatos(Negocio objeto, out string mensaje)
        {
            mensaje = string.Empty; // Inicializar el mensaje como cadena vacía
            bool respuesta = true; // Variable para almacenar la respuesta de la operación

            try
            {
                using (SqlConnection conexion = new SqlConnection(Conexion.cadena))
                {
                    conexion.Open(); // Abrir la conexión a la base de datos

                    StringBuilder query = new StringBuilder();
                    query.AppendLine("update NEGOCIO set Nombre = @nombre,");
                    query.AppendLine("RUC = @ruc,");
                    query.AppendLine("Direccion = @direccion");
                    query.AppendLine("where IdNegocio = 1; "); // Consulta para actualizar los datos del negocio

                    SqlCommand cmd = new SqlCommand(query.ToString(), conexion);
                    cmd.Parameters.AddWithValue("@nombre", objeto.Nombre); // Pasar el nombre del negocio como parámetro
                    cmd.Parameters.AddWithValue("@ruc", objeto.RUC); // Pasar el RUC del negocio como parámetro
                    cmd.Parameters.AddWithValue("@direccion", objeto.Direccion); // Pasar la dirección del negocio como parámetro
                    cmd.CommandType = CommandType.Text;

                    if (cmd.ExecuteNonQuery() < 1)
                    {
                        mensaje = "Los datos no se pudieron guardar"; // Mensaje de error si no se actualizan los datos
                        respuesta = false;
                    }
                }
            }
            catch (Exception ex)
            {
                mensaje = ex.Message; // Obtener el mensaje de error en caso de excepción
                respuesta = false;
            }

            return respuesta; // Devolver la respuesta de la operación
        }

        // Método para obtener el logo del negocio
        public byte[] ObtenerLogo(out bool obtenido)
        {
            obtenido = true; // Establecer la bandera como verdadera por defecto
            byte[] LogoBytes = new byte[0]; // Arreglo de bytes para almacenar el logo del negocio

            try
            {
                using (SqlConnection conexion = new SqlConnection(Conexion.cadena))
                {
                    conexion.Open(); // Abrir la conexión a la base de datos

                    string query = "select Logo from NEGOCIO where IdNegocio = 1"; // Consulta para obtener el logo del negocio

                    SqlCommand cmd = new SqlCommand(query.ToString(), conexion);
                    cmd.CommandType = CommandType.Text;

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            LogoBytes = (byte[])dr["Logo"]; // Obtener los bytes del logo del negocio
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                obtenido = false; // Establecer la bandera como falsa en caso de error
                LogoBytes = new byte[0]; // Reiniciar el arreglo de bytes
            }

            return LogoBytes; // Devolver el logo del negocio
        }

        // Método para actualizar el logo del negocio
        public bool ActualizarLogo(byte[] image, out string mensaje)
        {
            mensaje = string.Empty; // Inicializar el mensaje como cadena vacía
            bool respuesta = true; // Variable para almacenar la respuesta de la operación

            try
            {
                using (SqlConnection conexion = new SqlConnection(Conexion.cadena))
                {
                    conexion.Open(); // Abrir la conexión a la base de datos

                    StringBuilder query = new StringBuilder();
                    query.AppendLine("update NEGOCIO set Logo = @imagen");
                    query.AppendLine("where IdNegocio = 1; "); // Consulta para actualizar el logo del negocio

                    SqlCommand cmd = new SqlCommand(query.ToString(), conexion);
                    cmd.Parameters.AddWithValue("@imagen", image); // Pasar el nuevo logo como parámetro
                    cmd.CommandType = CommandType.Text;

                    if (cmd.ExecuteNonQuery() < 1)
                    {
                        mensaje = "La imagen no se pudo actualizar"; // Mensaje de error si no se actualiza el logo
                        respuesta = false;
                    }
                }
            }
            catch (Exception ex)
            {
                mensaje = ex.Message; // Obtener el mensaje de error en caso de excepción
                respuesta = false;
            }

            return respuesta; // Devolver la respuesta de la operación
        }
    }
}
