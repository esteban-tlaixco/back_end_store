using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using store_net.Entities;

namespace store_net.Data
{
    public class UsuarioDao : IUsuarioDao
    {
        private readonly IConfiguration configuration;
        string cadena_conexion;
        public UsuarioDao(IConfiguration configuration) {
            this.configuration = configuration;
            cadena_conexion = configuration.GetConnectionString("DefaultConnection");
        }

        public Usuario findUser(string username, string password)
        {
            Usuario usuario = new Usuario();
            using (SqlConnection connection = new SqlConnection(cadena_conexion))
            {
                connection.Open();
                using(SqlCommand command = new SqlCommand())
                {
                    command.Connection = connection;
                    command.CommandText = @"SELECT [id]
                          ,[nombre]
                          ,[apellidos]
                          ,[direccion]
                          ,[username]
                          ,[contrasenia]
                          ,[activo]
                      FROM [store_net].[dbo].[Usuario]
                      Where [username] = @username
                    ";
                    command.Parameters.AddWithValue("@username", username);
                    //command.Parameters.AddWithValue("@contrasenia", password);
                    using (SqlDataReader reader = command.ExecuteReader()) {
                        while (reader.Read()) {
                            usuario.id = reader.GetInt32(0);
                            usuario.nombre = reader.GetString(1);
                            usuario.apellidos = reader.GetString(2);
                            usuario.direccion = reader.GetString(3);
                            usuario.username = reader.GetString(4);
                            usuario.contrasenia = reader.GetString(5);
                            usuario.activo = reader.GetBoolean(6);

                        }
                    }
                }
            }
            return usuario;
        }
    }
}
