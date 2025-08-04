using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace ejercicio21
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Realice un algoritmo que permita realizar el cálculo del siguiente enunciado,
            //se solicita el año de nacimiento del aprendiz, el nombre, la dirección,
            //se requiere conocer la edad de la persona y la información completa ingresada.

            Console.WriteLine("ingrese el nombre del aprendiz: ");
            string nombre = Console.ReadLine();

            Console.WriteLine("ingrese la direccion del aprendiz: ");
            string direccion = Console.ReadLine();

            Console.WriteLine("ingrese el año de nacimiento del aprendiz: ");
            int nacimeinto = Convert.ToInt32(Console.ReadLine());

            int anioActual = DateTime.Now.Year;
            int edad = anioActual - nacimeinto;

            Console.WriteLine("el estudiante: " + nombre + ", tiene: " + edad + " años. y vive en la siguiente direccion:" + direccion);

        }
    }
}
