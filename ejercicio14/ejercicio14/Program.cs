using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ejercicio14
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //variables
            double valorArt1, valorArt2, valorArt3, valorArt4, cantidad1, cantidad2, cantidad3, cantidad4, iva, totalCompra, totalPagar, totalArt;

            Console.WriteLine("ingrese el valor de articulo 1");
            valorArt1 = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("ingrese la cantidad de aticulos comprados: ");
            cantidad1 = Convert.ToDouble(Console.ReadLine());

            Console.WriteLine("ingrese el valor de articulo 2");
            valorArt2 = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("ingrese la cantidad de aticulos comprados: ");
            cantidad2 = Convert.ToDouble(Console.ReadLine());

            Console.WriteLine("ingrese el valor de articulo 3");
            valorArt3 = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("ingrese la cantidad de aticulos comprados: ");
            cantidad3 = Convert.ToDouble(Console.ReadLine());

            Console.WriteLine("ingrese el valor de articulo 4");
            valorArt4 = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("ingrese la cantidad de aticulos comprados: ");
            cantidad4 = Convert.ToDouble(Console.ReadLine());

            totalCompra = (valorArt1 * cantidad1) + (valorArt2 * cantidad2) + (valorArt3 * cantidad3) + (valorArt4 * cantidad4);

            totalArt = cantidad1 + cantidad2 + cantidad3 + cantidad4;
            iva = totalCompra * 0.19;

            totalPagar = totalCompra + iva;

            Console.WriteLine("total de articulos comprados es: " + totalArt);
            Console.WriteLine("sub total de es de: " + totalCompra + " $");
            Console.WriteLine("total de iva es: " + iva + " $");
            Console.WriteLine("total a pagar: " + totalPagar + " $");

        }
    }
}
