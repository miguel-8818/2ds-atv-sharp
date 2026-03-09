using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace atv_3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int num1;
            int num2;
            int resultado;

            Console.WriteLine("Digite o Primeiro Numero:");
            num1 = int.Parse(Console.ReadLine());

            Console.WriteLine("Digite o segundo Numero:");
            num2 = int.Parse(Console.ReadLine());

            resultado = num1 + num2;

            Console.WriteLine("O resultado é:" + resultado);
        }
    }
}
