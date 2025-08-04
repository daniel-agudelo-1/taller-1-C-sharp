using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ejercicio15
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //varaibles
            double venta, iva, totalPagar, efectivo, cambio;

            //ingreso de datos
            Console.WriteLine("ingrese el valor de la venta: ");
            venta = Convert.ToDouble(Console.ReadLine());

            Console.WriteLine("Ingrese el monto con el cual paga el cliente: ");
            efectivo = Convert.ToDouble(Console.ReadLine());

            iva = venta * 0.19;

            totalPagar = venta + iva;

            cambio = efectivo - totalPagar;

            Console.WriteLine("total iva es: " + iva + " $");
            Console.WriteLine("total a pagar: " + totalPagar + " $");
            Console.WriteLine("cambio: " + cambio + " $");

        }
    }
}
