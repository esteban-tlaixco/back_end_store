
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using store_net.Entities;
using System;
using System.Collections.Generic;

namespace store_net.Data
{
    public class TiendaDao : ITiendaDao
    {
        private readonly IConfiguration configuration;
        public string cadena_conexion;
        public TiendaDao(IConfiguration configuration)
        {
            this.configuration = configuration;
            cadena_conexion = configuration.GetConnectionString("DefaultConnection");
        }

        public List<Tienda> all()
        {
            using (SqlConnection connection = new SqlConnection(cadena_conexion))
            {
                connection.Open();
                using (SqlCommand command = new SqlCommand(@"SELECT [id]
                      ,[sucursal]
                      ,ISNULL([direccion], '')
                      FROM [store_net].[dbo].[Tienda]", connection)) {
                    using (SqlDataReader reader = command.ExecuteReader()) { 
                        List<Tienda> tiendas = new List<Tienda>();
                        while (reader.Read())
                        {
                            tiendas.Add(new Tienda()
                            {
                                id = reader.GetInt32(0),
                                sucursal = reader.GetString(1),
                                direccion = reader.GetString(2)
                            });
                        }
                        return tiendas;
                    }
                }


            }
        }

        public List<Tienda> findById(int id)
        {
            using (SqlConnection connection = new SqlConnection(cadena_conexion))
            {
                connection.Open();
                using (SqlCommand command = new SqlCommand(@"SELECT [id]
                  ,ISNULL([sucursal], '')
                  ,ISNULL([direccion], '')
                  FROM [store_net].[dbo].[Tienda] Where id = @id", connection))
                {
                    command.Parameters.AddWithValue("@id", id);
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        List<Tienda> tiendas = new List<Tienda>();
                        while (reader.Read())
                        {
                            tiendas.Add(new Tienda()
                            {
                                id = reader.GetInt32(0),
                                sucursal = reader.GetString(1),
                                direccion = reader.GetString(2)
                            });
                        }
                        return tiendas;
                    }
                }


            }
        }

        public int save(Tienda request)
        {
            using (SqlConnection connection = new SqlConnection(cadena_conexion))
            {
                connection.Open();
                using (SqlCommand command = new SqlCommand("Insert into Tienda(sucursal,direccion) Values (@sucursal,@direccion)", connection))
                {
                    command.Parameters.AddWithValue("@sucursal", request.sucursal);
                    command.Parameters.AddWithValue("@direccion", request.direccion);

                    return command.ExecuteNonQuery();
                }
            }
        }

        public int update(Tienda request)
        {
            using (SqlConnection connection = new SqlConnection(cadena_conexion))
            {
                connection.Open();

                using (SqlCommand command = new SqlCommand(@$"
                    Update Tienda set sucursal =@sucursal, direccion = @direccion Where Id = @id
                    ", connection))
                {
                    command.Parameters.AddWithValue("@sucursal", request.sucursal);
                    command.Parameters.AddWithValue("@direccion", request.direccion);
                    command.Parameters.AddWithValue("@id", request.id);

                    return command.ExecuteNonQuery();
                }
            }
        }

        public int delete(int id)
        {
            using (SqlConnection connection = new SqlConnection(cadena_conexion))
            {
                connection.Open();
                using (SqlCommand command = new SqlCommand(@"delete Tienda Where id = @id", connection))
                {
                    command.Parameters.AddWithValue("@id", id);
                    return command.ExecuteNonQuery();
                }


            }
        }
    }
}
