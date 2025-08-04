using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ejercicio4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //variables
            double nota1, nota2, nota3, mediocris;

            //registro de las notas
            Console.WriteLine("Favor ingrese la nota 1 del aprendiz, la cual equivale al 20% ");
            nota1 = Convert.ToDouble(Console.ReadLine());

            Console.WriteLine("Favor ingrese la nota 2, la cual equivale al 30%");
            nota2 = Convert.ToDouble(Console.ReadLine());

            Console.WriteLine("ingrese la nota 3, la cual equivale a un 30%");
            nota3 = Convert.ToDouble(Console.ReadLine());

            mediocris = (nota1 * 0.20) + (nota2 * 0.30) + (nota3 * 0.50);

            Console.WriteLine("la nota definitiva es: " + mediocris);
        }
    }
}
