using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ejercicio8
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //variables

            double capital, interes, total;

            Console.WriteLine("ingrese el capital a invertir: ");
            capital = Convert.ToDouble(Console.ReadLine());

            interes = capital * 0.02;
            total = capital + interes;

            Console.WriteLine("el interes ganado en un mes es de " + interes + " $");
            Console.WriteLine("Total dinero acuminado en un mes: " + total + " $");

        }
    }
}
