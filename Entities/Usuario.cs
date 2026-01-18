using System;

namespace store_net.Entities
{
    public class Usuario
    {
        public int id { get; set; }
        public string nombre { get; set; }
        public string apellidos { get; set; }
        public string direccion { get; set; }
        public string username { get; set; }
        public string contrasenia { get; set; }
        public bool activo { get; set; }

    }
}
