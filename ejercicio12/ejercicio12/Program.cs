using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ejercicio12
{
    internal class Program
    {
        static void Main(string[] args)
        {

            //variables
            double hombre, mujeres, totalAlumnos, porcentajeHom, porcentajeM;

            //ingreso de datos
            Console.WriteLine("Ingrese el numero de alumnos hombres: ");
            hombre = Convert.ToDouble(Console.ReadLine());

            Console.WriteLine("Ingrese el numero de estudiantes mujeres: ");
            mujeres = Convert.ToDouble(Console.ReadLine());

            totalAlumnos = hombre + mujeres;
            porcentajeHom = (hombre / totalAlumnos) * 100;
            porcentajeM = (mujeres / totalAlumnos) * 100;

            Console.WriteLine("el total de alumnos es de: " + totalAlumnos);
            Console.WriteLine("el pocentaje de alumnos hombres es de: " + porcentajeHom);
            Console.WriteLine("el porcentaje de alumnos mujeres es de: " + porcentajeM);



        }
    }
}
