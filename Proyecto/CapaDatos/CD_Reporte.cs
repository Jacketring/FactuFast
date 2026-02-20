using CapaEntidad; // Importa el espacio de nombres CapaEntidad donde están definidas las entidades
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDatos
{
    public class CD_Reporte
    {
        // Método para generar reporte de compras
        public List<ReporteCompra> Compra(string fechainicio, string fechafin, int idproveedor)
        {
            List<ReporteCompra> lista = new List<ReporteCompra>();

            using (SqlConnection oconexion = new SqlConnection(Conexion.cadena)) // Crea la conexión a la base de datos
            {
                try
                {
                    StringBuilder query = new StringBuilder(); // Crea un constructor de cadena para construir la consulta SQL
                    SqlCommand cmd = new SqlCommand("sp_ReporteCompras", oconexion); // Crea un comando SQL para ejecutar el procedimiento almacenado
                    cmd.Parameters.AddWithValue("fechainicio", fechainicio); // Agrega parámetros al comando SQL
                    cmd.Parameters.AddWithValue("fechafin", fechafin);
                    cmd.Parameters.AddWithValue("idproveedor", idproveedor);
                    cmd.CommandType = CommandType.StoredProcedure; // Indica que el comando es un procedimiento almacenado

                    oconexion.Open(); // Abre la conexión a la base de datos
                    using (SqlDataReader dr = cmd.ExecuteReader()) // Ejecuta el comando y crea un lector de datos
                    {
                        while (dr.Read()) // Lee los resultados de la consulta
                        {
                            // Crea un objeto ReporteCompra y agrega los datos leídos de la base de datos
                            lista.Add(new ReporteCompra()
                            {
                                FechaCreacion = dr["FechaCreacion"].ToString(),
                                TipoDocumento = dr["TipoDocumento"].ToString(),
                                NumeroDocumento = dr["NumeroDocumento"].ToString(),
                                MontoTotal = dr["MontoTotal"].ToString(),
                                 UsuarioRegistrado = dr["UsuarioRegistro"].ToString(),
                                DocumentoProveedor = dr["DocumentoProveedor"].ToString(),
                                 RazonSocial = dr["RazonSocial"].ToString(),
                                 CodigoProducto = dr["CodigoProducto"].ToString(),
                                 NombreProducto = dr["NombreProducto"].ToString(),
                                 Categoria = dr["Categoria"].ToString(),
                                 PrecioCompra = dr["PrecioCompra"].ToString(),
                                   Cantidad = dr["Cantidad"].ToString(),
                                  Subtotal = dr["Subtotal"].ToString()
                            });
                        }
                    }
                }
                catch (Exception ex)
                {
                    lista = new List<ReporteCompra>(); // En caso de error, se crea una lista vacía
                }
            }
            return lista; // Devuelve la lista de reporte de compras
        }

        // Método para generar reporte de ventas
        public List<ReporteVenta> Venta(string fechainicio, string fechafin )
        {
            List<ReporteVenta> lista = new List<ReporteVenta>();

            using (SqlConnection oconexion = new SqlConnection(Conexion.cadena))
            {
                try
                {
                    StringBuilder query = new StringBuilder();
                    SqlCommand cmd = new SqlCommand("sp_ReporteVentas", oconexion);
                    cmd.Parameters.AddWithValue("fechainicio", fechainicio);
                    cmd.Parameters.AddWithValue("fechafin", fechafin);
                    cmd.CommandType = CommandType.StoredProcedure;

                    oconexion.Open();
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            lista.Add(new ReporteVenta()
                            {
                                FechaCreacion = dr["FechaCreacion"].ToString(),
                                TipoDocumento = dr["TipoDocumento"].ToString(),
                                NumeroDocumento = dr["NumeroDocumento"].ToString(),
                                MontoTotal = dr["MontoTotal"].ToString(),
                                UsuarioRegistrado = dr["UsuarioRegistro"].ToString(),
                                DocumentoCliente = dr["DocumentoCliente"].ToString(),
                                NombreCliente = dr["NombreDelCliente"].ToString(),
                                CodigoProducto = dr["CodigoProducto"].ToString(),
                                NombreProducto = dr["NombreProducto"].ToString(),
                                Categoria = dr["Categoria"].ToString(),
                                PrecioVenta = dr["PrecioVenta"].ToString(),
                                Cantidad = dr["Cantidad"].ToString(), 
                                Subtotal = dr["Subtotal"].ToString() 
                            });
                        }
                    }
                }
                catch (Exception ex)
                {
                    lista = new List<ReporteVenta>();
                }
            }
            return lista;
        }
    }
}
