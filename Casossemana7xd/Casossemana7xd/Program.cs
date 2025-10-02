using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Casossemana7xd
{
    internal class Program
    {
        static void Main(string[] args)
        {
            for (int i = 8; i<=20; i+=2)
            {
                Console.WriteLine(i);
            }
            for (int i = 2; i <=30; i += 2)
            {
                Console.WriteLine(i);
            }
            Console.WriteLine();
            //Mostrar los numeros impares de 21 hasta el 1 
            for (int i = 21; i>=1; i-=2)
            {
                Console.WriteLine(i);
            }
        }
    }
}
