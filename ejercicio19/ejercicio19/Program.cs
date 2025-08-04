using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ejercicio19
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //variables
           
            double ficha, nota1, nota2, nota3, nota4, nota5, promedio;

            //datos String
            Console.WriteLine("ingrese el nombre del estudiante");
            string nombre =Console.ReadLine();

            Console.WriteLine("ingrese el programa de formación: ");
            string programa = Console.ReadLine();

            Console.WriteLine("ingrese el numero de ficha");
            ficha = Convert.ToDouble(Console.ReadLine());

            Console.WriteLine("ingrese la nota1: ");
            nota1 = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("ingrese la nota 2: ");
            nota2 = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("ingrese la nota 3 : ");
            nota3 = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("ingrese la nota 4 : ");
            nota4 = Convert.ToDouble(Console.ReadLine());

            promedio = (nota1 + nota2 + nota3 + nota4) / 4;

            Console.WriteLine("el estudinate: " + nombre + ";  del programa: " + programa + ";  numero de Ficha:" + ficha + "; actualmente tiene un promedio de: " + promedio);
        }
    }
}
