using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace atv_7
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int dolar;
            int reais;
            int taxa = 5;

            Console.Write("Digite o valor em Dolar:");
            dolar = int.Parse(Console.ReadLine());

            reais = dolar * taxa;

            Console.WriteLine("O valor em reais é: R$" + reais);
        }
    }
}
