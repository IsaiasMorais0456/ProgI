using System.Diagnostics;
using Flores.Models;
using Microsoft.AspNetCore.Mvc;

namespace Floweres.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        public IActionResult Flower()
        {
            var lista = new List<Flower>()
            {
                new Flower("Rosa", "Rosa x hybrida", 15.00, "Vermelha", IntensidadeAroma.Intensa, "Média"),
                new Flower("Girassol", "Helianthus annuus", 20.00, "Amarelo", IntensidadeAroma.Suave, "Grande"),
                new Flower("Orquídea", "Phalaenopsis", 80.00, "Roxa", IntensidadeAroma.Inodora, "Média"),
                new Flower("Lírio", "Lilium longiFlowerum", 120.00, "Branco", IntensidadeAroma.Intensa, "Grande"),
                new Flower("Tulipa", "Tulipa gesneriana", 60.00, "Variadas", IntensidadeAroma.Suave, "Pequena"),
                new Flower("Lavanda", "Lavandula", 35.00, "Alfazema", IntensidadeAroma.Relaxante, "Pequena"),
                new Flower("Hortênsia", "Hydrangea macrophylla", 55.00, "Azul", IntensidadeAroma.Suave, "Grande"),
                new Flower("Gérbera", "Gerbera jamesonii", 12.00, "Laranja", IntensidadeAroma.Inodora, "Média"),
                new Flower("Antúrio", "Anthurium", 45.00, "Vermelho", IntensidadeAroma.Inodora, "Média"),
                new Flower("Copo de Leite", "Zantedeschia aethiopica", 30.00, "Branco", IntensidadeAroma.Suave, "Média")
            };
            return View(lista);
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
