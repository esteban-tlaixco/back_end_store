using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using store_net.Entities;
using System.Collections.Generic;

namespace store_net.Data
{
    public class ClienteDao : IClienteDao
    {
        private readonly IConfiguration configuration;
        private string cadena_conexion;
        public ClienteDao(IConfiguration configuration)
        {
            this.configuration = configuration;
            cadena_conexion = configuration.GetConnectionString("DefaultConnection");
        }

        public List<Cliente> all()
        {
            List < Cliente > clientes = new List<Cliente> ();   
            using (SqlConnection connection = new SqlConnection(cadena_conexion))
            {
                connection.Open();
                using (SqlCommand command = connection.CreateCommand()) { 
                    command.Connection = connection;
                    command.CommandText = "SELECT id,nombre,apellidos,direccion, usuario, contrasenia FROM [dbo].[Cliente]";
                    using (SqlDataReader reader = command.ExecuteReader()) {
                        while (reader.Read()) {
                            clientes.Add(new Cliente()
                            {
                                id = reader.GetInt32(0),
                                nombre = reader.GetString(1),
                                apellidos = reader.GetString(2),
                                direccion = reader.GetString(3),
                                usuario = reader.GetString(4),
                                contrasenia = reader.GetString(5),
                            });
                        }
                        return clientes;
                    }
                }
            }
        }

        public int delete(int id)
        {
            using (SqlConnection connection = new SqlConnection(cadena_conexion))
            {
                connection.Open();
                using (SqlCommand cmd = new SqlCommand())
                {
                    cmd.Connection = connection;
                    cmd.CommandText = "Delete [dbo].[Cliente] Where Id = @id";
                    cmd.Parameters.AddWithValue("@id", id);
                    return cmd.ExecuteNonQuery();
                }
            }
        }

        public List<Cliente> findById(int id)
        {
            List<Cliente> clientes = new List<Cliente>();
            using (SqlConnection connection = new SqlConnection(cadena_conexion))
            {
                connection.Open();
                using (SqlCommand command = connection.CreateCommand())
                {
                    command.Connection = connection;
                    command.CommandText = "SELECT id,nombre,apellidos,direccion, usuario FROM [dbo].[Cliente] Where Id = @id";
                    command.Parameters.AddWithValue("@id", id);
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            clientes.Add(new Cliente()
                            {
                                id = reader.GetInt32(0),
                                nombre = reader.GetString(1),
                                apellidos = reader.GetString(2),
                                direccion = reader.GetString(3),
                                usuario = reader.GetString(4),
                            });
                        }
                        return clientes;
                    }
                }
            }
        }

        public int save(Cliente request)
        {
            using (SqlConnection connection = new SqlConnection(cadena_conexion))
            {
                connection.Open();
                using (SqlCommand command = new SqlCommand())
                {
                    command.Connection = connection;
                    command.CommandText = "INSERT INTO [dbo].[Cliente] ([nombre],[apellidos],[direccion], [usuario], [contrasenia]) " +
                        "Values(@nombre, @apellidos, @direccion, @usuario, @contrasenia)";
                    command.Parameters.AddWithValue("@nombre", request.nombre);
                    command.Parameters.AddWithValue("@apellidos", request.apellidos);
                    command.Parameters.AddWithValue("@direccion", request.direccion);
                    command.Parameters.AddWithValue("@usuario", request.usuario);
                    command.Parameters.AddWithValue("@contrasenia", request.contrasenia);

                    return command.ExecuteNonQuery();
                }
            }
        }

        public int update(Cliente request)
        {
            using (SqlConnection connection = new SqlConnection(cadena_conexion))
            {
                connection.Open();
                using (SqlCommand command = new SqlCommand())
                {
                    command.Connection = connection;
                    command.CommandText = "Update [dbo].[Cliente] " +
                        "set nombre = @nombre," +
                        " apellidos = @apellidos, direccion=@direccion," +
                        " usuario = @usuario, contrasenia = @contrasenia" +
                        " Where id = @id";
                    command.Parameters.AddWithValue("@nombre", request.nombre);
                    command.Parameters.AddWithValue("@apellidos", request.apellidos);
                    command.Parameters.AddWithValue("@direccion", request.direccion);
                    command.Parameters.AddWithValue("@id", request.id);
                    command.Parameters.AddWithValue("@usuario", request.usuario);
                    command.Parameters.AddWithValue("@contrasenia", request.contrasenia);

                    return command.ExecuteNonQuery();
                }
            }
        }
    }
}
