using CapaEntidad; // Importa el espacio de nombres CapaEntidad donde se encuentra la clase Compra
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace CapaDatos
{
    public class CD_COMPRA
    {
        // Método para obtener el próximo correlativo de compra
        public int ObtenerCorrecalitvo()
        {
            int idCorrecalitvo = 0; // Variable para almacenar el correlativo de compra
            using (SqlConnection oconexion = new SqlConnection(Conexion.cadena))
            {
                try
                {
                    StringBuilder query = new StringBuilder();
                    query.AppendLine("select count(*) + 1 from COMPRA"); // Consulta para obtener el próximo correlativo
                    SqlCommand cmd = new SqlCommand(query.ToString(), oconexion);
                    cmd.CommandType = CommandType.Text;
                    oconexion.Open();
                    idCorrecalitvo = Convert.ToInt32(cmd.ExecuteScalar()); // Ejecutar la consulta y obtener el resultado
                }
                catch (Exception ex)
                {
                    // Manejar la excepción (no se hace nada en este caso)
                }
            }
            return idCorrecalitvo; // Devolver el correlativo de compra
        }

        // Método para registrar una compra en la base de datos
        public bool Registrar(Compra obj, DataTable DetalleCompra, out string Mensaje)
        {
            bool Respuesta = false; // Variable para almacenar la respuesta de la operación
            Mensaje = string.Empty; // Inicializar el mensaje como cadena vacía
            using (SqlConnection oconexion = new SqlConnection(Conexion.cadena))
            {
                try
                {
                    SqlCommand cmd = new SqlCommand("sp_RegistrarCompra", oconexion); // Comando para llamar al procedimiento almacenado sp_RegistrarCompra
                    cmd.Parameters.AddWithValue("IdUsuario", obj.oUsuario.IdUsuario); // Pasar el ID del usuario como parámetro
                    cmd.Parameters.AddWithValue("IdProveedor", obj.oProveder.IdProveedor); // Pasar el ID del proveedor como parámetro
                    cmd.Parameters.AddWithValue("TipoDocumento", obj.TipoDocumento); // Pasar el tipo de documento como parámetro
                    cmd.Parameters.AddWithValue("NumeroDocumento", obj.NumeroDocumento); // Pasar el número de documento como parámetro
                    cmd.Parameters.AddWithValue("MontoTotal", obj.MontoTotal); // Pasar el monto total como parámetro
                    cmd.Parameters.AddWithValue("DetalleCompra", DetalleCompra); // Pasar el detalle de la compra como parámetro
                    cmd.Parameters.Add("Resultado", SqlDbType.Int).Direction = ParameterDirection.Output; // Parámetro de salida para obtener el resultado
                    cmd.Parameters.Add("Mensaje", SqlDbType.VarChar, 500).Direction = ParameterDirection.Output; // Parámetro de salida para obtener el mensaje de resultado

                    cmd.CommandType = CommandType.StoredProcedure;
                    oconexion.Open(); // Abrir la conexión a la base de datos

                    cmd.ExecuteNonQuery(); // Ejecutar el comando para registrar la compra

                    // Obtener el resultado de la operación y el mensaje de resultado desde los parámetros de salida
                    Respuesta = Convert.ToBoolean(cmd.Parameters["Resultado"].Value);
                    Mensaje = cmd.Parameters["Mensaje"].Value.ToString();
                }
                catch (Exception ex)
                {
                    Respuesta = false; // Establecer la respuesta como falsa en caso de excepción
                    Mensaje = ex.Message; // Obtener el mensaje de error
                }
                return Respuesta; // Devolver la respuesta de la operación
            }
        }
        public Compra ObtenerCompra(string numero)
        {
            
            Compra obj = new Compra();
            using (SqlConnection oconexion = new SqlConnection(Conexion.cadena))
            {
                try
                {
                    StringBuilder query = new StringBuilder();
                    query.AppendLine("select c.IdCompra,");
                    query.AppendLine("u.NombreCompleto,");
                    query.AppendLine("c.TipoDocumento,c.NumeroDocumento,c.MontoTotal,convert(char(10), c.FechaCreacion, 103) as [FechaCreacion],");
                    query.AppendLine("pr.Documento,pr.RazonSocial");
                    query.AppendLine("FROM COMPRA c");
                    query.AppendLine("INNER JOIN USUARIO u ON u.IdUsuario = c.IdUsuario");
                    query.AppendLine("INNER JOIN PROOVEDOR pr ON pr.IdProveedor = c.IdProveedor");
                    query.AppendLine("where c.NumeroDocumento = @numero");

                    SqlCommand cmd = new SqlCommand(query.ToString(), oconexion);
                    cmd.Parameters.AddWithValue("@numero", numero);
                    cmd.CommandType = CommandType.Text;


                    oconexion.Open();

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            obj = new Compra()
                            {
                                IdCompra = Convert.ToInt32(dr["IdCompra"]),
                                oUsuario = new Usuario() { NombreCompleto = dr["NombreCompleto"].ToString() },
                                oProveder = new Proveedor() { Documento = dr["Documento"].ToString(), RazonSocial = dr["RazonSocial"].ToString() },
                                TipoDocumento = dr["TipoDocumento"].ToString(),
                                NumeroDocumento = dr["NumeroDocumento"].ToString(),
                                MontoTotal = Convert.ToDecimal(dr["MontoTotal"].ToString()),
                                FechaCreacion = dr["FechaCreacion"].ToString()

                            };
                        }
                    }
                }

                catch (Exception ex)
                {
                    obj = new Compra();
                
                }
            }
            return obj;
        }



        // Método para obtener los detalles de una compra
        public List<Detalle_Compra> ObtenerDetalleCompra(int idcompra)
        {
            List<Detalle_Compra> OLista = new List<Detalle_Compra>(); // Lista para almacenar los detalles de la compra
            try
            {
                using (SqlConnection conexion = new SqlConnection(Conexion.cadena))
                {
                    conexion.Open(); // Abrir la conexión a la base de datos
                    StringBuilder query = new StringBuilder();
                    query.AppendLine("select p.Nombre, dc.PrecioCompra, dc.Cantidad, dc.MontoTotal from DETALLE_COMPRA dc");
                    query.AppendLine("inner join PRODUCTO p on p.IdProducto = dc.IdProducto");
                    query.AppendLine("where dc.IdCompra = @idcompra"); // Consulta para obtener los detalles de la compra

                    SqlCommand cmd = new SqlCommand(query.ToString(), conexion);
                    cmd.Parameters.AddWithValue("@idcompra", idcompra); // Pasar el ID de la compra como parámetro
                    cmd.CommandType = System.Data.CommandType.Text;
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            // Agregar cada detalle de compra a la lista
                            OLista.Add(new Detalle_Compra
                            {
                                oProducto = new Producto() { Nombre = dr["Nombre"].ToString() },
                                PrecioCompra = Convert.ToDecimal(dr["PrecioCompra"].ToString()),
                                Cantidad = Convert.ToInt32(dr["Cantidad"].ToString()),
                                MontoTotal = Convert.ToDecimal(dr["MontoTotal"].ToString())
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                OLista = new List<Detalle_Compra>(); // Reiniciar la lista en caso de excepción
            }
            return OLista; // Devolver la lista de detalles de la compra
        }

    }
}
