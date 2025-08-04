using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ejercicio11
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //variables 
            double parcial1, parcial2, parcial3,totalParcial, examen, trabajo, nota;

            //ingreso de los datos
            Console.WriteLine("ingrese calificacion parcial 1");
            parcial1 = Convert.ToDouble(Console.ReadLine());

            Console.WriteLine("ingrese calificacion parcial 2");
            parcial2 = Convert.ToDouble(Console.ReadLine());

            Console.WriteLine("ingrese calificacion parcial 3");
            parcial3  = Convert.ToDouble(Console.ReadLine());

            Console.WriteLine("ingrese la calificacion del examen final: ");
            examen = Convert.ToDouble(Console.ReadLine());

            Console.WriteLine("ingrese la nota del trabajo final:");
            trabajo = Convert.ToDouble(Console.ReadLine());

            totalParcial = (parcial1 + parcial2 + parcial3) / 3;

            nota = (totalParcial * 0.55) + (examen * 0.30) + (trabajo * 0.15);

            Console.WriteLine("la nota final de la competencia Algoritmos es: " + nota);



        }
    }
}
