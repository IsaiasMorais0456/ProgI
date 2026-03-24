using System.Diagnostics;
using System.Runtime.CompilerServices;
using Exemplo01.Models;
using System.Linq; 
using Microsoft.AspNetCore.Mvc;
using SaleOrder;

namespace Exemplo01.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            SaleOrder.Customer C1 = new SaleOrder.Customer();
            C1.id = 1;
            C1.name = "Frodo";
            C1.Birthdate = new DateTime(2005, 11, 11);

            Console.WriteLine(C1.ToString());

            Console.WriteLine(SaleOrder.Customer.InstanceCount);

            SaleOrder.Customer c2 = new SaleOrder.Customer()
            {
                id = 2,
                name = "João",
                Birthdate = new DateTime(1624,1,2)
            };

            Console.WriteLine(c2.ToString());
            
            return View();
        }

        [HttpGet]
        public IActionResult Variables()
        {
            string retorno = string.Empty;

            //escrita implícita
            int userCount = 10;

            //Tipo de anotação
            int totalUsers;
            totalUsers = 20;

            //Constante
            const int interestRate = 5;

            retorno += $"Contagem de usuários: {userCount}\n";
            retorno += $"Total de usuários: {totalUsers}\n";
            retorno += $"Taxa de juros: {interestRate}%\n";

            return View("Variables", retorno);
        }

        [HttpGet]
        public IActionResult Isaias()
        {
            string retorno = string.Empty;

            string name = "Isaias Morais";
            int idade = 20;
            string cidade = "Videira";
            string cor = "Verde";
            string email = "xaolinmatadordeporco@yahoo.com";
            string pais = "Bostil"; 
            

            retorno += $"Nome: {name}\n";
            retorno += $"Idade: {idade}\n";
            retorno += $"Cidade: {cidade}\n";
            retorno += $"Cor: {cor}\n";
            retorno += $"Email: {email}\n";
            retorno += $"País: {pais}\n";


            return View("Isaias", retorno);
        }

        public IActionResult Imobiliaria()
        {

            return View();
        }
        [HttpGet]
        public async Task<IActionResult> Numbers()
        {
            string retorno = string.Empty;

            retorno += $"Valor máximo para int: {int.MaxValue}<br/>";
            retorno += $"Valor mínimo para int: {int.MinValue}<br/>";
            retorno += $"Valor máximo para double: {double.MaxValue}<br/>";
            retorno += $"Valor mínimo para double: {double.MinValue}<br/>";
            retorno += $"Valor máximo para decimal: {decimal.MaxValue}<br/>";
            retorno += $"Valor mínimo para decimal: {decimal.MinValue}<br/>";
            retorno += $"Valor máximo para long: {long.MaxValue}<br/>";
            retorno += $"Valor mínimo para long: {long.MinValue}<br/>";
            retorno += $"Valor máximo para float: {float.MaxValue}<br/>";
            retorno += $"Valor mínimo para float: {float.MinValue}<br/>";
            retorno += $"Valor máximo para short: {short.MaxValue}<br/>";
            retorno += $"Valor mínimo para short: {short.MinValue}<br/>";
            retorno += $"Valor máximo para sbyte: {sbyte.MaxValue}<br/>";
            retorno += $"Valor mínimo para sbyte: {sbyte.MinValue}<br/>";
            retorno += $"Valor máximo para uint: {uint.MaxValue}<br/>";
            retorno += $"Valor mínimo para uint: {uint.MinValue}<br/>";

            return View("Numbers", retorno);
        }

        [HttpGet]

        public async Task<IActionResult> Dictionary()
        {
            Dictionary<int, string> data = [];

            for(int i = 1; i <= 10; i++)
            {
                data.Add(i, $"Valor {i}");
            }

            return View("Dictionary", data);

        }

        [HttpGet]
        public IActionResult NotasAlunos()
        {
            var notas = new Dictionary<string, double>
            {
                ["Isaias"] = 6.7,
                ["Kaue"] = 5,
                ["Marcos"] = 7,
                ["Joao"] = 7.5
            };

            ViewBag.Media = notas.Values.Average();
            ViewBag.Maior = notas.Values.Max();
            ViewBag.Menor = notas.Values.Min();

            // Verifica aprovação por aluno (>= 7.0)
            var aprovados = new Dictionary<string, bool>();
            var reprovados = new Dictionary<string, bool>();
            var recuperacao = new Dictionary<string, bool>();

            foreach (var kvp in notas)
            {
                aprovados.Add(kvp.Key, kvp.Value >= 7.0);
                reprovados.Add(kvp.Key, kvp.Value < 7.0);
                recuperacao.Add(kvp.Key, kvp.Value < 5.0);
            }

            ViewBag.Aprovados = aprovados;
            ViewBag.Aprovados = reprovados;
            ViewBag.Aprovados = recuperacao;
            //{ notas.Values.Max()}

            return View(notas);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
