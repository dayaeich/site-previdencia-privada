using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using PrevidenciaPrivada.Data;

namespace PrevidenciaPrivada.Controllers
{
    [Authorize(Roles = "Administrador")]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AdminController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Admin/Dashboard
        public async Task<IActionResult> Dashboard()
        {
            var totalClientes = await _context.Clientes.CountAsync();
            var totalClientesUsuarios = await _context.ClienteUsuarios.CountAsync();
            var totalContribuicoes = await _context.Clientes.SumAsync(c => c.ValorContribuicao);
            var clientesRecentes = await _context.Clientes
                .OrderByDescending(c => c.DataCadastro)
                .Take(10)
                .ToListAsync();

            ViewBag.TotalClientes = totalClientes;
            ViewBag.TotalClientesUsuarios = totalClientesUsuarios;
            ViewBag.TotalContribuicoes = totalContribuicoes;
            ViewBag.ClientesRecentes = clientesRecentes;

            return View();
        }

        // GET: Admin/Clientes
        public async Task<IActionResult> Clientes()
        {
            var clientes = await _context.Clientes
                .OrderByDescending(c => c.DataCadastro)
                .ToListAsync();
            return View(clientes);
        }

        // GET: Admin/ClientesUsuarios
        public async Task<IActionResult> ClientesUsuarios()
        {
            var clientesUsuarios = await _context.ClienteUsuarios
                .Include(c => c.Cliente)
                .OrderByDescending(c => c.DataCriacao)
                .ToListAsync();
            return View(clientesUsuarios);
        }

        // GET: Admin/Administradores
        public async Task<IActionResult> Administradores()
        {
            var admins = await _context.Administradores
                .OrderByDescending(a => a.DataCriacao)
                .ToListAsync();
            return View(admins);
        }

        // POST: Admin/AprovarCliente
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AprovarCliente(int id)
        {
            var cliente = await _context.Clientes.FindAsync(id);
            if (cliente != null)
            {
                cliente.StatusCadastro = "Aprovado";
                await _context.SaveChangesAsync();
                TempData["Sucesso"] = "Cadastro aprovado com sucesso!";
            }
            return RedirectToAction(nameof(Clientes));
        }

        // POST: Admin/RejeitarCliente
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RejeitarCliente(int id)
        {
            var cliente = await _context.Clientes.FindAsync(id);
            if (cliente != null)
            {
                cliente.StatusCadastro = "Rejeitado";
                await _context.SaveChangesAsync();
                TempData["Sucesso"] = "Cadastro rejeitado.";
            }
            return RedirectToAction(nameof(Clientes));
        }
    }
}
