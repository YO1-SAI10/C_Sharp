using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace prob4_1
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("個数を入力 : ");
            //  キーボードから数値を入力
            int num = int.Parse(Console.ReadLine());

            for (int i = 1; i <= num; i++)
            {
                Console.Write("■");
            }
            Console.WriteLine();
        }
    }
}