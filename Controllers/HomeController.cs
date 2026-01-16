using Microsoft.AspNetCore.Mvc;
using PrevidenciaPrivada.Data;
using PrevidenciaPrivada.Models;

namespace PrevidenciaPrivada.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Cadastro()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cadastro(Cliente cliente)
        {
            if (ModelState.IsValid)
            {
                cliente.StatusCadastro = "Pendente"; // Aguardando aprovação do admin
                _context.Clientes.Add(cliente);
                await _context.SaveChangesAsync();
                TempData["Sucesso"] = "Cadastro realizado com sucesso! Seu cadastro está em análise e em breve entraremos em contato.";
                return RedirectToAction(nameof(Sucesso));
            }
            return View(cliente);
        }

        public IActionResult Sucesso()
        {
            return View();
        }

        public IActionResult Planos()
        {
            return View();
        }

        public IActionResult Sobre()
        {
            return View();
        }

        public IActionResult Contato()
        {
            return View();
        }
    }
}
