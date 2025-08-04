using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ejercicio9
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //variables
            double sueldo, venta1, venta2, venta3, comision, salario;

            Console.WriteLine("cual es el sueldo basico del empleado?");
            sueldo = Convert.ToDouble(Console.ReadLine());

            Console.WriteLine("ingrese el valor de la venta 1: ");
            venta1 = Convert.ToDouble(Console.ReadLine());

            Console.WriteLine("ingrese el valor de la venta2: ");
            venta2 = Convert.ToDouble(Console.ReadLine());

            Console.WriteLine("ingrese el valor de la venta 3: ");
            venta3 = Convert.ToDouble(Console.ReadLine());

            comision = (venta1 + venta2 + venta3) * 0.10;

            salario = sueldo + comision;

            Console.WriteLine("el total de comision es de: " + comision + " $");
            Console.WriteLine("total salario es: " + salario + " $");


        }
    }
}
