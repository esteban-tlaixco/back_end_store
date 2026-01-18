using store_net.Entities;

namespace store_net.Business
{
    public interface IUsuarioService
    {
        public Usuario findUser(string username, string password);
    }
}
