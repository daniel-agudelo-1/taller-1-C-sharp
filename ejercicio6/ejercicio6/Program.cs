using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ejercicio6
{
    internal class Program
    {
        static void Main(string[] args)
        {

            //varaibles 
            double compra, iva, descuento, total;

            Console.WriteLine("favor ingrese el valor de la compra: ");
            compra = Convert.ToDouble(Console.ReadLine());

            descuento = compra * 0.10;
            iva = (compra * 0.19);

            total = (compra - descuento) + iva;

            Console.WriteLine("EL valor del iva es de: " + iva + " $");
            Console.WriteLine("Total descuento: " + descuento + " $");
            Console.WriteLine("total a pagar: " + total + " $");


        }
    }
}
