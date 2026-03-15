using Microsoft.AspNetCore.Mvc;

namespace Exemplo01.Controllers
{
    public class HomeController1 : Controller
    {
        public IActionResult Index()
        {
            int y = -10;
            int x = 2;
            int z = y - x;

            int xx = -10 - 20 * 10;
            //Neste caso o C# já conhece a regra de precedência dos operadores arítméticos 
            //No entanto, se eu desejar manipular a ordem das operações, podemos usar ()
            

            return View();
        }
    }
}
