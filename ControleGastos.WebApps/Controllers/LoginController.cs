using ControleGastos.Infra.Data;
using ControleGastos.Business.Models;
using Microsoft.AspNetCore.Mvc;

namespace ControleGastos.WebApps.Controllers
{
    public class LoginController : Controller
    {
        private readonly AppDbContext _context;

        public LoginController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Cadastrar([FromForm] string? Nome, [FromForm] string? UserName, [FromForm] string? Senha, [FromForm] string? ConfirmarSenha)
        {
            if (string.IsNullOrWhiteSpace(Nome) || string.IsNullOrWhiteSpace(UserName) || 
                string.IsNullOrWhiteSpace(Senha) || string.IsNullOrWhiteSpace(ConfirmarSenha))
            {
                TempData["Error"] = "Todos os campos são obrigatórios";
                return RedirectToAction("Index", "Login");
            }

            if (Senha != ConfirmarSenha)
            {
                TempData["Error"] = "As senhas não coincidem";
                return RedirectToAction("Index", "Login");
            }

            var existe = _context.User.Any(u => u.UserName == UserName);
            if (existe)
            {
                TempData["Error"] = "Usuário já cadastrado";
                return RedirectToAction("Index", "Login");
            }

            try
            {
                var senhaCript = BCrypt.Net.BCrypt.HashPassword(Senha);

                var novoUsuario = new User
                {
                    Nome = Nome,
                    UserName = UserName,
                    SenhaHash = senhaCript,
                    Ativo = true
                };

                _context.User.Add(novoUsuario);
                _context.SaveChanges();

                TempData["Sucesso"] = "Cadastro realizado com sucesso!";

                return RedirectToAction("Index", "Login");
            }
            catch (Exception)
            {
                TempData["Error"] = "Erro ao cadastrar usuário";
                return RedirectToAction("Index", "Login");
            }
        }

        [HttpPost]
        public IActionResult Autenticacao([FromForm] string? UserName, [FromForm] string? Senha)
        {
            if (string.IsNullOrWhiteSpace(UserName) || string.IsNullOrWhiteSpace(Senha))
            {
                TempData["Error"] = "Usuário e senha são obrigatórios";
                return RedirectToAction("Index", "Login");
            }

            try
            {
                var usuario = _context.User.FirstOrDefault(u => u.UserName == UserName);

                if (usuario == null || !BCrypt.Net.BCrypt.Verify(Senha, usuario.SenhaHash))
                {
                    TempData["Error"] = "Usuário ou senha inválidos!";
                    return RedirectToAction("Index", "Login");
                }

                if (!usuario.Ativo)
                {
                    TempData["Error"] = "Usuário inativado!";
                    return RedirectToAction("Index", "Login");
                }

                TempData["Success"] = "Login realizado com sucesso!";
                return RedirectToAction("Index", "DashBoard");
            }
            catch (Exception)
            {
                TempData["Error"] = "Erro ao autenticar usuário";
                return RedirectToAction("Index", "Login");
            }
        }
    }
}