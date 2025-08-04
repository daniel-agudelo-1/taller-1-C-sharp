using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ejercicio7
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //variables
            int horae, minuta, secunda, summaSecunda;

            // ingreso de los datos 

            Console.WriteLine("ingrese el total de horas: ");
            horae = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("ingrese los minutos: ");
            minuta = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("ingrese el total de los segundos");
            secunda = Convert.ToInt32(Console.ReadLine());

            summaSecunda = (horae * 3600) + (minuta * 60) + secunda;

            Console.WriteLine("Total segundos: " + summaSecunda);




        }
    }
}
