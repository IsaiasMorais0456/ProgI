using System.Diagnostics;
using System.Globalization;
using Microsoft.AspNetCore.Mvc;
using Recursividade.Models;

namespace Recursividade.Controllers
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


        public double Factorial(int number)
        {
            if(number == 0)
                return 1;
            
            double factorial = 1;
            for(int i = number; i >= 1; i--)
            {
                factorial *= i;
            }
            return factorial;
            
        }

        public double RecursiveFactorial(int number)
        {
            if(number == 0)
                return 1;
            
            return number * RecursiveFactorial(number - 1);
        }

        public string NaturalNumbersRecursion(int n, int count)
        {
            string ret = string.Empty;

            if (count <= 1) return $" {n}";
            ret += $" {n} ";
            count--;

            ret += NaturalNumbersRecursion(n + 1, count);
            return ret;
        }

        [HttpGet]
        public string PrintNaturalRecursion(int count = 10)
        {
            return NaturalNumbersRecursion(1, count);
        }

        [HttpGet]
        public string Natural(int n, int count = 10)
        {
            string ret = string.Empty;
            for(int i = 1; i <= count; i++)
            {
                ret += $" {i} ";
            }
            return ret;
        }

        public string PrintNatural(int count = 10)
        {
            return Natural(1, count);
        }


        public string Fibonacci(int a = 1, int count = 10)
        {
            string ret = string.Empty;

            int b = 0;
            
            for (int i = 1; i <= count; i++)
            {
                int temp = b;
                b = a;
                a = a + temp;
                ret += $" {a} ";
            }

            return ret;
        }

        [HttpGet]
        public string PrintFibonacci(int count = 10)
        {
            return Fibonacci(1, count);
        }

        public string FibonacciRecursion(int a = 1, int b = 0, int count = 10)
        {
            string ret = string.Empty;
            if (count <= 0) return ret;
            int temp = b;
            b = a;
            a = a + temp;
            ret += $" {a} ";
            count--;
            ret += FibonacciRecursion(a, b, count);
            return ret;
        }

        [HttpGet]
        public string PrintFibonacciRecursion(int count = 10)
        {
            return FibonacciRecursion(1, 0, count);
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
