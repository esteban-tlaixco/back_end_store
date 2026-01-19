using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using store_net.Entities;
using store_net.Entities.dtos;
using System.Collections.Generic;

namespace store_net.Data
{
    public class ArticuloDao : IArticuloDao
    {
        private readonly IConfiguration configuration;
        private string cadena_conexion;

        public ArticuloDao(IConfiguration configuration)
        {
            this.configuration = configuration;
            cadena_conexion = configuration.GetConnectionString("DefaultConnection");
        }

        public List<Articulo> all()
        {
            List < Articulo > articulos = new List<Articulo> ();   
            using (SqlConnection connection = new SqlConnection(cadena_conexion))
            {
                connection.Open();
                using (SqlCommand command = connection.CreateCommand()) { 
                    command.Connection = connection;
                    command.CommandText = "SELECT codigo, descripcion, precio, imagen, stock FROM [dbo].[Articulo]";
                    using (SqlDataReader reader = command.ExecuteReader()) {
                        while (reader.Read()) {
                            articulos.Add(new Articulo()
                            {
                                codigo = reader.GetString(0),
                                descripcion = reader.GetString(1),
                                precio = reader.GetDecimal(2),
                                imagen = reader.GetString(3),
                                stock = reader.GetDouble(4),


                            });
                        }
                        return articulos;
                    }
                }
            }
        }

        public List<Articulo> findById(string codigo)
        {
            List<Articulo> articulos = new List<Articulo>();
            using (SqlConnection connection = new SqlConnection(cadena_conexion))
            {
                connection.Open();
                using (SqlCommand command = new SqlCommand())
                {
                    command.Connection = connection;
                    command.CommandText = @"SELECT art.codigo, art.descripcion, art.precio, art.imagen, art.stock, t.id
                    FROM [dbo].[Articulo] art
                    inner join Articulo_Tienda arti on art.codigo = arti.codigo_articulo
                    inner join Tienda t on t.id = arti.id_tienda
                    Where art.codigo = @codigo";
                    command.Parameters.AddWithValue("@codigo", codigo);

                    using (SqlDataReader reader = command.ExecuteReader()) {
                        while (reader.Read()) {
                            articulos.Add(new Articulo()
                            {
                                codigo = reader.GetString(0),
                                descripcion = reader.GetString(1),
                                precio = reader.GetDecimal(2),
                                imagen = reader.GetString(3),
                                stock = reader.GetDouble(4),
                                id_tienda = reader.GetInt32(5),
                            });
                        }
                        return articulos;
                    }
                }
            }
        }

