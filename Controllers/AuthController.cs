using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using PrevidenciaPrivada.Data;
using PrevidenciaPrivada.Models;

namespace PrevidenciaPrivada.Controllers
{
    public class AuthController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AuthController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Auth/Login
        public IActionResult Login(string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            return View();
        }

        // POST: Auth/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // Verificar se é admin ou cliente
            bool isAdmin = model.Usuario.StartsWith("adm", StringComparison.OrdinalIgnoreCase);

            if (isAdmin)
            {
                var admin = await _context.Administradores
                    .FirstOrDefaultAsync(a => a.Usuario == model.Usuario && a.Ativo);

                if (admin != null && BCrypt.Net.BCrypt.Verify(model.Senha, admin.SenhaHash))
                {
                    await SignInUser(admin.Id.ToString(), admin.NomeCompleto, admin.Usuario, "Administrador");
                    return RedirectToAction("Dashboard", "Admin");
                }
            }
            else
            {
                var cliente = await _context.ClienteUsuarios
                    .FirstOrDefaultAsync(c => c.Usuario == model.Usuario && c.Ativo);

                if (cliente != null && BCrypt.Net.BCrypt.Verify(model.Senha, cliente.SenhaHash))
                {
                    await SignInUser(cliente.Id.ToString(), cliente.NomeCompleto, cliente.Usuario, "Cliente");
                    return RedirectToAction("Dashboard", "Cliente");
                }
            }

            ModelState.AddModelError(string.Empty, "Usuário ou senha inválidos");
            return View(model);
        }

        // GET: Auth/RegistroCliente
        public IActionResult RegistroCliente()
        {
            return View();
        }

        // POST: Auth/RegistroCliente
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RegistroCliente(RegistroClienteViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // Verificar se usuário já existe
            if (await _context.ClienteUsuarios.AnyAsync(c => c.Usuario == model.Usuario))
            {
                ModelState.AddModelError("Usuario", "Nome de usuário já existe");
                return View(model);
            }

            if (await _context.ClienteUsuarios.AnyAsync(c => c.Email == model.Email))
            {
                ModelState.AddModelError("Email", "Email já cadastrado");
                return View(model);
            }

            var clienteUsuario = new ClienteUsuario
            {
                Usuario = model.Usuario,
                SenhaHash = BCrypt.Net.BCrypt.HashPassword(model.Senha),
                NomeCompleto = model.NomeCompleto,
                Email = model.Email,
                CPF = model.CPF,
                DataCriacao = DateTime.Now,
                Ativo = true
            };

            _context.ClienteUsuarios.Add(clienteUsuario);
            await _context.SaveChangesAsync();

            TempData["Sucesso"] = "Cadastro realizado com sucesso! Faça login para continuar.";
            return RedirectToAction(nameof(Login));
        }

        // GET: Auth/RegistroAdmin
        public IActionResult RegistroAdmin()
        {
            return View();
        }

        // POST: Auth/RegistroAdmin
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RegistroAdmin(RegistroAdminViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // Verificar se usuário já existe
            if (await _context.Administradores.AnyAsync(a => a.Usuario == model.Usuario))
            {
                ModelState.AddModelError("Usuario", "Nome de usuário já existe");
                return View(model);
            }

            if (await _context.Administradores.AnyAsync(a => a.Email == model.Email))
            {
                ModelState.AddModelError("Email", "Email já cadastrado");
                return View(model);
            }

            var admin = new Administrador
            {
                Usuario = model.Usuario,
                SenhaHash = BCrypt.Net.BCrypt.HashPassword(model.Senha),
                NomeCompleto = model.NomeCompleto,
                Email = model.Email,
                DataCriacao = DateTime.Now,
                Ativo = true
            };

            _context.Administradores.Add(admin);
            await _context.SaveChangesAsync();

            TempData["Sucesso"] = "Administrador cadastrado com sucesso! Faça login para continuar.";
            return RedirectToAction(nameof(Login));
        }

        // POST: Auth/Logout
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Index", "Home");
        }

        // GET: Auth/AccessDenied
        public IActionResult AccessDenied()
        {
            return View();
        }

        // GET: Auth/EscolherTipo
        public IActionResult EscolherTipo()
        {
            return View();
        }

        // Método auxiliar para fazer login
        private async Task SignInUser(string userId, string nomeCompleto, string usuario, string role)
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, userId),
                new Claim(ClaimTypes.Name, nomeCompleto),
                new Claim("Usuario", usuario),
                new Claim(ClaimTypes.Role, role)
            };

            var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var authProperties = new AuthenticationProperties
            {
                IsPersistent = true,
                ExpiresUtc = DateTimeOffset.UtcNow.AddHours(8)
            };

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(claimsIdentity),
                authProperties);
        }
    }
}
