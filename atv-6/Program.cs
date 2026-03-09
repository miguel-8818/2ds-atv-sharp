using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace atv_6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int numero;
            int dobro;

            Console.Write("Digite um Numero");
            numero = int.Parse(Console.ReadLine());

                dobro = numero * 2;

            Console.WriteLine("O dobreo é:" + dobro);
        }
    }
}
