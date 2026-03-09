using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace atv_5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int C;
            int F;

            Console.Write("Digite a Temperatura em Celcius:");
            C = int.Parse(Console.ReadLine());

            F = C * 9 / 5 + 32;

            Console.WriteLine("Temperatura em Fahrenheit:" + F); 
        }
    }
}
