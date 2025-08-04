using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ejercicio20
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //variables
            double producto, cantidad,valor , iva, descuento, descu,subtotal, total;
            //datos
            Console.WriteLine("ingrese el valor del producto: ");
            producto = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("ingrese la cantidad de artuculos comprado: ");
            cantidad = Convert.ToDouble(Console.ReadLine());

            do
            {
                Console.WriteLine("ingrese el porcentaje a descontar: ");
                descuento = Convert.ToDouble(Console.ReadLine());
                if (descuento >= 100)
                {
                    Console.WriteLine("el descuento debe de ser menor al 99%");

                }

            } while (descuento >= 100);

            valor = producto * cantidad;
            descu = descuento / 100;

            subtotal = valor - (valor* descu);
            //aplique el iva a el subtotal con el descuento , pero normalmente el iva se aplica al el valor del producto infependientemente del descuento
            iva = subtotal * 0.19;

            total = subtotal + iva;

            Console.WriteLine("el valor de la compra sin iva ni descuento es de :"+ valor+" $");
            Console.WriteLine("total a pagar de iva 19%: "+iva+" $");
            Console.WriteLine("total a pagar : "+total+" $");


        }
    }
}
