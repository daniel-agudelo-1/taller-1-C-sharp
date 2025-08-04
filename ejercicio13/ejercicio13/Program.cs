using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ejercicio13
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //variables
            decimal horas, valorHora, totalPagar;

            //datos
            Console.WriteLine("ingrese el numero de horas laboradas: ");
            horas = Convert.ToDecimal(Console.ReadLine());

            Console.WriteLine("ingrese el valor de la hora la borada:");
            valorHora = Convert.ToDecimal(Console.ReadLine());

            totalPagar = horas * valorHora;

            Console.WriteLine("total a pagar a el trabajador es: " + totalPagar + " $");





        }
    }
}
