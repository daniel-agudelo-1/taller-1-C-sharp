using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ejercicio5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //variables
            double velocidad, tiempo, distancia;

            //ingreso de los datos

            Console.WriteLine("ingrese la distancia recorrida por el vehiculo: ");
            distancia = Convert.ToDouble(Console.ReadLine());

            Console.WriteLine("¿cuanto tiempo se tardó el vehiculo en recorrer dicha distancia? ");
            tiempo = Convert.ToDouble(Console.ReadLine());

            velocidad = distancia / tiempo;

            Console.WriteLine("El vehiculo se despazaba a una velocidad constante de: " + velocidad + " k/h");
        }
    }
}
