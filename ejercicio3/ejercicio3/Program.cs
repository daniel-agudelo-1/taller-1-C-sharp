using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ejercicio3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //variables
            double nota1, nota2, nota3, mediocris;

            //registro de las notas

            Console.WriteLine("ingrese la primera nota");
            nota1 = Convert.ToDouble(Console.ReadLine());

            Console.WriteLine("ingrese la segunda nota: ");
            nota2 = Convert.ToDouble(Console.ReadLine());

            Console.WriteLine("ingrese la nota tres: ");
            nota3 = Convert.ToDouble(Console.ReadLine());

            mediocris = (nota1 + nota2 + nota3)/3 ;

            

            Console.WriteLine("La nota definitiva es: " + mediocris);

        }
    }
}
