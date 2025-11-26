using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace prob4_2
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("個数を入力 : ");
            //  キーボードから数値を入力
            int num = int.Parse(Console.ReadLine());

            int i = 1;
            while (i <= num)
			{
                Console.Write("■");
                i ++;
                //Console.Write("足した結果 : {0} ", i);
            }
            Console.WriteLine();
        }
    }
}