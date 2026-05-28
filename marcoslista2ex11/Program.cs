using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace marcoslista2ex11
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double P1, P2, media;

            Console.Write("Digite a nota da P1: ");
            P1 = Convert.ToDouble(Console.ReadLine());


            P2 = (15 - P1) / 2;

            Console.WriteLine("O aluno precisa tirar " + P2.ToString("F2") + " na P2 para ser aprovado.");
        }
    }
        }