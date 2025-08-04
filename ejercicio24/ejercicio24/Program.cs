using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ejercicio24
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //variables 
            double intAnual, interesMes, interesTrimes, prestamo, pagoTotal;
            double tasaMes, tasaTrimes, tasaAnual;

            Console.WriteLine("Cantidad de dinero prestado: ");
            prestamo = Convert.ToDouble(Console.ReadLine());

            tasaAnual = 0.05;
            tasaMes = tasaAnual / 12;
            tasaTrimes = tasaMes * 9;

            interesMes = prestamo * tasaMes;
            interesTrimes = prestamo * tasaTrimes;
            intAnual = prestamo * tasaAnual;
            pagoTotal = prestamo + intAnual;

            Console.WriteLine("el interes pagado en un año es: " + intAnual + " $");
            Console.WriteLine("en el tercer trimestre se ha pagado " + interesTrimes + " $");
            Console.WriteLine("En el primer mes se ha pagado de interes: " + interesMes + " $");
            Console.WriteLine("el total pagado en un año con interes incluido es de " + pagoTotal + " $");

        }
    }
}
