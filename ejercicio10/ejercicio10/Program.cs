using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ejercicio10
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //variables
            double compra, descuento, total;

            Console.WriteLine("ingrese el valor de la compra: ");
            compra = Convert.ToDouble(Console.ReadLine());

            descuento = compra * 0.15;

            total = compra - descuento;

            Console.WriteLine("Total descuento del 15%: " + descuento + " $");
            Console.WriteLine("Total a pagar: " + total + " $");
        }
    }
}
