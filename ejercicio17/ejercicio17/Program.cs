using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ejercicio17
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //variables
            double salario, ahorro, salud, pension,descu, netoPagar;

            //datos ingresados
            

            do
            {
                Console.WriteLine("ingrese el salario básico del empleado");
                salario = Convert.ToDouble(Console.ReadLine());

                Console.WriteLine("ingrese el total ahorrado por el empleado: ");
                ahorro = Convert.ToDouble(Console.ReadLine());

                if (ahorro >= salario)
                {
                    Console.WriteLine("el ahorro no puede superar el salario.");
                }
            } while (ahorro >= salario);

            //Calculos
            salud = salario * 0.125;
            pension = salario * 0.16;
            descu = ahorro + salud + pension;
            netoPagar = salario-descu;

            Console.WriteLine("salario basicos: " + salario);
            Console.WriteLine("ahorro voluntario"+ahorro+" $");
            Console.WriteLine("12.5% de descuento por salud: " +salud+ " $");
            Console.WriteLine("16% de descuento por pension: " +pension+ " $");
            Console.WriteLine("total deducciones: " + descu + " $");
            Console.WriteLine("neto a pagar: " +netoPagar+ " $");


        }
    }
}
