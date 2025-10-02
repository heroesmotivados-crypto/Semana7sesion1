using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ejemplo4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Diseñe un programa que imprima y sume la siguiente serie: 
            // 3,10 17, 24,31,...94
            int suma,can;
            //Los acumuladores o contadores se deben iniciar desde cero
            suma = 0;
            can = 0;
            for (int i = 3;  i<=94 ; i+=7)
            {
                Console.WriteLine(i);
                suma +=i;
                can++;
                
            }
            Console.WriteLine("La suma de la serie es: " + suma);
            Console.WriteLine("Cantidad de los numeros es: " + can);
        }
    }
}
