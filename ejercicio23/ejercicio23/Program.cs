using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ejercicio23
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double  distanciaM, tiempo;

            Console.WriteLine("cuantos metros escalará ? ");
            distanciaM  = Convert.ToDouble(Console.ReadLine());

           

            tiempo = distanciaM * (5.0/7.0);
            Console.WriteLine("si escala: " + distanciaM + " , tardará en subir " + tiempo + " horas");
        }
    }
}
