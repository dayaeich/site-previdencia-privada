using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using PrevidenciaPrivada.Data;
using PrevidenciaPrivada.Models;
using System.Security.Claims;

namespace PrevidenciaPrivada.Controllers
{
    [Authorize(Roles = "Cliente")]
    public class ClienteController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ClienteController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Cliente/Dashboard
        public async Task<IActionResult> Dashboard()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var clienteUsuario = await _context.ClienteUsuarios
                .Include(c => c.Cliente)
                .FirstOrDefaultAsync(c => c.Id.ToString() == userId);

            return View(clienteUsuario);
        }

        // GET: Cliente/CadastrarPlano
        public IActionResult CadastrarPlano()
        {
            return View();
        }

        // POST: Cliente/CadastrarPlano
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CadastrarPlano(Cliente cliente)
        {
            if (!ModelState.IsValid)
            {
                return View(cliente);
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var clienteUsuario = await _context.ClienteUsuarios
                .FirstOrDefaultAsync(c => c.Id.ToString() == userId);

            if (clienteUsuario != null && clienteUsuario.ClienteId == null)
            {
                _context.Clientes.Add(cliente);
                await _context.SaveChangesAsync();

                clienteUsuario.ClienteId = cliente.Id;
                await _context.SaveChangesAsync();

                TempData["Sucesso"] = "Plano cadastrado com sucesso!";
                return RedirectToAction(nameof(Dashboard));
            }

            TempData["Erro"] = "Você já possui um plano cadastrado.";
            return RedirectToAction(nameof(Dashboard));
        }

        // GET: Cliente/MeuPlano
        public async Task<IActionResult> MeuPlano()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var clienteUsuario = await _context.ClienteUsuarios
                .Include(c => c.Cliente)
                .FirstOrDefaultAsync(c => c.Id.ToString() == userId);

            if (clienteUsuario?.Cliente == null)
            {
                TempData["Info"] = "Você ainda não possui um plano cadastrado.";
                return RedirectToAction(nameof(CadastrarPlano));
            }

            return View(clienteUsuario.Cliente);
        }

        // GET: Cliente/Perfil
        public async Task<IActionResult> Perfil()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var clienteUsuario = await _context.ClienteUsuarios
                .FirstOrDefaultAsync(c => c.Id.ToString() == userId);

            return View(clienteUsuario);
        }
    }
}