        public List<Articulo> findByCodigo(string codigo)
        {
            List<Articulo> articulos = new List<Articulo>();
            using (SqlConnection connection = new SqlConnection(cadena_conexion))
            {
                connection.Open();
                using (SqlCommand command = new SqlCommand())
                {
                    command.Connection = connection;
                    command.CommandText = @"SELECT TOP (1000) [codigo]
                          ,[descripcion]
                          ,[precio]
                          ,[imagen]
                          ,[stock]
                      FROM [dbo].[Articulo]
                    Where codigo = @codigo";
                    command.Parameters.AddWithValue("@codigo", codigo);

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            articulos.Add(new Articulo()
                            {
                                codigo = reader.GetString(0),
                                descripcion = reader.GetString(1),
                                precio = reader.GetDecimal(2),
                                imagen = reader.GetString(3),
                                stock = reader.GetDouble(4),
                            });
                        }
                        return articulos;
                    }
                }
            }
        }

        public int delete(string codigo)
        {
            using (SqlConnection connection = new SqlConnection(cadena_conexion))
            {
                connection.Open();
                using (SqlCommand cmd = new SqlCommand())
                {
                    cmd.Connection = connection;
                    cmd.CommandText = "Delete [dbo].[Articulo] Where codigo = @codigo";
                    cmd.Parameters.AddWithValue("@codigo", codigo);
                    return cmd.ExecuteNonQuery();
                }
            }
        }

        public int delete_articulo_tienda(string codigo)
        {
            using (SqlConnection connection = new SqlConnection(cadena_conexion))
            {
                connection.Open();
                using (SqlCommand cmd = new SqlCommand())
                {
                    cmd.Connection = connection;
                    cmd.CommandText = "Delete [dbo].[Articulo_Tienda] Where codigo_articulo = @codigo";
                    cmd.Parameters.AddWithValue("@codigo", codigo);
                    return cmd.ExecuteNonQuery();
                }
            }
        }



        public int save(Articulo request)
        {
            using (SqlConnection connection = new SqlConnection(cadena_conexion))
            {
                connection.Open();
                using (SqlCommand command = new SqlCommand())
                {
                    command.Connection = connection;
                    command.CommandText = "INSERT INTO [dbo].[Articulo] (codigo, descripcion, precio, stock, imagen) " +
                        "Values(@codigo, @descripcion, @precio, @stock, @imagen)";
                    command.Parameters.AddWithValue("@codigo", request.codigo);
                    command.Parameters.AddWithValue("@descripcion", request.descripcion);
                    command.Parameters.AddWithValue("@precio", request.precio);
                    command.Parameters.AddWithValue("@imagen", request.imagen);
                    command.Parameters.AddWithValue("@stock", request.stock);

                    return command.ExecuteNonQuery();
                }
            }
        }

        public int update(Articulo request)
        {
            using (SqlConnection connection = new SqlConnection(cadena_conexion))
            {
                connection.Open();
                using (SqlCommand command = new SqlCommand())
                {
                    command.Connection = connection;
                    command.CommandText = "Update [dbo].[Articulo] " +
                        "set descripcion = @descripcion," +
                        " precio = @precio, stock=@stock, imagen = @imagen " +
                        "Where codigo = @codigo";
                    command.Parameters.AddWithValue("@codigo", request.codigo);
                    command.Parameters.AddWithValue("@descripcion", request.descripcion);
                    command.Parameters.AddWithValue("@precio", request.precio);
                    command.Parameters.AddWithValue("@imagen", request.imagen);
                    command.Parameters.AddWithValue("@stock", request.stock);

                    return command.ExecuteNonQuery();
                }
            }
        }

        //Articulo tienda
        public int save_articulo_tienda(string codigo, int idTienda)
        {
            using (SqlConnection connection = new SqlConnection(cadena_conexion))
            {
                connection.Open();
                using (SqlCommand command = new SqlCommand())
                {
                    command.Connection = connection;
                    command.CommandText = "INSERT INTO [Articulo_Tienda] ([codigo_articulo], [id_tienda]) " +
                        "Values(@codigo_articulo, @id_tienda)";
                    command.Parameters.AddWithValue("@codigo_articulo", codigo);
                    command.Parameters.AddWithValue("@id_tienda", idTienda);

                    return command.ExecuteNonQuery();
                }
            }
        }

        public List<ArticuloVentaDto> articulosVenta(int idcliente)
        {
            string sql = @$"SELECT [codigo]
                  ,[descripcion]
                  ,[precio]
                  ,[imagen]
                  ,[stock]
	              ,t.sucursal
				  ,isnull(c.cantidad, 0)
              FROM dbo.Articulo a
              inner Join dbo.Articulo_Tienda ta 
  
              on a.codigo = ta.codigo_articulo
              inner join  dbo.Tienda t
              on t.id = ta.id_tienda
			  left join dbo.Cliente_Articulo c
			  on c.codigo_articulo = a.codigo
			  and c.id_cliente = @idcliente
            ";
            List<ArticuloVentaDto> articulos = new List<ArticuloVentaDto>();
            using (SqlConnection connection = new SqlConnection(cadena_conexion))
            {
                connection.Open();
                using (SqlCommand command = new SqlCommand())
                {
                    command.Parameters.AddWithValue("@idcliente", idcliente);
                    command.Connection = connection;
                    command.CommandText = sql;

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            articulos.Add(new ArticuloVentaDto()
                            {
                                codigo = reader.GetString(0),
                                descripcion = reader.GetString(1),
                                precio = reader.GetDecimal(2),
                                imagen = reader.GetString(3),
                                stock = reader.GetDouble(4),
                                tienda = reader.GetString(5),
                                apartados = reader.GetInt32(6),

                            });
                        }
                        return articulos;
                    }
                }
            }
        }
    }
}
