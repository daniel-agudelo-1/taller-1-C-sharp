using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ejercicio1
{
    internal class Program
    {
        static void Main(string[] args)
        {

            // variables 
            int numeros1, numeros2, numeros3, summarum;

            //ingreso del numero al sistema 
            Console.WriteLine("por favor ingrese el primer número");
            numeros1 = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Favor ingrese el segundo numero");
            numeros2 = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Favor ingresar el tercer número");
            numeros3 = Convert.ToInt32(Console.ReadLine());

            // suma de los números 
            summarum = numeros1 + numeros2 + numeros3;

            Console.WriteLine("La suma de los tres numeros es: " + summarum);

        }
    }
}
