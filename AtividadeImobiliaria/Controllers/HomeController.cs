using System.Diagnostics;
using AtividadeImobiliaria.Models;
using Catalogo;
using Microsoft.AspNetCore.Mvc;

namespace AtividadeImobiliaria.Controllers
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

        public IActionResult Imoveis()
        {
            List<Imovel> catalogo = new List<Imovel>
        {
                new Casa { Id = 1, Titulo = "Casa de Alvenaria", Endereco = "Rua A, 100", Valor = 1500, Negocio = TipoNegocio.Aluguel, TemQuintal = true },
                new Apartamento { Id = 2, Titulo = "Apartamento Central", Endereco = "Av. B, 202", Valor = 350000, Negocio = TipoNegocio.Venda, Andar = 5, ValorCondominio = 400 },
                new Casa { Id = 3, Titulo = "Sobrado Luxo", Endereco = "Rua C, 50", Valor = 800000, Negocio = TipoNegocio.Venda, TemQuintal = true },
                new Apartamento { Id = 4, Titulo = "Studio Moderno", Endereco = "Rua D, 10", Valor = 1200, Negocio = TipoNegocio.Aluguel, Andar = 12, ValorCondominio = 250 },
                new Casa { Id = 5, Titulo = "Casa de Campo", Endereco = "Estrada E, s/n", Valor = 2500, Negocio = TipoNegocio.Aluguel, TemQuintal = false }
        };
            return View(catalogo);
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
