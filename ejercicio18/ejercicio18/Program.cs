using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ejercicio18
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //variables
            decimal matricula, cuota40, cuota25, cuota20, cuota15;

            Console.WriteLine("ingrese el valor de la matricula:");
            matricula = Convert.ToDecimal(Console.ReadLine());

            cuota40 = matricula * 0.40m;
            cuota25 = matricula * 0.25m;
            cuota20 = matricula * 0.20m;
            cuota15 = matricula * 0.15m;

            Console.WriteLine("El valor de la cuota 1 es de  " + cuota40+ " $"+" la cual equivale a un 40 % de la matricula.");

            Console.WriteLine("El valor de la cuota 2 es de: " +cuota25+ " $" + " la cual equivale a un 25 % de la matricula.");

            Console.WriteLine("El valor de la couta 3 es de: " +cuota20+ " $" + " la cual equivale a un 20 % de la matricula.");

            Console.WriteLine("El valor de la couta 4 es de  " +cuota15+ " $" + " la cual equivale a un 15 % de la matricula.");
        }
    }
}
