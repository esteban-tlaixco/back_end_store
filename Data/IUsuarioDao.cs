using store_net.Entities;

namespace store_net.Data
{
    public interface IUsuarioDao
    {
        public Usuario findUser(string username, string password);
    }
}
