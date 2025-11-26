using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace prob3_11
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("数字を入力 : ");
            int suji = int.Parse(Console.ReadLine());
            Console.WriteLine("入力数字= {0}", suji);

            if (suji >= 0 & suji <= 100)
            {
                if (suji >= 20 & suji < 80)
                {
                    Console.WriteLine("20以上80未満です。");
                }
                else
                {
                    Console.WriteLine("20未満か、80以上です。");
                }
            }
            else
            {
                Console.WriteLine("範囲外です。");
            }
        }
    }
}