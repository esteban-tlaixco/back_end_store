using store_net.Data;
using store_net.Entities;

namespace store_net.Business
{
    public class UsuarioService : IUsuarioService
    {
        private readonly IUsuarioDao usuarioDao;
        public UsuarioService(IUsuarioDao usuarioDao) {
            this.usuarioDao = usuarioDao;
        }
        public Usuario findUser(string username, string password)
        {
            return usuarioDao.findUser(username, password);
        }
    }
}
