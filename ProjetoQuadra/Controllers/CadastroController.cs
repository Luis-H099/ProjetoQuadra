using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using ProjetoQuadra.Data.Repositorio.Interfaces;
using ProjetoQuadra.Models;
using System.Security.Claims;

namespace ProjetoQuadra.Controllers
{
    public class CadastroController : Controller
    {
        private readonly IUsuariosRepositorio _usuariosRepositorio;

        public CadastroController(IUsuariosRepositorio usuariosRepositorio)
        {
            _usuariosRepositorio = usuariosRepositorio;
        }
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult Login()
        {             
            return View(); 
        }
        public IActionResult Cadastrar()
        {
            return View();
        }
        public IActionResult ValidarUsuario(Usuarios usuarios)
        {
            try
            {
                var retorno = _usuariosRepositorio.ValidarUsuario(usuarios);

                if (retorno != null)
                {
                    var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, retorno.id_usuario.ToString()),
                new Claim(ClaimTypes.Name, retorno.nome), 
            };

                    var claimsIdentity = new ClaimsIdentity(
                        claims,
                        CookieAuthenticationDefaults.AuthenticationScheme);

                    var authProperties = new AuthenticationProperties
                    {
                        IsPersistent = true,
                        ExpiresUtc = DateTimeOffset.UtcNow.AddHours(1)
                    };
                    HttpContext.SignInAsync(
                        CookieAuthenticationDefaults.AuthenticationScheme,
                        new ClaimsPrincipal(claimsIdentity),
                        authProperties).Wait(); 

                    return RedirectToAction("Index", "Home");
                }
                else
                {
                    TempData["MsgErro"] = "Usuário ou senha incorretos!!! Tente novamente...";
                }
            }
            catch (Exception)
            {
                TempData["MsgErro"] = "Erro ao buscar dados do usuário";
            }

            return View("Index");
        }
        public IActionResult CadastrarUsuario(Usuarios usuarios)
        {
            try
            {
                _usuariosRepositorio.CadastrarUsuario(usuarios);
                TempData["MsgSucesso"] = "Usuário cadastrado com sucesso!";
                return RedirectToAction("Index", "Cadastro");
            }
            catch (Exception)
            {
                TempData["MsgErro"] = "Erro ao cadastrar usuário. Tente novamente...";
            }
            return RedirectToAction("Index");
        }
    }
}
