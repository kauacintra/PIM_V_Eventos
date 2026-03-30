using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using PIM_V_Eventos.Models; // Isso avisa o Controlador onde estão as nossas classes!

namespace PIM_V_Eventos.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        // --- O NOSSO CÓDIGO DE INSCRIÇÃO FICA AQUI ---
        [HttpPost]
        public IActionResult Inscrever(Participante participante)
        {
            // O sistema recebe os dados do formulário e guarda na variável "participante"
            ViewBag.Mensagem = $"Inscrição confirmada com sucesso para: {participante.Nome}!";

            return View("Index");
        }
        // ----------------------------------------------

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
