using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ejemplo5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Desarrolle un programa que muestre y sume las siguientes
            // Fracciones segun de muestra: 4/3, 8/5, 12/7, 16/9 ...
            // -----------------------------------------------------
            // Declaramos variables:
            int num = 4, denominador = 3;
            double suma = 0;
            for (int  i = 1; i<=2; i++)
            {
                Console.WriteLine(num + "/" + denominador);
                suma += 1.0 * num / denominador;
                num += 4;
                denominador += 2;
            }
            Console.WriteLine("suma: "+ suma);
        }
    }
}
