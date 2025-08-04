using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ejercicio22
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //variables
            double tiempoLitro, tresLitros, cincoLitros;

            tiempoLitro = 1.5;
            tresLitros = 3 * tiempoLitro;
            cincoLitros = 5 * tiempoLitro;

            Console.WriteLine("el valde de 3 litros tarda "+tresLitros+" wn llwnarse, y el de 5 litros tarda: "+cincoLitros+" en llenarse");

            Console.WriteLine("ingrese la capacidad del balde 1: ");
            double valde1 = Convert.ToDouble(Console.ReadLine());

            double timepo1 = tiempoLitro * valde1;

            int horas1 = (int)timepo1;
            int minutos1 = (int)((timepo1 - horas1) * 60);

            Console.WriteLine("ingrese la capacidad del balde 2: ");
            double valde2 = Convert.ToDouble(Console.ReadLine());

            double timepo2 = tiempoLitro * valde2;

            int horas2 = (int)timepo2;
            int minutos2 = (int)((timepo2 - horas2) * 60);

            Console.WriteLine("ingrese la capacidad del balde 3: ");
            double valde3 = Convert.ToDouble(Console.ReadLine());

            double timepo3 = tiempoLitro * valde3;

            int horas3 = (int)timepo3;
            int minutos3 = (int)((timepo3 - horas3) * 60);

            Console.WriteLine("el valde 1 tarda " + horas1 + " y " + minutos1 + "minutos en llenarse");
            Console.WriteLine("el valde 2 tarda " + horas2 + " y " + minutos2 + "minutos en llenarse");
            Console.WriteLine("el valde 3 tarda " + horas3 + " y " + minutos3 + "minutos en llenarse");

        }
    }
}
