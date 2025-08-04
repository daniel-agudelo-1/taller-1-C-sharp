using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ejercicio16
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //variaboes
            double recaudo, comision;

            Console.WriteLine("ingrese el valor recaudado en el dia: ");
            recaudo = Convert.ToDouble(Console.ReadLine());

            comision = recaudo * 0.19;

            Console.WriteLine("el consductor tiene derecho a un 19% de comision que equivale a: " + comision + " $");
        }
    }
}
