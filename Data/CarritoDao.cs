using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using store_net.Entities;
using store_net.Entities.dtos;
using store_net.Utils;
using System.Collections.Generic;

namespace store_net.Data
{
    public class CarritoDao : ICarritoDao
    {
        private readonly IConfiguration configuration;
        string cadena_conexion;
        public CarritoDao(IConfiguration configuration)
        {
            this.configuration = configuration;
            cadena_conexion = configuration.GetConnectionString("DefaultConnection");
        }
        public bool agregarArticulo(ArticuloCarritoRequest request){
            try
            {
                using (SqlConnection connection = new SqlConnection(cadena_conexion))
                {
                    connection.Open();
                    using (SqlCommand command = connection.CreateCommand())
                    {
                        command.CommandText = "Insert into [dbo].[Cliente_Articulo]([id_cliente],[codigo_articulo], [cantidad]) Values( @id_cliente, @codigo, @cantidad)";
                        command.Parameters.AddWithValue("@codigo", request.codigo);
                        command.Parameters.AddWithValue("@id_cliente", request.id_cliente);
                        command.Parameters.AddWithValue("@cantidad", request.cantidad);
                        command.ExecuteNonQuery();
                    }
                }
                return true;
            }
            catch (System.Exception e)
            {

                return false;
            }
        }

        public bool update(ArticuloCarritoRequest request)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(cadena_conexion))
                {
                    connection.Open();
                    using (SqlCommand command = connection.CreateCommand())
                    {
                        command.CommandText = @"Update [dbo].[Cliente_Articulo]
                          set [cantidad] = @Cantidad
                          Where [id_cliente] = @id_cliente
                          and [codigo_articulo] = @codigo_articulo";
                        command.Parameters.AddWithValue("@codigo_articulo", request.codigo);
                        command.Parameters.AddWithValue("@id_cliente", request.id_cliente);
                        command.Parameters.AddWithValue("@cantidad", request.cantidad);
                        command.ExecuteNonQuery();
                    }
                }
                return true;
            }
            catch (System.Exception)
            {

                return false;
            }
        }


        public List<ArticuloCarritoDto> buscarArticuloCarrito(ArticuloCarritoRequest request)
        {
            List<ArticuloCarritoDto> articulos = new List<ArticuloCarritoDto>();
            using (SqlConnection connection = new SqlConnection(cadena_conexion))
            {
                connection.Open();
                using (SqlCommand command = new SqlCommand())
                {
                    command.Connection = connection;
                    command.CommandText = @"SELECT [id_cliente]
                        ,[codigo_articulo]
                        ,[cantidad]
                        ,[fecha]
                    FROM [dbo].[Cliente_Articulo]
                    Where id_cliente = @id_cliente and codigo_articulo = @codigo_articulo
    
                    ";
                    command.Parameters.AddWithValue("@id_cliente", request.id_cliente);
                    command.Parameters.AddWithValue("@codigo_articulo", request.codigo);

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            articulos.Add(new ArticuloCarritoDto()
                            {
                                id_cliente = reader.GetInt32(0),
                                codigo_articulo = reader.GetString(1),
                                cantidad = reader.GetInt32(2),
                            });
                        }
                        return articulos;
                    }
                }
            }
        }
    }
}
