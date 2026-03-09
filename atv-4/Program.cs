using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace atv_4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int num1;
            int num2;
            int num3;
            int media;

            Console.Write("Digite a Primeira Nota:");
            num1 = int.Parse(Console.ReadLine());

            Console.Write("Digite a Segunda Nota:");
            num2 = int.Parse(Console.ReadLine());

            Console.Write("Digite a Terceira Nota:");
            num3 = int.Parse(Console.ReadLine());

            media = (num1 + num2 + num3) / 3;

            Console.WriteLine("A media é:" + media);

            if (media >= 7)
            {
                Console.WriteLine("Aprovado");
            }else{
                Console.WriteLine("Reprovado");
            }
        }
    }
}
