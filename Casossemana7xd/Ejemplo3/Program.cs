using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejemplo3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int producto, numero;
            Console.WriteLine("Ingrese un numero: ");
            numero = Convert.ToInt32(Console.ReadLine());


            for (int i = 1; i <= 12; i++)
            {
                producto = numero * i;
                Console.WriteLine(i + "*" + numero  + " = " + producto);
            }
        }
    }
}
