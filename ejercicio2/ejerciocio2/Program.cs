using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ejerciocio2
{
    internal class Program
    {
        static void Main(string[] args)
        {

            //variables 
            int numerus1, numerus2, sumarus, detractio, multiplicare, split;

            //lectura de os numeros 

            Console.WriteLine("favor ingresar el primer numero");
            numerus1 = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Favor ingrese el segundo numero");
            numerus2 = Convert.ToInt32(Console.ReadLine());

            //operaciones matematicas 

            sumarus = numerus1 + numerus2;
            detractio = numerus1 - numerus2;
            multiplicare = numerus1 * numerus2;
            split = numerus1 / numerus2;

            //resultados 

            Console.WriteLine("la suma de los dos numeros es:" + sumarus);
            Console.WriteLine("la resta de los dos números es " + detractio);
            Console.WriteLine("la multiplicación de ambos numeros es: " + multiplicare);
            Console.WriteLine("la division de ambos números es: " + split);

        }
    }
}
