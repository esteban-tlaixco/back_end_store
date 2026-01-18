using BCrypt.Net;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using store_net.Business;
using store_net.Entities;
using store_net.Entities.dtos;
using store_net.Utils;
using System.Linq;

namespace store_net.Controllers
{
    [Route("api/security")]
    [ApiController]
    public class SecurityController : ControllerBase
    {
        private readonly IClienteService clienteService;
        private readonly IUsuarioService usuarioService;
        public SecurityController(IClienteService clienteService, IUsuarioService usuarioService, IConfiguration configuration) { 
            this.clienteService = clienteService;
            this.usuarioService = usuarioService;
        }

        [HttpPost("login")]
        public LoginResponse login(LoginRequest request)
        {
            LoginResponse loginResponse = new LoginResponse();

            try
            {
                //Buscamos datos del cliente
                Cliente cliente = clienteService.all().Where(c => c.usuario.Equals(request.username)).FirstOrDefault();
                if (cliente != null)
                {
                    if(BCrypt.Net.BCrypt.Verify(request.password, cliente.contrasenia))
                    {
                        loginResponse.success = true;
                        loginResponse.id = cliente.id;
                        loginResponse.rol = "CLIENTE";
                        return loginResponse;
                    }
                    else
                    {
                        loginResponse.success = false;
                        loginResponse.rol = "Contraseña no valida";
                        return loginResponse;
                    }
                }
                else
                {
                    loginResponse.success = false;
                    loginResponse.message = "Cliente no encontrado";
                }
            }
            catch (System.Exception e)
            {

                loginResponse.message = e.Message;
                loginResponse.success = false;
            }

            try
            {
                Usuario usuario = usuarioService.findUser(request.username, request.password);
                if (usuario != null) {
                    if(BCrypt.Net.BCrypt.Verify(request.password, usuario.contrasenia))
                    {
                        loginResponse.success = true;
                        loginResponse.rol = "ADMIN";
                        loginResponse.id = usuario.id;
                        return loginResponse;
                    }
                    else
                    {
                        loginResponse.success = false;
                        loginResponse.message = "Contraseña incorrecta";
                        return loginResponse;
                    }
                }
                else
                {
                    loginResponse.success = false;
                    loginResponse.message = "Usuario no encontrado";
                }
            }
            catch (System.Exception e)
            {
                loginResponse.message = e.Message;
                loginResponse.success = false;
            }
            return loginResponse;
        }
    }
}
